using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Packets
{
    public class FileListRequestPacket
    {
        public Packet ToPacket()
        {
            return new Packet(PacketType.FileListRequest, []);
        }

        public static FileListRequestPacket FromPacket(Packet packet)
        {
            return new FileListRequestPacket();
        }
    }

}
