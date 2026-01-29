using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace Client
{
    public class TCPClient(TCPClient.OnConnectionStateChanged connectionStateChanged, ClientForm form)
    {
        private Socket? _socket;
        private readonly MemoryStream _stream = new();
        private readonly byte[] _buffer = new byte[1024];

        private bool _connected = false;
        private readonly ClientForm _form = form;

        // Delegate for connection status updates
        public delegate void OnConnectionStateChanged(bool isConnected);
        private readonly OnConnectionStateChanged _connectionStateChanged = connectionStateChanged;

        public async Task<bool> ConnectAsync(string serverIP, int serverPort)
        {
            if (_connected) return true;

            try
            {
                _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                // Connect asynchronously to avoid freezing the UI
                await _socket.ConnectAsync(IPAddress.Parse(serverIP), serverPort);

                _connected = true;
                _form.Invoke(() =>
                {
                    _form.Log($"Connected to {serverIP}:{serverPort}");
                    _connectionStateChanged(true);
                });

                // Start listening immediately
                _ = ReceiveLoopAsync();

                return true;
            }
            catch (Exception e)
            {
                _form.Invoke(() =>
                {
                    _form.Log($"Failed to connect: {e.Message}");
                    _connectionStateChanged(false);
                });
                return false;
            }
        }

        public async void SendPacket(Packet packet)
        {
            if (!_connected || _socket == null) return;

            try
            {
                byte[] data = packet.ToByteArray();

                await _socket.SendAsync(new ArraySegment<byte>(data), SocketFlags.None);

                _form.Invoke(() => _form.Log($"Sent {packet.Type} ({packet.GetDataLength()} bytes)."));
            }
            catch (Exception e)
            {
                _form.Invoke(() => _form.Log($"Error sending packet: {e.Message}"));
                Disconnect();
            }
        }

        private async Task ReceiveLoopAsync()
        {
            try
            {
                while (_connected && _socket != null)
                {
                    // Await data without blocking the UI thread
                    int bytesRead = await _socket.ReceiveAsync(new ArraySegment<byte>(_buffer), SocketFlags.None);

                    if (bytesRead == 0)
                    {
                        // Server closed connection
                        _form.Invoke(() => _form.Log("Server closed the connection."));
                        break;
                    }

                    // Append received data to the stream
                    _stream.Position = _stream.Length;
                    _stream.Write(_buffer, 0, bytesRead);

                    ProcessIncomingData();
                }
            }
            catch (SocketException)
            {
                // Expected when disconnecting manually
            }
            catch (Exception ex)
            {
                _form.Invoke(() => _form.Log($"Error receiving data: {ex.Message}"));
            }
            finally
            {
                Disconnect();
            }
        }

        private void ProcessIncomingData()
        {
            _stream.Position = 0;

            while (true)
            {
                // Check if we have enough bytes for the header
                if (_stream.Length < Packet.PACKET_SIZE_LENGTH + Packet.PACKET_TYPE_LENGTH)
                    break;

                // Read the packet size
                byte[] lengthBytes = new byte[Packet.PACKET_SIZE_LENGTH];
                _stream.Read(lengthBytes, 0, Packet.PACKET_SIZE_LENGTH);

                int dataLength = BitConverter.ToInt32(lengthBytes, 0);
                if (BitConverter.IsLittleEndian)
                    dataLength = IPAddress.NetworkToHostOrder(dataLength);

                int totalPacketSize = dataLength + Packet.PACKET_SIZE_LENGTH;

                // Check if we have the FULL packet
                if (_stream.Length >= totalPacketSize)
                {
                    _stream.Position = 0;
                    byte[] packetBytes = new byte[totalPacketSize];
                    _stream.Read(packetBytes, 0, totalPacketSize);

                    Packet packet = Packet.FromByteArray(packetBytes);
                    _form.Invoke(() => _form.ProcessPackets(packet));

                    // Remove processed packet from stream
                    long remainingBytes = _stream.Length - totalPacketSize;
                    if (remainingBytes > 0)
                    {
                        byte[] leftover = new byte[remainingBytes];
                        _stream.Position = totalPacketSize;
                        _stream.Read(leftover, 0, (int)remainingBytes);

                        _stream.SetLength(0);
                        _stream.Write(leftover, 0, leftover.Length);
                        _stream.Position = 0; // Restart loop for next packet
                    }
                    else
                    {
                        _stream.SetLength(0);
                        break;
                    }
                }
                else
                {
                    break; // Wait for more data
                }
            }

            // Set position to end for next write
            _stream.Position = _stream.Length;
        }

        public void Disconnect()
        {
            if (!_connected) return;

            _connected = false;

            try
            {
                _socket?.Shutdown(SocketShutdown.Both);
            }
            catch { }

            _socket?.Close();
            _socket = null;

            _form.Invoke(() =>
            {
                _form.Log("Disconnected.");
                _connectionStateChanged(false);
            });
        }
    }
}