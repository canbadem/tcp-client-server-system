using Server.Packets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    public class TCPConnection(TCPServer server, Socket clientSocket, int bufferSize )
    {
        public Guid ID { get; } = Guid.NewGuid();
        public TCPServer Server { get; } = server;
        public Socket Socket { get; } = clientSocket;
        public byte[] Buffer { get; set; } = new byte[bufferSize];

        public readonly int BufferSize = bufferSize;
        public MemoryStream Stream { get;  } = new MemoryStream();

        public void SendMessage(string msg)
        {
            SendPacket(new MessagePacket(msg).ToPacket());
        }

        public void SendPacket(Packet packet)
        {
            Server.SendPacket(this, packet);
        }

        public void Close()
        {
            try
            {
                Socket.Shutdown(SocketShutdown.Both);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
            }
            finally
            {
                Socket.Close();
                Socket.Dispose();
                Stream.Close();
                Stream.Dispose();

            }
        }

    }
}
