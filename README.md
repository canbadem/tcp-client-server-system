# TCP Client-Server System

## Project Overview

This project is a C# client-server application that demonstrates a custom TCP-based communication protocol. The system enables multiple clients to connect to a server, authenticate, exchange messages, transfer files, and receive real-time notifications. Both the client and server provide a Windows Forms graphical user interface (GUI) for user interaction. The application is designed to illustrate core concepts in network programming, protocol design, and concurrent client management.

## Architecture

The solution is divided into two main components:

- **Server**: Listens for incoming TCP connections, manages authenticated clients, processes requests, and handles file storage and notifications.
- **Client**: Connects to the server, authenticates with a username, sends and receives messages, uploads/downloads files, and interacts via a GUI.

TCP connections are established using raw sockets. The server accepts multiple clients concurrently, with each client managed in its own asynchronous receive loop to ensure responsiveness and scalability. Thread safety is maintained through appropriate locking mechanisms when accessing shared resources.

## Custom Protocol

Communication between client and server is handled using a structured, application-layer protocol. Instead of ad-hoc string messages, all data is encapsulated in well-defined packet types, each with a header specifying the packet size and type, followed by serialized payload data.

**Key packet/message types include:**
- **LoginRequest / LoginResponse**: Client authentication and name assignment
- **Message**: General-purpose text messages
- **FileTransfer**: File upload/download operations
- **FileListRequest / FileListResponse**: Querying available files
- **FileDeleteRequest / FileDeleteResponse**: File deletion requests
- **Notification**: Server-initiated notifications to clients

A custom protocol was chosen to provide explicit message boundaries, extensibility, and robust error handling, which are difficult to achieve with plain text or ad-hoc formats over TCP.

## Features

- **Authentication**: Clients must log in with a unique name before accessing server features.
- **File Transfer**: Clients can upload files to the server, download files owned by themselves or others, and request file deletion.
- **Messaging & Notifications**: Clients receive messages and notifications about system events, such as file downloads by other users.
- **GUI Interaction**: Both client and server offer intuitive Windows Forms interfaces for all operations, including file selection, status updates, and activity logs.

## Project Structure

```
tcp-client-server-system/
├── Client/
│   ├── ClientForm.cs         # Main client GUI logic
│   ├── TCPClient.cs          # TCP client connection and protocol handling
│   ├── Packets/              # Packet definitions for client
│   └── ...                   # Additional client-side classes
├── Server/
│   ├── ServerForm.cs         # Main server GUI logic
│   ├── TCPServer.cs          # TCP server connection and protocol handling
│   ├── TCPConnection.cs      # Represents a single client connection
│   ├── FileSystem.cs         # File storage and management
│   ├── Packets/              # Packet definitions for server
│   └── ...                   # Additional server-side classes
└── tcp-client-server-system.sln
```

- **Client/**: Contains all client-side code, including the GUI and networking logic.
- **Server/**: Contains all server-side code, including the GUI, networking, and file management.
- **Packets/**: Shared and specific packet/message definitions for protocol communication.

## How to Build and Run

### Prerequisites

- .NET 6.0 or later (Windows recommended for GUI support)
- Visual Studio or compatible C# IDE

### Running the Server

1. Open the solution in Visual Studio.
2. Set the `Server` project as the startup project.
3. Build and run the server.
4. Use the GUI to select a directory for file storage and start listening on a desired port.

### Running a Client

1. Open the solution in Visual Studio.
2. Set the `Client` project as the startup project.
3. Build and run the client.
4. Enter the server's IP address, port, and a unique username to connect.
5. Use the GUI to upload/download files, send requests, and view notifications.

Multiple clients can be run simultaneously, each in a separate process.

## Limitations & Notes

- This system is intended for educational and demonstrative purposes only.
- Security features such as encryption and robust authentication are not implemented.
- The protocol and file handling are simplified for clarity and learning.
- The application is designed for local or trusted network environments and is not suitable for production use.

## Skills Demonstrated

- TCP/IP socket programming
- Custom protocol design and implementation
- Client-server architecture
- File I/O and management
- Multithreading and concurrency control
- C# programming and Windows Forms GUI development

---

## License

This project is licensed under the MIT License.