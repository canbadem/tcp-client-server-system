using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Packets
{
    public class FileListResponsePacket
    {
        public List<File> Files { get; set; }

        public FileListResponsePacket(List<File> files)
        {
            Files = files;
        }

        public Packet ToPacket()
        {
            string json = System.Text.Json.JsonSerializer.Serialize(Files);
            byte[] data = Encoding.UTF8.GetBytes(json);
            return new Packet(PacketType.FileListResponse, data);
        }

        public static FileListResponsePacket FromPacket(Packet packet)
        {
            string json = Encoding.UTF8.GetString(packet.Data);
            var files = System.Text.Json.JsonSerializer.Deserialize<List<File>>(json);
            return new FileListResponsePacket(files);
        }
    }

}
