using System.IO;
using System.Net.Sockets;
using System.Windows.Forms;
using Client.Packets;

namespace Client
{
    public partial class ClientForm : Form
    {
        private readonly TCPClient _tcpClient;
        private Thread _networkThread;
        private bool _connected = false;
        private string _name = string.Empty;
        private string _path = string.Empty;
        private Dictionary<string, File> _fileMapping = new();
        private File _selectedFile;
        private string _directoryPath = string.Empty;
        public ClientForm()
        {
            InitializeComponent();
            _tcpClient = new TCPClient(OnConnectionStateChanged, this);
            OnConnectionStateChanged(false);
        }

        public void ProcessPackets(Packet packet)
        {
            try
            {
                Log($"Processing Packet: Type = {packet.Type}, Length = {packet.Data.Length}");

                switch (packet.Type)
                {
                    case PacketType.Message:
                        Result(MessagePacket.FromPacket(packet).Message);
                        break;
                    case PacketType.Notification:
                        HandleNotificationPacket(NotificationPacket.FromPacket(packet));
                        break;
                    case PacketType.LoginResponse:
                        HandleLoginResponse(LoginResponsePacket.FromPacket(packet));
                        break;
                    case PacketType.FileTransfer:
                        HandleFileTransfer(FileTransferPacket.FromPacket(packet));
                        break;
                    case PacketType.FileListResponse:
                        HandleFileListResponse(FileListResponsePacket.FromPacket(packet));
                        break;
                    case PacketType.FileDeleteResponse:
                        HandleFileDeleteResponse(FileDeleteResponsePacket.FromPacket(packet));
                        break;
                    default:
                        Log($"Unknown packet type: {packet.Type}");
                        break;
                }
            }
            catch (Exception ex)
            {
                Log($"Error processing packet: {ex.Message}");
            }
        }

        public void HandleNotificationPacket(NotificationPacket packet)
        {
            AddNotification(packet.Message);
        }

        public void HandleFileDeleteResponse(FileDeleteResponsePacket packet)
        {
            Result(packet.Message);
        }

        public void HandleFileListResponse(FileListResponsePacket packet)
        {
            UpdateFileList(listFiles, packet.Files);
        }

        public void HandleFileTransfer(FileTransferPacket packet)
        {
            try
            {
                if (!Directory.Exists(_directoryPath))
                {
                    Directory.CreateDirectory(_directoryPath);
                }

                // Extract file details from the packet
                string filename = packet.FileName;
                byte[] fileData = packet.FileData;

                // Define the path to save the file
                string filePath = Path.Combine(_directoryPath, filename);

                // Save the file to the specified path
                System.IO.File.WriteAllBytes(filePath, fileData);

                Log($"File '{filename}' has been saved to '{filePath}'.");
                Result($"File '{filename}' has been saved to '{filePath}'.");

            }
            catch (Exception ex)
            {
                Log($"Error while saving the file: {ex.Message}");
            }
        }

        public void HandleLoginResponse(LoginResponsePacket packet)
        {
            if (packet.Success)
            {
                Log("Successfully logged in.");
                Result($"Logged in as {_name}");
            }
            else
            {
                Log("Name already taken. Disconnecting...");
                Result("Name already taken.");
                _tcpClient.Close();
                OnConnectionStateChanged(false);
            }
        }

        public void OnConnectionStateChanged(bool connected)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => OnConnectionStateChanged(connected)));
                return;
            }

            _connected = connected;

            groupBox2.Enabled = connected;
            groupBox3.Enabled = connected;
            groupBox4.Enabled = connected;
            groupBox5.Enabled = connected;
            groupBox7.Enabled = connected;

            lblConnectionState.Text = connected ? "Connected" : "Disconnected";
            btnConnectDisconnect.Text = connected ? "Disconnect" : "Connect";
        }

        public void RequestFileList()
        {
            var requestPacket = new FileListRequestPacket().ToPacket();
            _tcpClient.SendPacket(requestPacket);
        }

        public void RequestFileDownload(File file)
        {
            var downloadPacket = new FileDownloadRequestPacket(file.Filename, file.Owner).ToPacket();
            _tcpClient.SendPacket(downloadPacket);
        }

        public void RequestFileDelete(File file)
        {
            var deletePacket = new FileDeleteRequestPacket(file.Filename, file.Owner).ToPacket();
            _tcpClient.SendPacket(deletePacket);
        }


        public void SendFile(string filePath)
        {
            if (!_connected)
            {
                Log("Not connected to the server. Cannot send files.");
                return;
            }

            try
            {
                string fileName = Path.GetFileName(filePath);
                byte[] fileData = System.IO.File.ReadAllBytes(filePath);

                FileTransferPacket filePacket = new FileTransferPacket(fileName, fileData);
                Packet packet = filePacket.ToPacket();

                _tcpClient.SendPacket(packet);
                Log($"File '{fileName}' sent successfully.");
            }
            catch (Exception e)
            {
                Log($"Error sending file: {e.Message}");
            }
        }

        public void UploadFile()
        {
            if (!_connected)
                return;

            if (_path == string.Empty)
                return;

            Log($"Sending file {_path}");

            SendFile(_path);
        }

        public void TryConnect()
        {
            if (_connected)
                return;

            _name = boxName.Text;
            string ip = boxIP.Text;
            if (!int.TryParse(boxPort.Text, out int port))
            {
                Result("Port is invalid.");
                return;
            }

            try
            {
                bool connected = _tcpClient.Connect(ip, port);

                if (connected)
                {
                    Log("Connected to server. Sending login request...");

                    _networkThread = new Thread(() =>
                    {
                        _tcpClient.StartReceiving();
                    });

                    _networkThread.IsBackground = true;
                    _networkThread.Start();

                    _tcpClient.SendPacket(new LoginRequestPacket(_name).ToPacket());
                }
                else
                {
                    Result("Failed to connect to server.");
                }
            }
            catch (Exception ex)
            {
                Log($"Error during connection: {ex.Message}");
            }
        }

        public void Disconnect()
        {
            _tcpClient.CancelFlag = true;
        }

        private void UpdateFileList(ListBox listBox, List<File> files)
        {
            // Ensure updates happen on the UI thread
            if (listBox.InvokeRequired)
            {
                listBox.Invoke(new Action(() => UpdateFileList(listBox, files)));
                return;
            }

            // Clear the existing list and mapping
            listBox.Items.Clear();
            _fileMapping.Clear();

            // Add new items to the ListBox and the mapping
            foreach (var file in files)
            {
                string displayText = $"{file.Filename} (Owner: {file.Owner})";
                listBox.Items.Add(displayText);
                _fileMapping[displayText] = file;
            }
        }

        public void Notify(string message)
        {
            if (listNotification.InvokeRequired)
            {
                listNotification.Invoke(new Action(() => listNotification.Items.Add(message)));
            }
            else
            {
                listNotification.Items.Add(message);
            }

            listNotification.TopIndex = listNotification.Items.Count - 1;
        }

        public void Result(string message)
        {
            if (txResult.InvokeRequired)
            {
                txResult.Invoke(new Action(() => txResult.Text = message));
            }
            else
            {
                txResult.Text = message;
            }
        }

        public void AddNotification(string message)
        {
            if (listNotification.InvokeRequired)
            {
                listNotification.Invoke(new Action(() => listNotification.Items.Add(message)));
                listNotification.Invoke(new Action(() => listNotification.TopIndex = listNotification.Items.Count - 1));
            }
            else
            {
                listNotification.Items.Add(message);
                listNotification.TopIndex = listLog.Items.Count - 1;
            }
        }

        public void Log(string message)
        {
            if (listLog.InvokeRequired)
            {
                listLog.Invoke(new Action(() => listLog.Items.Add(message)));
                listLog.Invoke(new Action(() => listLog.TopIndex = listLog.Items.Count - 1));
            }
            else
            {
                listLog.Items.Add(message);
                listLog.TopIndex = listLog.Items.Count - 1;
            }
        }

        private void btnConnectDisconnect_Click(object sender, EventArgs e)
        {
            if (!_connected)
            {
                TryConnect();
            }
            else
            {
                Log("Disconnecting...");
                Disconnect();
            }
        }

        private void ClientForm_Load(object sender, EventArgs e)
        {
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            UploadFile();
        }

        private void btnPickFileUpload_Click(object sender, EventArgs e)
        {
            openFileDialog1.Multiselect = false;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                _path = openFileDialog1.FileName;
                string fileName = Path.GetFileName(_path);
                lblPath.Text = fileName;
            }

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RequestFileList();
        }

        private void listFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listFiles.SelectedItem == null) 
                return;

            string selectedText = listFiles.SelectedItem.ToString();
            if (_fileMapping.TryGetValue(selectedText, out var file))
            {
                _selectedFile = file;
                boxFilename.Text = file.Filename;
                boxFileowner.Text = file.Owner.ToString();
            }

        }

        private void btnDeleteFile_Click(object sender, EventArgs e)
        {
            RequestFileDelete(_selectedFile);
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            RequestFileDownload(_selectedFile);
        }

        private void groupBox7_Enter(object sender, EventArgs e)
        {

        }

        private void btnPickDirectory_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                _directoryPath = folderBrowserDialog1.SelectedPath;
                txDownloadDirectory.Text = _directoryPath;
                btnDownload.Enabled = true;
                groupBox1.Enabled = true;
                groupBox3.Enabled = true;
            }
        }
    }
}
