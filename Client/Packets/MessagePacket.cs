using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Packets
{
    public class MessagePacket(string msg)
    {
        public string Message { get; set; } = msg;
        public Packet ToPacket()
        {
            byte[] data = Encoding.UTF8.GetBytes(Message);
            return new Packet(PacketType.Message, data);
        }

        public static MessagePacket FromPacket(Packet packet)
        {
            string message = Encoding.UTF8.GetString(packet.Data);
            return new MessagePacket(message);
        }
    }
}
