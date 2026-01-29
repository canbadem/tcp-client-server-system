using Server.Packets;
using System.IO;
using System.Windows.Forms;

namespace Server
{
    public partial class ServerForm : Form
    {
        private TCPServer _server;
        private bool _listening = false;
        private bool _directoryPicked = false;
        private string _directoryPath = string.Empty;

        private Dictionary<Guid, Client> _clients = new();
        private readonly object _clientsLock = new(); // Lock for thread-safe client access

        private FileSystem _fileSystem;

        public Dictionary<Guid, Client> Clients { get => _clients; }

        public ServerForm()
        {
            InitializeComponent();
            _server = new TCPServer(this);
        }

        public void OnClientConnected(TCPConnection connection)
        {
            lock (_clientsLock)
            {
                if (!_clients.ContainsKey(connection.ID))
                {
                    _clients.Add(connection.ID, new Client(connection.ID, "", connection));
                    Log($"Client connected: {connection.ID}");
                }
            }
        }

        public void OnClientDisconnected(TCPConnection connection)
        {
            lock (_clientsLock)
            {
                if (_clients.TryGetValue(connection.ID, out Client? client))
                {
                    Log($"{client.Name}: disconnected");
                    _clients.Remove(connection.ID);
                }
            }
            UpdateClientsList();
        }

        public void OnClientReceivePacket(TCPConnection connection, Packet packet)
        {
            lock (_clientsLock)
            {
                if (!_clients.TryGetValue(connection.ID, out Client? client))
                    return;

                Log($"{client.Name}: {packet.Type}, Data Length = {packet.Data.Length}");

                switch (packet.Type)
                {
                    case PacketType.Message:
                        HandleMessagePacket(client, MessagePacket.FromPacket(packet));
                        break;
                    case PacketType.LoginRequest:
                        HandleLoginRequest(client, LoginRequestPacket.FromPacket(packet));
                        break;
                    case PacketType.FileTransfer:
                        HandleFileTransfer(client, FileTransferPacket.FromPacket(packet));
                        break;
                    case PacketType.FileListRequest:
                        HandleFileListRequest(client, FileListRequestPacket.FromPacket(packet));
                        break;
                    case PacketType.FileDownloadRequest:
                        HandleFileDownloadRequest(client, FileDownloadRequestPacket.FromPacket(packet));
                        break;
                    case PacketType.FileDeleteRequest:
                        HandleFileDeleteRequest(client, FileDeleteRequestPacket.FromPacket(packet));
                        break;
                    default:
                        Log("Unknown packet type received.");
                        break;
                }
            }
        }

        public void HandleFileDeleteRequest(Client client, FileDeleteRequestPacket packet)
        {
            bool success = _fileSystem.DeleteFile(client.Name, packet.Filename);
            client.Connection.SendPacket(new FileDeleteResponsePacket(success, success ? "File deleted." : $"{packet.Filename} that belongs to you can't be found.").ToPacket());
            string msg = success ? $"Deleted file {packet.Filename}" : $"Tried to delete {packet.Filename} but failed.";
            Log($"{client.Name}: {msg}");
        }

        public void HandleFileDownloadRequest(Client client, FileDownloadRequestPacket packet)
        {
            var fileData = _fileSystem.GetFile(packet.Owner, packet.Filename);

            if (fileData == null)
                return;

            Log($"{client.Name}: Requested to download {packet.Filename}");
            client.Connection.SendPacket(new FileTransferPacket(packet.Filename, fileData).ToPacket());

            //Don't send notification to self
            if (client.Name == packet.Owner)
                return;

            foreach(var pair in _clients)
            {
                if(pair.Value.Name == packet.Owner)
                {
                    pair.Value.Connection.SendPacket(new NotificationPacket($"{client.Name} tried downloading {packet.Filename}").ToPacket());
                    break;
                }
            }

        }

        public void HandleFileListRequest(Client client, FileListRequestPacket packet)
        {
            client.Connection.SendPacket(new FileListResponsePacket(_fileSystem.GetFiles()).ToPacket());
            Log($"{client.Name}: Requested the file list.");
        }

        private void HandleFileTransfer(Client client, FileTransferPacket packet)
        {
            _fileSystem.AddFile(client.Name, packet.FileName, packet.FileData, out string message);
            Log($"{client.Name}: Uploaded {packet.FileName}: {message}");
            client.Connection.SendPacket(new MessagePacket($"Uploaded {packet.FileName}: {message}").ToPacket());
        }

        private void HandleMessagePacket(Client client, MessagePacket messagePacket)
        {
            Log($"Message from {client.Name}: {messagePacket.Message}");
        }

        private void HandleLoginRequest(Client client, LoginRequestPacket request)
        {
            Log($"{client.ID}: Requested name {request.Name}");
            lock (_clientsLock)
            {
                if (!NameAlreadyConnected(request.Name))
                {
                    Log($"{client.ID}: Name granted");
                    client.Name = request.Name;
                    client.Connection.SendPacket(new LoginResponsePacket(client.ID, true).ToPacket());
                    UpdateClientsList();
                }
                else
                {
                    Log($"{client.ID}: Name already exists");
                    client.Connection.SendPacket(new LoginResponsePacket(client.ID, false).ToPacket());
                    // Allow client to receive response before closing the connection
                    Task.Delay(100).ContinueWith(_ => _server.CloseAndRemoveConnection(client.ID));
                }
            }
        }

        private bool NameAlreadyConnected(string name)
        {
            lock (_clientsLock)
            {
                return _clients.Values.Any(c => c.Name == name);
            }
        }

        public void OnListeningStateChanged(bool isListening)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnListeningStateChanged(isListening)));
                return;
            }

            btnListenStop.Text = isListening ? "Stop" : "Listen";
            lblServerState.Text = isListening ? "Listening" : "Stopped";
        }

        public void Result(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => Result(message)));
                return;
            }

            txResult.Text = message;
        }

        public void Log(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => Log(message)));
                return;
            }
            listLog.Items.Add(message);
            listLog.TopIndex = listLog.Items.Count - 1;
        }

        private void UpdateClientsList()
        {
            // Ensure updates happen on the UI thread
            if (listClients.InvokeRequired)
            {
                listClients.Invoke(new Action(() => UpdateClientsList()));
                return;
            }

            // Clear the existing list
            listClients.Items.Clear();

            // Add new items to the ListBox
            foreach (var client in _clients)
            {
                string displayText = $"{client.Value.Name}";
                listClients.Items.Add(displayText);
            }
        }


        private void btnListenStop_Click(object sender, EventArgs e)
        {
            if (!_listening)
            {
                if (int.TryParse(boxPort.Text, out int port))
                {
                    _listening = _server.Run(port);
                }
                else
                {
                    Result("Invalid port number.");
                }
            }
            else
            {
                _server.Stop();
                _listening = false;
            }

            OnListeningStateChanged(_listening);
        }

        private void btnPickDirectory_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                _directoryPicked = true;
                _directoryPath = folderBrowserDialog1.SelectedPath;
                txDirectory.Text = _directoryPath;
                _fileSystem = new FileSystem(_directoryPath);
                groupBox1.Enabled = true;
                groupBox3.Enabled = true;
            }
        }

        private void ServerForm_Load(object sender, EventArgs e) { }

        private void listClients_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }

    public class Client
    {
        public Guid ID { get; }
        public string Name { get; set; }
        public TCPConnection Connection { get; }

        public Client(Guid id, string name, TCPConnection connection)
        {
            ID = id;
            Name = name;
            Connection = connection;
        }
    }
}
