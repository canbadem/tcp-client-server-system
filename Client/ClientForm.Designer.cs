namespace Client
{
    partial class ClientForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            lblName = new Label();
            boxName = new TextBox();
            lblPort = new Label();
            lblIP = new Label();
            boxPort = new TextBox();
            boxIP = new TextBox();
            lblConnectionState = new Label();
            btnConnectDisconnect = new Button();
            groupBox2 = new GroupBox();
            btnUpload = new Button();
            lblPath = new Label();
            btnPickFileUpload = new Button();
            groupBox3 = new GroupBox();
            btnRefresh = new Button();
            listFiles = new ListBox();
            groupBox4 = new GroupBox();
            btnDownload = new Button();
            btnDeleteFile = new Button();
            boxFileowner = new TextBox();
            boxFilename = new TextBox();
            label3 = new Label();
            label2 = new Label();
            groupBox5 = new GroupBox();
            listNotification = new ListBox();
            groupBox6 = new GroupBox();
            listLog = new ListBox();
            txResult = new TextBox();
            openFileDialog1 = new OpenFileDialog();
            groupBox7 = new GroupBox();
            txDownloadDirectory = new TextBox();
            btnPickDirectory = new Button();
            folderBrowserDialog1 = new FolderBrowserDialog();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox6.SuspendLayout();
            groupBox7.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblName);
            groupBox1.Controls.Add(boxName);
            groupBox1.Controls.Add(lblPort);
            groupBox1.Controls.Add(lblIP);
            groupBox1.Controls.Add(boxPort);
            groupBox1.Controls.Add(boxIP);
            groupBox1.Controls.Add(lblConnectionState);
            groupBox1.Controls.Add(btnConnectDisconnect);
            groupBox1.Location = new Point(13, 11);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(215, 213);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Connection";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(0, 113);
            lblName.Name = "lblName";
            lblName.Size = new Size(52, 20);
            lblName.TabIndex = 7;
            lblName.Text = "Name:";
            // 
            // boxName
            // 
            boxName.Location = new Point(51, 113);
            boxName.Name = "boxName";
            boxName.Size = new Size(133, 27);
            boxName.TabIndex = 6;
            boxName.Text = "Can";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(7, 67);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(38, 20);
            lblPort.TabIndex = 5;
            lblPort.Text = "Port:";
            // 
            // lblIP
            // 
            lblIP.AutoSize = true;
            lblIP.Location = new Point(21, 29);
            lblIP.Name = "lblIP";
            lblIP.Size = new Size(24, 20);
            lblIP.TabIndex = 4;
            lblIP.Text = "IP:";
            // 
            // boxPort
            // 
            boxPort.Location = new Point(51, 67);
            boxPort.Name = "boxPort";
            boxPort.Size = new Size(133, 27);
            boxPort.TabIndex = 3;
            boxPort.Text = "25565";
            // 
            // boxIP
            // 
            boxIP.Location = new Point(51, 27);
            boxIP.Name = "boxIP";
            boxIP.Size = new Size(133, 27);
            boxIP.TabIndex = 2;
            boxIP.Text = "127.0.0.1";
            // 
            // lblConnectionState
            // 
            lblConnectionState.AutoSize = true;
            lblConnectionState.Location = new Point(64, 181);
            lblConnectionState.Name = "lblConnectionState";
            lblConnectionState.Size = new Size(99, 20);
            lblConnectionState.TabIndex = 1;
            lblConnectionState.Text = "Disconnected";
            // 
            // btnConnectDisconnect
            // 
            btnConnectDisconnect.Location = new Point(51, 149);
            btnConnectDisconnect.Name = "btnConnectDisconnect";
            btnConnectDisconnect.Size = new Size(133, 29);
            btnConnectDisconnect.TabIndex = 0;
            btnConnectDisconnect.Text = "Connect";
            btnConnectDisconnect.UseVisualStyleBackColor = true;
            btnConnectDisconnect.Click += btnConnectDisconnect_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnUpload);
            groupBox2.Controls.Add(lblPath);
            groupBox2.Controls.Add(btnPickFileUpload);
            groupBox2.Location = new Point(13, 231);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(215, 89);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Upload";
            // 
            // btnUpload
            // 
            btnUpload.Location = new Point(7, 56);
            btnUpload.Name = "btnUpload";
            btnUpload.Size = new Size(202, 29);
            btnUpload.TabIndex = 2;
            btnUpload.Text = "Upload";
            btnUpload.UseVisualStyleBackColor = true;
            btnUpload.Click += btnUpload_Click;
            // 
            // lblPath
            // 
            lblPath.AutoSize = true;
            lblPath.Location = new Point(7, 25);
            lblPath.Name = "lblPath";
            lblPath.Size = new Size(86, 20);
            lblPath.TabIndex = 1;
            lblPath.Text = "Example.txt";
            // 
            // btnPickFileUpload
            // 
            btnPickFileUpload.Location = new Point(141, 21);
            btnPickFileUpload.Name = "btnPickFileUpload";
            btnPickFileUpload.Size = new Size(69, 29);
            btnPickFileUpload.TabIndex = 0;
            btnPickFileUpload.Text = "Pick";
            btnPickFileUpload.UseVisualStyleBackColor = true;
            btnPickFileUpload.Click += btnPickFileUpload_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnRefresh);
            groupBox3.Controls.Add(listFiles);
            groupBox3.Location = new Point(243, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(294, 439);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Files";
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(11, 396);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(267, 29);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // listFiles
            // 
            listFiles.FormattingEnabled = true;
            listFiles.Location = new Point(11, 24);
            listFiles.Name = "listFiles";
            listFiles.Size = new Size(267, 364);
            listFiles.TabIndex = 0;
            listFiles.SelectedIndexChanged += listFiles_SelectedIndexChanged;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btnDownload);
            groupBox4.Controls.Add(btnDeleteFile);
            groupBox4.Controls.Add(boxFileowner);
            groupBox4.Controls.Add(boxFilename);
            groupBox4.Controls.Add(label3);
            groupBox4.Controls.Add(label2);
            groupBox4.Location = new Point(543, 12);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(211, 291);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "Selected File";
            // 
            // btnDownload
            // 
            btnDownload.Enabled = false;
            btnDownload.Location = new Point(5, 240);
            btnDownload.Name = "btnDownload";
            btnDownload.Size = new Size(198, 29);
            btnDownload.TabIndex = 5;
            btnDownload.Text = "Download";
            btnDownload.UseVisualStyleBackColor = true;
            btnDownload.Click += btnDownload_Click;
            // 
            // btnDeleteFile
            // 
            btnDeleteFile.Location = new Point(5, 205);
            btnDeleteFile.Name = "btnDeleteFile";
            btnDeleteFile.Size = new Size(199, 29);
            btnDeleteFile.TabIndex = 4;
            btnDeleteFile.Text = "Delete";
            btnDeleteFile.UseVisualStyleBackColor = true;
            btnDeleteFile.Click += btnDeleteFile_Click;
            // 
            // boxFileowner
            // 
            boxFileowner.Location = new Point(6, 155);
            boxFileowner.Name = "boxFileowner";
            boxFileowner.ReadOnly = true;
            boxFileowner.Size = new Size(197, 27);
            boxFileowner.TabIndex = 3;
            // 
            // boxFilename
            // 
            boxFilename.Location = new Point(6, 48);
            boxFilename.Multiline = true;
            boxFilename.Name = "boxFilename";
            boxFilename.ReadOnly = true;
            boxFilename.Size = new Size(197, 69);
            boxFilename.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 132);
            label3.Name = "label3";
            label3.Size = new Size(55, 20);
            label3.TabIndex = 1;
            label3.Text = "Owner:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 25);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 0;
            label2.Text = "Name:";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(listNotification);
            groupBox5.Location = new Point(12, 497);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(736, 113);
            groupBox5.TabIndex = 4;
            groupBox5.TabStop = false;
            groupBox5.Text = "Notifications";
            // 
            // listNotification
            // 
            listNotification.FormattingEnabled = true;
            listNotification.Location = new Point(6, 26);
            listNotification.Name = "listNotification";
            listNotification.Size = new Size(724, 84);
            listNotification.TabIndex = 0;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(listLog);
            groupBox6.Location = new Point(12, 608);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(742, 253);
            groupBox6.TabIndex = 5;
            groupBox6.TabStop = false;
            groupBox6.Text = "Log";
            // 
            // listLog
            // 
            listLog.FormattingEnabled = true;
            listLog.Location = new Point(8, 26);
            listLog.Name = "listLog";
            listLog.Size = new Size(728, 224);
            listLog.TabIndex = 0;
            // 
            // txResult
            // 
            txResult.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txResult.Location = new Point(34, 457);
            txResult.Name = "txResult";
            txResult.ReadOnly = true;
            txResult.Size = new Size(697, 34);
            txResult.TabIndex = 6;
            txResult.Text = "Please connect to a server.";
            txResult.TextAlign = HorizontalAlignment.Center;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(txDownloadDirectory);
            groupBox7.Controls.Add(btnPickDirectory);
            groupBox7.Location = new Point(13, 326);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(215, 125);
            groupBox7.TabIndex = 7;
            groupBox7.TabStop = false;
            groupBox7.Text = "Download Directory";
            // 
            // txDownloadDirectory
            // 
            txDownloadDirectory.Location = new Point(11, 25);
            txDownloadDirectory.Multiline = true;
            txDownloadDirectory.Name = "txDownloadDirectory";
            txDownloadDirectory.ReadOnly = true;
            txDownloadDirectory.Size = new Size(198, 57);
            txDownloadDirectory.TabIndex = 1;
            txDownloadDirectory.Text = "Not Picked";
            // 
            // btnPickDirectory
            // 
            btnPickDirectory.Location = new Point(11, 88);
            btnPickDirectory.Name = "btnPickDirectory";
            btnPickDirectory.Size = new Size(198, 29);
            btnPickDirectory.TabIndex = 0;
            btnPickDirectory.Text = "Pick";
            btnPickDirectory.UseVisualStyleBackColor = true;
            btnPickDirectory.Click += btnPickDirectory_Click;
            // 
            // ClientForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(774, 883);
            Controls.Add(groupBox7);
            Controls.Add(txResult);
            Controls.Add(groupBox6);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "ClientForm";
            Text = "\"";
            Load += ClientForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox6.ResumeLayout(false);
            groupBox7.ResumeLayout(false);
            groupBox7.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnConnectDisconnect;
        private Label lblConnectionState;
        private Label lblPort;
        private Label lblIP;
        private TextBox boxPort;
        private TextBox boxIP;
        private Label lblName;
        private TextBox boxName;
        private GroupBox groupBox2;
        private Button btnPickFileUpload;
        private Label lblPath;
        private Button btnUpload;
        private GroupBox groupBox3;
        private ListBox listFiles;
        private Button btnRefresh;
        private GroupBox groupBox4;
        private Label label2;
        private Label label3;
        private TextBox boxFilename;
        private TextBox boxFileowner;
        private Button btnDeleteFile;
        private Button btnDownload;
        private GroupBox groupBox5;
        private ListBox listNotification;
        private GroupBox groupBox6;
        private ListBox listLog;
        private TextBox txResult;
        private OpenFileDialog openFileDialog1;
        private GroupBox groupBox7;
        private TextBox txDownloadDirectory;
        private Button btnPickDirectory;
        private FolderBrowserDialog folderBrowserDialog1;
    }
}
