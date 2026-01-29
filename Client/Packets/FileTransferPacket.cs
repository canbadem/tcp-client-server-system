using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Packets
{
    public class FileTransferPacket
    {
        public string FileName { get; set; }
        public byte[] FileData { get; set; }

        public FileTransferPacket(string fileName, byte[] fileData)
        {
            FileName = fileName;
            FileData = fileData;
        }

        public Packet ToPacket()
        {
            byte[] fileNameBytes = Encoding.UTF8.GetBytes(FileName);
            byte[] fileNameLength = BitConverter.GetBytes(fileNameBytes.Length);

            byte[] packetData = new byte[fileNameLength.Length + fileNameBytes.Length + FileData.Length];
            Array.Copy(fileNameLength, 0, packetData, 0, fileNameLength.Length);
            Array.Copy(fileNameBytes, 0, packetData, fileNameLength.Length, fileNameBytes.Length);
            Array.Copy(FileData, 0, packetData, fileNameLength.Length + fileNameBytes.Length, FileData.Length);

            return new Packet(PacketType.FileTransfer, packetData);
        }

        public static FileTransferPacket FromPacket(Packet packet)
        {
            byte[] data = packet.Data;
            int fileNameLength = BitConverter.ToInt32(data, 0);

            string fileName = Encoding.UTF8.GetString(data, 4, fileNameLength);
            byte[] fileData = data.Skip(4 + fileNameLength).ToArray();

            return new FileTransferPacket(fileName, fileData);
        }
    }

}
