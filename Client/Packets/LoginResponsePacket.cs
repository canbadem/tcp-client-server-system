using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Client.Packets
{
    public class LoginResponsePacket(Guid assignedId, bool success)
    {
        public Guid AssignedID = assignedId;
        public bool Success = success;

        public Packet ToPacket()
        {
            using (var ms = new MemoryStream())
            {
                using (var writer = new BinaryWriter(ms))
                {
                    writer.Write(AssignedID.ToByteArray());
                    writer.Write(Success);
                }

                return new Packet(PacketType.LoginResponse, ms.ToArray());
            }
        }

        public static LoginResponsePacket FromPacket(Packet packet)
        {
            using (var ms = new MemoryStream(packet.Data))
            {
                using (var reader = new BinaryReader(ms))
                {
                    byte[] guidBytes = reader.ReadBytes(16);
                    var assignedId = new Guid(guidBytes);
                    var success = reader.ReadBoolean();

                    return new LoginResponsePacket(assignedId, success);
                }
            }
        }
    }
}
