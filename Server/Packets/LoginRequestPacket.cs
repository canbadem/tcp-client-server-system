using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Packets
{
    public class LoginRequestPacket(string name)
    {
        public string Name { get; set; } = name;
        public Packet ToPacket()
        {
            byte[] data = Encoding.UTF8.GetBytes(Name);
            return new Packet(PacketType.LoginRequest, data);
        }

        public static LoginRequestPacket FromPacket(Packet packet)
        {
            string name = Encoding.UTF8.GetString(packet.Data);
            return new LoginRequestPacket(name);
        }
    }
}
