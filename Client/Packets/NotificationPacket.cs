using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Packets
{
    public class NotificationPacket
    {
        public string Message { get; set; }

        // Constructor to initialize with a message
        public NotificationPacket(string message)
        {
            Message = message;
        }

        // Converts the NotificationPacket into a Packet (byte array)
        public Packet ToPacket()
        {
            byte[] messageBytes = Encoding.UTF8.GetBytes(Message); // Convert string message to bytes
            return new Packet(PacketType.Notification, messageBytes); // Create and return the Packet
        }

        // Converts the Packet back into a NotificationPacket
        public static NotificationPacket FromPacket(Packet packet)
        {
            byte[] data = packet.Data; // Get the data from the packet
            string message = Encoding.UTF8.GetString(data); // Convert byte array back to string
            return new NotificationPacket(message); // Return a new NotificationPacket
        }
    }
}
