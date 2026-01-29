using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Packets
{
    public class FileDownloadRequestPacket(string filename, string owner)
    {
        public string Filename { get; set; } = filename;
        public string Owner { get; set; } = owner;

        public Packet ToPacket()
        {
            byte[] filenameBytes = Encoding.UTF8.GetBytes(Filename);
            byte[] ownerBytes = Encoding.UTF8.GetBytes(Owner);

            byte[] data = new byte[filenameBytes.Length + ownerBytes.Length + sizeof(int)];
            BitConverter.GetBytes(ownerBytes.Length).CopyTo(data, 0); // Prefix with owner length
            Array.Copy(ownerBytes, 0, data, sizeof(int), ownerBytes.Length);
            Array.Copy(filenameBytes, 0, data, sizeof(int) + ownerBytes.Length, filenameBytes.Length);

            return new Packet(PacketType.FileDownloadRequest, data);
        }

        public static FileDownloadRequestPacket FromPacket(Packet packet)
        {
            int ownerLength = BitConverter.ToInt32(packet.Data, 0);
            string owner = Encoding.UTF8.GetString(packet.Data, sizeof(int), ownerLength);
            string filename = Encoding.UTF8.GetString(packet.Data, sizeof(int) + ownerLength, packet.Data.Length - sizeof(int) - ownerLength);

            return new FileDownloadRequestPacket(filename, owner);
        }
    }
 


}
