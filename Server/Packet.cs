using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    public enum PacketType : byte
    {
        Message = 0,
        LoginRequest = 1, 
        LoginResponse = 2,
        FileTransfer = 3,
        FileListRequest = 4,
        FileListResponse = 5,
        FileDeleteRequest = 6,
        FileDeleteResponse = 7,
        FileDownloadRequest = 8,
        Notification = 9
    }

    public class Packet(PacketType type, byte[] data)
    {
        public PacketType Type { get; set; } = type;
        public byte[] Data { get; set; } = data;

        public const int PACKET_SIZE_LENGTH = 4;
        public const int PACKET_TYPE_LENGTH = 1;

        public int GetDataLength()
        {
            return Data.Length;
        }

        public int GetTotalLength()
        {
            // Include type byte in size
            return GetDataLength()+1; 
        }

        public byte[] ToByteArray()
        {
            byte[] sizeBytes = BitConverter.GetBytes(GetTotalLength());
            byte[] typeBytes = [(byte)Type];

            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(sizeBytes); // Convert to Big-Endian if required
            }

            return [.. sizeBytes, .. typeBytes, .. Data];
        }

        public static Packet FromByteArray(byte[] buffer)
        {
            int totalSize = BitConverter.ToInt32(buffer, 0);
            if (BitConverter.IsLittleEndian)
            {
                totalSize = IPAddress.NetworkToHostOrder(totalSize); // Adjust for Big-Endian systems
            }

            int dataSize = totalSize - 1;

            PacketType type = (PacketType)buffer[4]; // Interpret type byte as enum
            byte[] data = buffer.Skip(5).Take(dataSize).ToArray(); // Extract payload
            return new Packet(type, data);
        }
    }
}
