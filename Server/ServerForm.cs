using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using Shared;

namespace Server
{
    public class ServerForm : Form
    {
        private TextBox txtPort;
        private Button btnStart;
        private Button btnStop;
        private ListBox lstUsers;
        private ListBox lstRooms;
        private RichTextBox rtbLogs;
        private Label lblUsers;
        private Label lblRooms;
        private Button btnDeleteServerRoom;

        private ServerManager _server;
        private IMessageRepository _repo;
        private Timer _refreshTimer;

        public ServerForm()
        {
            InitializeComponent();
            _repo = new SqliteMessageRepository();

            _refreshTimer = new Timer();
            _refreshTimer.Interval = 2000;
            _refreshTimer.Tick += RefreshTimer_Tick;

            // Redirect Console output to RichTextBox
            Console.SetOut(new TextBoxWriter(rtbLogs));
        }

        private void InitializeComponent()
        {
            this.Text = "LAN Chat Server Manager";
            this.Size = new Size(800, 500);
            this.MinimumSize = new Size(600, 400);

            // Control Panel
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 50 };
            Label lblPort = new Label { Text = "Port:", AutoSize = true, Location = new Point(10, 15) };
            txtPort = new TextBox { Text = "8888", Location = new Point(50, 12), Width = 80 };
            btnStart = new Button { Text = "Start Server", Location = new Point(140, 10), Width = 100, BackColor = Color.LightGreen };
            btnStop = new Button { Text = "Stop Server", Location = new Point(250, 10), Width = 100, Enabled = false, BackColor = Color.LightPink };
            
            btnStart.Click += BtnStart_Click;
            btnStop.Click += BtnStop_Click;

            pnlTop.Controls.Add(lblPort);
            pnlTop.Controls.Add(txtPort);
            pnlTop.Controls.Add(btnStart);
            pnlTop.Controls.Add(btnStop);

            // Lists Panel (Users and Rooms)
            TableLayoutPanel tlpLists = new TableLayoutPanel { Dock = DockStyle.Right, Width = 300, ColumnCount = 1, RowCount = 5 };
            tlpLists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLists.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tlpLists.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpLists.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tlpLists.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpLists.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));

            lblUsers = new Label { Text = "Online Users (0)", Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft, Font = new Font(Font, FontStyle.Bold) };
            lstUsers = new ListBox { Dock = DockStyle.Fill };
            
            lblRooms = new Label { Text = "Active Rooms (0)", Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft, Font = new Font(Font, FontStyle.Bold) };
            lstRooms = new ListBox { Dock = DockStyle.Fill };

            btnDeleteServerRoom = new Button { Text = "Force Delete Selected Room", Dock = DockStyle.Fill, BackColor = Color.LightCoral };
            btnDeleteServerRoom.Click += BtnDeleteServerRoom_Click;

            tlpLists.Controls.Add(lblUsers, 0, 0);
            tlpLists.Controls.Add(lstUsers, 0, 1);
            tlpLists.Controls.Add(lblRooms, 0, 2);
            tlpLists.Controls.Add(lstRooms, 0, 3);
            tlpLists.Controls.Add(btnDeleteServerRoom, 0, 4);

            // Logs Panel
            Panel pnlLogs = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            Label lblLogs = new Label { Text = "Server Logs", Dock = DockStyle.Top, Height = 25, Font = new Font(Font, FontStyle.Bold) };
            rtbLogs = new RichTextBox { Dock = DockStyle.Fill, ReadOnly = true, BackColor = Color.Black, ForeColor = Color.Lime, Font = new Font("Consolas", 10F) };
            
            pnlLogs.Controls.Add(rtbLogs);
            pnlLogs.Controls.Add(lblLogs);

            // Add to Form
            this.Controls.Add(pnlLogs);
            this.Controls.Add(tlpLists);
            this.Controls.Add(pnlTop);

            this.FormClosing += ServerForm_FormClosing;
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtPort.Text, out int port))
            {
                try
                {
                    _server = new ServerManager(port, _repo);
                    _server.Start();
                    
                    btnStart.Enabled = false;
                    txtPort.Enabled = false;
                    btnStop.Enabled = true;
                    _refreshTimer.Start();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to start server: " + ex.Message, "Error");
                }
            }
            else
            {
                MessageBox.Show("Invalid port number.", "Error");
            }
        }

        private void BtnStop_Click(object sender, EventArgs e)
        {
            try
            {
                _refreshTimer.Stop();
                if (_server != null)
                {
                    _server.Stop();
                    _server = null;
                }
                
                btnStart.Enabled = true;
                txtPort.Enabled = true;
                btnStop.Enabled = false;
                
                lstUsers.Items.Clear();
                lstRooms.Items.Clear();
                Console.WriteLine("Server stopped.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to stop server: " + ex.Message, "Error");
            }
        }

        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            if (_server == null) return;

            // Refresh Users
            var users = _server.GetOnlineUsers();
            lblUsers.Text = $"Online Users ({users.Count})";
            lstUsers.BeginUpdate();
            lstUsers.Items.Clear();
            foreach (var u in users) lstUsers.Items.Add(u);
            lstUsers.EndUpdate();

            // Refresh Rooms
            var rooms = _server.GetActiveRooms();
            lblRooms.Text = $"Active Rooms ({rooms.Count})";
            
            string selectedRoom = lstRooms.SelectedItem?.ToString();
            
            lstRooms.BeginUpdate();
            lstRooms.Items.Clear();
            foreach (var r in rooms) 
            {
                lstRooms.Items.Add(r);
                if (selectedRoom != null && r == selectedRoom)
                    lstRooms.SelectedItem = r;
            }
            lstRooms.EndUpdate();
        }

        private void BtnDeleteServerRoom_Click(object sender, EventArgs e)
        {
            if (_server == null || lstRooms.SelectedItem == null) return;
            
            string selected = lstRooms.SelectedItem.ToString();
            int lastIndex = selected.LastIndexOf(" (");
            if (lastIndex > 0)
            {
                string roomName = selected.Substring(0, lastIndex);
                if (MessageBox.Show($"Are you sure you want to forcefully delete room '{roomName}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    var room = _server.GetRoom(roomName);
                    if (room != null)
                    {
                        _server.DeleteRoomForcefully(room);
                        MessageBox.Show("Room deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void ServerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_server != null)
            {
                _server.Stop();
            }
        }
    }

    public class TextBoxWriter : System.IO.TextWriter
    {
        private RichTextBox _rtb;
        public TextBoxWriter(RichTextBox rtb) { _rtb = rtb; }
        public override void Write(char value) { AppendText(value.ToString()); }
        public override void Write(string value) { AppendText(value); }
        public override void WriteLine(string value) { AppendText(value + "\n"); }
        private void AppendText(string text)
        {
            if (_rtb.IsDisposed) return;
            if (_rtb.InvokeRequired) _rtb.BeginInvoke(new Action(() => { _rtb.AppendText(text); _rtb.ScrollToCaret(); }));
            else { _rtb.AppendText(text); _rtb.ScrollToCaret(); }
        }
        public override System.Text.Encoding Encoding => System.Text.Encoding.UTF8;
    }
}
