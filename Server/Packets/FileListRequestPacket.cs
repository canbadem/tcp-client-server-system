using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Packets
{
    public class FileListRequestPacket
    {
        public Packet ToPacket()
        {
            return new Packet(PacketType.FileListRequest, new byte[0]);
        }

        public static FileListRequestPacket FromPacket(Packet packet)
        {
            return new FileListRequestPacket();
        }
    }

}
