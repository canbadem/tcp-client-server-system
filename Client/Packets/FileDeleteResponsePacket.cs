using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Packets
{
    public class FileDeleteResponsePacket
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        public FileDeleteResponsePacket(bool success, string message)
        {
            Success = success;
            Message = message;
        }

        public Packet ToPacket()
        {
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);

            writer.Write(Success);
            writer.Write(Message);

            return new Packet(PacketType.FileDeleteResponse, stream.ToArray());
        }

        public static FileDeleteResponsePacket FromPacket(Packet packet)
        {
            using var stream = new MemoryStream(packet.Data);
            using var reader = new BinaryReader(stream);

            bool success = reader.ReadBoolean();
            string message = reader.ReadString();

            return new FileDeleteResponsePacket(success, message);
        }
    }

}
