namespace Client
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.rtbChat = new System.Windows.Forms.RichTextBox();
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.txtIP = new System.Windows.Forms.TextBox();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.lblIP = new System.Windows.Forms.Label();
            this.lblPort = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            
            // Khai báo giao diện tạo phòng
            this.txtRoomName = new System.Windows.Forms.TextBox();
            this.txtRoomPass = new System.Windows.Forms.TextBox();
            this.numMaxUsers = new System.Windows.Forms.NumericUpDown();
            this.btnCreateRoom = new System.Windows.Forms.Button();
            this.btnJoinRoom = new System.Windows.Forms.Button();
            this.lblRoomName = new System.Windows.Forms.Label();
            this.lblRoomPass = new System.Windows.Forms.Label();
            this.lblMaxUser = new System.Windows.Forms.Label();
            
            ((System.ComponentModel.ISupportInitialize)(this.numMaxUsers)).BeginInit();
            this.SuspendLayout();

            // System Connection
            this.lblIP.AutoSize = true;
            this.lblIP.Location = new System.Drawing.Point(12, 15);
            this.lblIP.Text = "IP:";
            
            this.txtIP.Location = new System.Drawing.Point(35, 12);
            this.txtIP.Size = new System.Drawing.Size(80, 20);
            this.txtIP.Text = "127.0.0.1";

            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(120, 15);
            this.lblPort.Text = "Port:";

            this.txtPort.Location = new System.Drawing.Point(150, 12);
            this.txtPort.Size = new System.Drawing.Size(40, 20);
            this.txtPort.Text = "8888";

            this.lblUser.AutoSize = true;
            this.lblUser.Location = new System.Drawing.Point(195, 15);
            this.lblUser.Text = "User:";

            this.txtUsername.Location = new System.Drawing.Point(230, 12);
            this.txtUsername.Size = new System.Drawing.Size(80, 20);
            this.txtUsername.Text = "User" + new System.Random().Next(1000);

            this.btnLogin.Location = new System.Drawing.Point(320, 10);
            this.btnLogin.Size = new System.Drawing.Size(80, 23);
            this.btnLogin.Text = "Connect";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            // Room Management
            this.lblRoomName.AutoSize = true;
            this.lblRoomName.Location = new System.Drawing.Point(12, 45);
            this.lblRoomName.Text = "Room:";

            this.txtRoomName.Location = new System.Drawing.Point(55, 42);
            this.txtRoomName.Size = new System.Drawing.Size(90, 20);
            this.txtRoomName.Enabled = false;

            this.lblRoomPass.AutoSize = true;
            this.lblRoomPass.Location = new System.Drawing.Point(150, 45);
            this.lblRoomPass.Text = "Pass:";

            this.txtRoomPass.Location = new System.Drawing.Point(185, 42);
            this.txtRoomPass.Size = new System.Drawing.Size(60, 20);
            this.txtRoomPass.Enabled = false;

            this.lblMaxUser.AutoSize = true;
            this.lblMaxUser.Location = new System.Drawing.Point(250, 45);
            this.lblMaxUser.Text = "Max:";

            this.numMaxUsers.Location = new System.Drawing.Point(280, 42);
            this.numMaxUsers.Size = new System.Drawing.Size(40, 20);
            this.numMaxUsers.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            this.numMaxUsers.Value = new decimal(new int[] { 10, 0, 0, 0 });
            this.numMaxUsers.Enabled = false;

            this.btnCreateRoom.Location = new System.Drawing.Point(330, 40);
            this.btnCreateRoom.Size = new System.Drawing.Size(60, 23);
            this.btnCreateRoom.Text = "Create";
            this.btnCreateRoom.Enabled = false;
            this.btnCreateRoom.Click += new System.EventHandler(this.btnCreateRoom_Click);

            this.btnJoinRoom.Location = new System.Drawing.Point(395, 40);
            this.btnJoinRoom.Size = new System.Drawing.Size(60, 23);
            this.btnJoinRoom.Text = "Join";
            this.btnJoinRoom.Enabled = false;
            this.btnJoinRoom.Click += new System.EventHandler(this.btnJoinRoom_Click);

            this.btnDeleteRoom = new System.Windows.Forms.Button();
            this.btnDeleteRoom.Location = new System.Drawing.Point(400, 10);
            this.btnDeleteRoom.Size = new System.Drawing.Size(80, 23);
            this.btnDeleteRoom.Text = "Delete Room";
            this.btnDeleteRoom.Enabled = false;
            this.btnDeleteRoom.Click += new System.EventHandler(this.btnDeleteRoom_Click);

            // Chat UI
            this.lblCurrentRoom = new System.Windows.Forms.Label();
            this.lblCurrentRoom.AutoSize = true;
            this.lblCurrentRoom.Location = new System.Drawing.Point(12, 70);
            this.lblCurrentRoom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentRoom.Text = "Not in any room";

            this.rtbChat.Location = new System.Drawing.Point(12, 90);
            this.rtbChat.ReadOnly = true;
            this.rtbChat.Size = new System.Drawing.Size(460, 210);
            this.rtbChat.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbChat.Font = new System.Drawing.Font("Segoe UI Emoji", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbChat.VScroll += new System.EventHandler(this.rtbChat_VScroll);
            this.rtbChat.LinkClicked += new System.Windows.Forms.LinkClickedEventHandler(this.rtbChat_LinkClicked);
            
            this.txtMessage.Location = new System.Drawing.Point(12, 308);
            this.txtMessage.Size = new System.Drawing.Size(302, 25);
            this.txtMessage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMessage.Font = new System.Drawing.Font("Segoe UI Emoji", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMessage.Enabled = false;

            this.btnFile = new System.Windows.Forms.Button();
            this.btnFile.Location = new System.Drawing.Point(320, 306);
            this.btnFile.Size = new System.Drawing.Size(33, 25);
            this.btnFile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFile.Text = "📎";
            this.btnFile.Enabled = false;
            this.btnFile.Click += new System.EventHandler(this.btnFile_Click);

            this.btnEmoji = new System.Windows.Forms.Button();
            this.btnEmoji.Location = new System.Drawing.Point(358, 306);
            this.btnEmoji.Size = new System.Drawing.Size(33, 25);
            this.btnEmoji.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEmoji.Text = "😊";
            this.btnEmoji.Enabled = false;
            this.btnEmoji.Click += new System.EventHandler(this.btnEmoji_Click);
            
            this.btnSend.Location = new System.Drawing.Point(397, 306);
            this.btnSend.Size = new System.Drawing.Size(75, 25);
            this.btnSend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSend.Text = "Send";
            this.btnSend.Enabled = false;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(490, 340);
            
            this.Controls.Add(this.lblIP);
            this.Controls.Add(this.txtIP);
            this.Controls.Add(this.lblPort);
            this.Controls.Add(this.txtPort);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnDeleteRoom);

            this.Controls.Add(this.lblRoomName);
            this.Controls.Add(this.txtRoomName);
            this.Controls.Add(this.lblRoomPass);
            this.Controls.Add(this.txtRoomPass);
            this.Controls.Add(this.lblMaxUser);
            this.Controls.Add(this.numMaxUsers);
            this.Controls.Add(this.btnCreateRoom);
            this.Controls.Add(this.btnJoinRoom);

            this.Controls.Add(this.lblCurrentRoom);
            this.Controls.Add(this.rtbChat);
            this.Controls.Add(this.txtMessage);
            this.Controls.Add(this.btnFile);
            this.Controls.Add(this.btnEmoji);
            this.Controls.Add(this.btnSend);

            this.Name = "Form1";
            this.Text = "LAN Chat Client (Logical Rooms)";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            
            ((System.ComponentModel.ISupportInitialize)(this.numMaxUsers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.RichTextBox rtbChat;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label lblIP;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.Label lblUser;
        
        private System.Windows.Forms.TextBox txtRoomName;
        private System.Windows.Forms.TextBox txtRoomPass;
        private System.Windows.Forms.NumericUpDown numMaxUsers;
        private System.Windows.Forms.Button btnCreateRoom;
        private System.Windows.Forms.Button btnJoinRoom;
        private System.Windows.Forms.Button btnDeleteRoom;
        private System.Windows.Forms.Button btnFile;
        private System.Windows.Forms.Button btnEmoji;
        private System.Windows.Forms.Label lblRoomName;
        private System.Windows.Forms.Label lblRoomPass;
        private System.Windows.Forms.Label lblMaxUser;
        private System.Windows.Forms.Label lblCurrentRoom;
    }
}
