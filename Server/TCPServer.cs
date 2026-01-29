using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace Server
{
    public class TCPServer(ServerForm form, int bufferSize = 1024)
    {
        private readonly ServerForm _form = form;
        private bool _running;
        private Socket? _listener;
        private readonly int _bufferSize = bufferSize;

        private readonly Dictionary<Guid, TCPConnection> _connections = [];
        private readonly object _connectionLock = new();

        public bool Run(int port)
        {
            if (_running) return false;

            try
            {
                IPEndPoint endpoint = new(IPAddress.Any, port);
                _listener = new Socket(endpoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
                _listener.Bind(endpoint);
                _listener.Listen(100);

                _running = true;
                _form.Log($"Server started on port {port}.");

                // Start the background accept loop (Fire-and-forget)
                _ = AcceptClientsAsync();

                return true;
            }
            catch (Exception ex)
            {
                _form.Log($"Error starting server: {ex.Message}");
                _running = false;
                return false;
            }
        }

        public void Stop()
        {
            if (!_running) return;

            _running = false;
            _form.Log("Stopping server...");

            // Closing the listener will throw an exception in AcceptClientsAsync, causing it to exit gracefully
            _listener?.Close();
            _listener = null;

            lock (_connectionLock)
            {
                foreach (var id in _connections.Keys.ToList())
                {
                    CloseAndRemoveConnection(id);
                }
            }

            _form.Log("Server stopped.");
        }

        private async Task AcceptClientsAsync()
        {
            while (_running && _listener != null)
            {
                try
                {
                    // Asynchronously wait for a client
                    Socket clientSocket = await _listener.AcceptAsync();

                    var connection = new TCPConnection(this, clientSocket, _bufferSize);

                    lock (_connectionLock)
                    {
                        _connections[connection.ID] = connection;
                    }

                    _form.Log($"Client connected: {clientSocket.RemoteEndPoint} (ID: {connection.ID})");
                    _form.OnClientConnected(connection);

                    // Start the receive loop for this specific client
                    _ = ReceiveLoopAsync(connection);
                }
                catch (ObjectDisposedException)
                {
                    // Server stopped
                    break;
                }
                catch (Exception ex)
                {
                    if (_running) _form.Log($"Error accepting client: {ex.Message}");
                }
            }
        }

        private async Task ReceiveLoopAsync(TCPConnection connection)
        {
            try
            {
                while (connection.Socket.Connected && _running)
                {
                    // Await data without blocking a thread or creating recursion
                    int bytesRead = await connection.Socket.ReceiveAsync(new ArraySegment<byte>(connection.Buffer), SocketFlags.None);

                    if (bytesRead == 0)
                    {
                        // Graceful disconnect (0 bytes means the other side closed)
                        _form.Log($"Client {connection.ID} disconnected.");
                        break;
                    }

                    // 1. Append new data to the end of the stream
                    connection.Stream.Position = connection.Stream.Length;
                    connection.Stream.Write(connection.Buffer, 0, bytesRead);

                    // 2. Process the stream to see if we have full packets
                    ProcessIncomingData(connection);
                }
            }
            catch (SocketException)
            {
                // Common disconnect error, ignore or log briefly
                _form.Log($"Client {connection.ID} lost connection.");
            }
            catch (Exception ex)
            {
                _form.Log($"Error receiving from {connection.ID}: {ex.Message}");
            }
            finally
            {
                CloseAndRemoveConnection(connection.ID);
            }
        }

        private void ProcessIncomingData(TCPConnection connection)
        {
            // Reset position to start scanning the stream from the beginning
            connection.Stream.Position = 0;

            while (true)
            {
                // Check if we have enough bytes for the header
                if (connection.Stream.Length < Packet.PACKET_SIZE_LENGTH + Packet.PACKET_TYPE_LENGTH)
                    break;

                // Read the packet size from the header
                byte[] lengthBytes = new byte[Packet.PACKET_SIZE_LENGTH];
                connection.Stream.Read(lengthBytes, 0, Packet.PACKET_SIZE_LENGTH);

                int dataLength = BitConverter.ToInt32(lengthBytes, 0);
                if (BitConverter.IsLittleEndian)
                    dataLength = IPAddress.NetworkToHostOrder(dataLength);

                int totalPacketSize = dataLength + Packet.PACKET_SIZE_LENGTH;

                // Check if the stream contains the FULL packet
                if (connection.Stream.Length >= totalPacketSize)
                {
                    // Go back to start to read the full packet cleanly
                    connection.Stream.Position = 0;
                    byte[] packetData = new byte[totalPacketSize];
                    connection.Stream.Read(packetData, 0, totalPacketSize);

                    // Fire the event
                    Packet packet = Packet.FromByteArray(packetData);
                    _form.OnClientReceivePacket(connection, packet);

                    // Handle "Stickiness": Remove the processed packet from the stream
                    long remainingBytes = connection.Stream.Length - totalPacketSize;
                    if (remainingBytes > 0)
                    {
                        byte[] leftover = new byte[remainingBytes];
                        connection.Stream.Read(leftover, 0, (int)remainingBytes);

                        // Reset stream with only the leftover bytes
                        connection.Stream.SetLength(0);
                        connection.Stream.Write(leftover, 0, leftover.Length);

                        // Reset position to 0 to try parsing the NEXT packet in the loop
                        connection.Stream.Position = 0;
                    }
                    else
                    {
                        // Exact match, stream is empty
                        connection.Stream.SetLength(0);
                        break;
                    }
                }
                else
                {
                    // We have a header, but not the full body yet. Wait for more data.
                    break;
                }
            }

            // Important: Set position to end so the next Receive append works correctly
            connection.Stream.Position = connection.Stream.Length;
        }

        public void CloseAndRemoveConnection(Guid id)
        {
            lock (_connectionLock)
            {
                if (!_connections.TryGetValue(id, out var connection)) return;

                try
                {
                    connection.Close();
                    _form.OnClientDisconnected(connection);
                    _connections.Remove(id);
                    _form.Log($"Connection with client {id} closed.");
                }
                catch (Exception ex)
                {
                    _form.Log($"Error closing connection {id}: {ex.Message}");
                }
            }
        }

        public void SendPacket(Guid id, Packet packet)
        {
            lock (_connectionLock)
            {
                if (_connections.TryGetValue(id, out var connection))
                {
                    SendPacket(connection, packet);
                }
            }
        }

        public async void SendPacket(TCPConnection connection, Packet packet)
        {
            try
            {
                byte[] data = packet.ToByteArray();
                // Modern async send
                await connection.Socket.SendAsync(new ArraySegment<byte>(data), SocketFlags.None);

                string name = connection.ID.ToString();
                if (_form.Clients.ContainsKey(connection.ID))
                {
                    name = _form.Clients[connection.ID].Name;
                }
                _form.Log($"Sent {packet.Type} ({packet.GetDataLength()} bytes) to {name}");
            }
            catch (Exception ex)
            {
                _form.Log($"Error sending to {connection.ID}: {ex.Message}");
                CloseAndRemoveConnection(connection.ID);
            }
        }
    }
}