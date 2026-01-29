namespace Server
{
    partial class ServerForm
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
            lblPort = new Label();
            boxPort = new TextBox();
            lblServerState = new Label();
            btnListenStop = new Button();
            groupBox2 = new GroupBox();
            txDirectory = new TextBox();
            btnPickDirectory = new Button();
            groupBox3 = new GroupBox();
            listClients = new ListBox();
            groupBox6 = new GroupBox();
            listLog = new ListBox();
            txResult = new TextBox();
            folderBrowserDialog1 = new FolderBrowserDialog();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox6.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblPort);
            groupBox1.Controls.Add(boxPort);
            groupBox1.Controls.Add(lblServerState);
            groupBox1.Controls.Add(btnListenStop);
            groupBox1.Enabled = false;
            groupBox1.Location = new Point(11, 145);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(192, 112);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Connection";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(6, 23);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(38, 20);
            lblPort.TabIndex = 5;
            lblPort.Text = "Port:";
            // 
            // boxPort
            // 
            boxPort.Location = new Point(50, 23);
            boxPort.Name = "boxPort";
            boxPort.Size = new Size(133, 27);
            boxPort.TabIndex = 3;
            boxPort.Text = "25565";
            // 
            // lblServerState
            // 
            lblServerState.AutoSize = true;
            lblServerState.Location = new Point(59, 88);
            lblServerState.Name = "lblServerState";
            lblServerState.Size = new Size(66, 20);
            lblServerState.TabIndex = 1;
            lblServerState.Text = "Stopped";
            // 
            // btnListenStop
            // 
            btnListenStop.Location = new Point(6, 56);
            btnListenStop.Name = "btnListenStop";
            btnListenStop.Size = new Size(177, 29);
            btnListenStop.TabIndex = 0;
            btnListenStop.Text = "Listen";
            btnListenStop.UseVisualStyleBackColor = true;
            btnListenStop.Click += btnListenStop_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txDirectory);
            groupBox2.Controls.Add(btnPickDirectory);
            groupBox2.Location = new Point(11, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(192, 125);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Directory";
            // 
            // txDirectory
            // 
            txDirectory.Location = new Point(11, 25);
            txDirectory.Multiline = true;
            txDirectory.Name = "txDirectory";
            txDirectory.ReadOnly = true;
            txDirectory.Size = new Size(172, 57);
            txDirectory.TabIndex = 1;
            txDirectory.Text = "Not Picked";
            // 
            // btnPickDirectory
            // 
            btnPickDirectory.Location = new Point(11, 88);
            btnPickDirectory.Name = "btnPickDirectory";
            btnPickDirectory.Size = new Size(171, 29);
            btnPickDirectory.TabIndex = 0;
            btnPickDirectory.Text = "Pick";
            btnPickDirectory.UseVisualStyleBackColor = true;
            btnPickDirectory.Click += btnPickDirectory_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(listClients);
            groupBox3.Enabled = false;
            groupBox3.Location = new Point(217, 12);
            groupBox3.Margin = new Padding(3, 4, 3, 4);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 4, 3, 4);
            groupBox3.Size = new Size(151, 241);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Clients";
            // 
            // listClients
            // 
            listClients.FormattingEnabled = true;
            listClients.Location = new Point(7, 25);
            listClients.Margin = new Padding(3, 4, 3, 4);
            listClients.Name = "listClients";
            listClients.Size = new Size(137, 204);
            listClients.TabIndex = 0;
            listClients.SelectedIndexChanged += listClients_SelectedIndexChanged;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(listLog);
            groupBox6.Location = new Point(375, 15);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(742, 337);
            groupBox6.TabIndex = 6;
            groupBox6.TabStop = false;
            groupBox6.Text = "Log";
            // 
            // listLog
            // 
            listLog.FormattingEnabled = true;
            listLog.Location = new Point(7, 21);
            listLog.Name = "listLog";
            listLog.Size = new Size(723, 304);
            listLog.TabIndex = 0;
            // 
            // txResult
            // 
            txResult.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txResult.Location = new Point(11, 276);
            txResult.Margin = new Padding(3, 4, 3, 4);
            txResult.Multiline = true;
            txResult.Name = "txResult";
            txResult.ReadOnly = true;
            txResult.Size = new Size(349, 52);
            txResult.TabIndex = 7;
            // 
            // ServerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1115, 360);
            Controls.Add(txResult);
            Controls.Add(groupBox6);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "ServerForm";
            Text = "Server";
            Load += ServerForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox6.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label lblPort;
        private TextBox boxPort;
        private Label lblServerState;
        private Button btnListenStop;
        private GroupBox groupBox2;
        private Button btnPickDirectory;
        private TextBox txDirectory;
        private GroupBox groupBox3;
        private ListBox listClients;
        private GroupBox groupBox6;
        private ListBox listLog;
        private TextBox txResult;
        private FolderBrowserDialog folderBrowserDialog1;
    }
}
