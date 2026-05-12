using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using Shared;

namespace Client
{
    public partial class Form1 : Form
    {
        private SocketClient _client;
        private int _oldestMessageId = int.MaxValue;
        private bool _isFetchingHistory = false;
        private ToolStripDropDown _emojiDropDown;

        public Form1()
        {
            InitializeComponent();
            InitializeEmojiMenu();
            
            _client = new SocketClient();
            _client.OnPacketReceived += Client_OnPacketReceived;
            _client.OnDisconnected += Client_OnDisconnected;
            _client.OnLoginFailed += Client_OnLoginFailed;
            _client.OnLoginSuccess += Client_OnLoginSuccess;
            _client.OnRoomSuccess += Client_OnRoomSuccess;
            _client.OnRoomError += Client_OnRoomError;
            _client.OnRoomDeleted += Client_OnRoomDeleted;
            _client.OnHistoryResponse += Client_OnHistoryResponse;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (_client.IsConnected)
            {
                _client.Disconnect();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text)) return;

            try
            {
                btnLogin.Enabled = false;
                txtUsername.Enabled = false;
                txtIP.Enabled = false;
                txtPort.Enabled = false;

                _client.Connect(txtIP.Text, int.Parse(txtPort.Text), txtUsername.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection failed: " + ex.Message);
                ResetUIState();
            }
        }

        private void btnCreateRoom_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoomName.Text)) return;
            
            _client.Send(new Packet
            {
                Type = PacketType.CreateRoom,
                RoomName = txtRoomName.Text,
                RoomPassword = txtRoomPass.Text,
                MaxUsers = (int)numMaxUsers.Value
            });
        }

        private void btnJoinRoom_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoomName.Text)) return;

            _client.Send(new Packet
            {
                Type = PacketType.JoinRoom,
                RoomName = txtRoomName.Text,
                RoomPassword = txtRoomPass.Text
            });
        }

        private void btnDeleteRoom_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this room?", "Delete Room", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _client.Send(new Packet
                {
                    Type = PacketType.DeleteRoom
                });
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (!_client.IsConnected || string.IsNullOrWhiteSpace(txtMessage.Text)) return;

            _client.Send(new Packet
            {
                Type = PacketType.PublicMessage,
                Sender = _client.Username,
                Content = txtMessage.Text
            });

            txtMessage.Clear();
        }

        private void Client_OnLoginFailed(string reason)
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;
            this.Invoke(new Action(() =>
            {
                MessageBox.Show("Login failed: " + reason);
                ResetUIState();
            }));
        }

        private void Client_OnLoginSuccess()
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;
            this.Invoke(new Action(() =>
            {
                AppendChat("System", "Connected to Server! Please Create or Join a Room.");
                btnLogin.Text = "Disconnect";
                btnLogin.Enabled = true;

                // Enable Room UI
                txtRoomName.Enabled = true;
                txtRoomPass.Enabled = true;
                numMaxUsers.Enabled = true;
                btnCreateRoom.Enabled = true;
                btnJoinRoom.Enabled = true;
            }));
        }

        private void Client_OnRoomSuccess(string roomName, string msg)
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;
            this.Invoke(new Action(() =>
            {
                lblCurrentRoom.Text = $"Current Room: {roomName}";
                rtbChat.Clear();
                _oldestMessageId = int.MaxValue;
                _isFetchingHistory = false;

                AppendChat("System", msg);
                txtMessage.Enabled = true;
                btnFile.Enabled = true;
                btnEmoji.Enabled = true;
                btnSend.Enabled = true;
                btnDeleteRoom.Enabled = true;
            }));
        }

        private void Client_OnRoomDeleted(string msg)
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;
            this.Invoke(new Action(() =>
            {
                MessageBox.Show(msg, "Room Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblCurrentRoom.Text = "Not in any room";
                txtMessage.Enabled = false;
                btnFile.Enabled = false;
                btnEmoji.Enabled = false;
                btnSend.Enabled = false;
                btnDeleteRoom.Enabled = false;
                AppendChat("System", msg);
            }));
        }

        private void Client_OnRoomError(string error)
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;
            this.Invoke(new Action(() =>
            {
                MessageBox.Show("Room Error: " + error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }));
        }

        private void Client_OnPacketReceived(Packet packet)
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;
            this.Invoke(new Action(() =>
            {
                if (packet.Type == PacketType.PublicMessage)
                {
                    AppendChat(packet.Sender, packet.Content);
                }
            }));
        }

        private void Client_OnDisconnected()
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;
            this.Invoke(new Action(() =>
            {
                ResetUIState();
                AppendChat("System", "Disconnected from server.");
            }));
        }

        private void ResetUIState()
        {
            btnLogin.Text = "Connect";
            btnLogin.Enabled = true;
            txtUsername.Enabled = true;
            txtIP.Enabled = true;
            txtPort.Enabled = true;
            
            // Disable Room UI
            txtRoomName.Enabled = false;
            txtRoomPass.Enabled = false;
            numMaxUsers.Enabled = false;
            btnCreateRoom.Enabled = false;
            btnJoinRoom.Enabled = false;
            btnDeleteRoom.Enabled = false;

            // Disable Chat UI
            txtMessage.Enabled = false;
            btnFile.Enabled = false;
            btnEmoji.Enabled = false;
            btnSend.Enabled = false;
            lblCurrentRoom.Text = "Not in any room";
            
            rtbChat.Clear();
        }

        private void InitializeEmojiMenu()
        {
            _emojiDropDown = new ToolStripDropDown();
            
            FlowLayoutPanel panel = new FlowLayoutPanel();
            panel.Width = 240;
            panel.Height = 180;
            panel.AutoScroll = true;
            panel.BackColor = System.Drawing.Color.White;

            string[] emojis = { 
                "😀", "😃", "😄", "😁", "😆", "😅", "😂", "🤣", "😊", "😇",
                "🙂", "🙃", "😉", "😌", "😍", "🥰", "😘", "😗", "😙", "😚",
                "😋", "😛", "😝", "😜", "🤪", "🤨", "🧐", "🤓", "😎", "🤩",
                "🥳", "😏", "😒", "😞", "😔", "😟", "😕", "🙁", "☹️", "😣",
                "😖", "😫", "😩", "🥺", "😢", "😭", "😤", "😠", "😡", "🤬",
                "🤯", "😳", "🥵", "🥶", "😱", "😨", "😰", "😥", "😓", "🤗",
                "🤔", "🤭", "🤫", "🤥", "😶", "😐", "😑", "😬", "🙄", "😯",
                "👍", "👎", "👏", "🙌", "👐", "🤲", "🤝", "🙏", "❤️", "🔥"
            };

            foreach (var emoji in emojis)
            {
                Label lbl = new Label();
                lbl.Text = emoji;
                lbl.Font = new System.Drawing.Font("Segoe UI Emoji", 16F);
                lbl.AutoSize = true;
                lbl.Cursor = Cursors.Hand;
                lbl.Margin = new Padding(2);
                
                lbl.MouseEnter += (s, e) => { lbl.BackColor = System.Drawing.Color.LightGray; };
                lbl.MouseLeave += (s, e) => { lbl.BackColor = System.Drawing.Color.Transparent; };
                
                lbl.Click += (s, e) => {
                    txtMessage.Text += emoji;
                    txtMessage.SelectionStart = txtMessage.Text.Length;
                    txtMessage.Focus();
                };
                panel.Controls.Add(lbl);
            }

            ToolStripControlHost host = new ToolStripControlHost(panel);
            host.AutoSize = false;
            host.Size = new System.Drawing.Size(240, 180);
            host.Margin = Padding.Empty;
            host.Padding = Padding.Empty;

            _emojiDropDown.Items.Add(host);
        }

        private void btnEmoji_Click(object sender, EventArgs e)
        {
            _emojiDropDown.Show(btnEmoji, new System.Drawing.Point(0, -_emojiDropDown.Height));
        }

        private void btnFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Select a file to send";
                ofd.Filter = "All Files|*.*|Images|*.jpg;*.png;*.jpeg;*.gif;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        FileInfo fi = new FileInfo(ofd.FileName);
                        if (fi.Length > 5 * 1024 * 1024)
                        {
                            MessageBox.Show("File is too large! Maximum allowed is 5MB.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        
                        byte[] fileBytes = File.ReadAllBytes(ofd.FileName);
                        string base64 = Convert.ToBase64String(fileBytes);
                        string msg = $"[FILE:{fi.Name}:{base64}]";
                        
                        _client.Send(new Packet
                        {
                            Type = PacketType.PublicMessage,
                            Sender = _client.Username,
                            Content = msg
                        });
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Could not read file: " + ex.Message, "Error");
                    }
                }
            }
        }

        private void InsertMessageOrImage(string sender, string message, bool insertAtTop)
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;
            this.Invoke(new Action(() =>
            {
                if (message.StartsWith("[FILE:") && message.EndsWith("]"))
                {
                    string[] parts = message.Substring(6, message.Length - 7).Split(new char[] { ':' }, 2);
                    if (parts.Length == 2)
                    {
                        string filename = parts[0];
                        string base64 = parts[1];
                        try
                        {
                            byte[] fileBytes = Convert.FromBase64String(base64);
                            string ext = Path.GetExtension(filename).ToLower();
                            
                            if (ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".gif" || ext == ".bmp")
                            {
                                HorizontalAlignment align = HorizontalAlignment.Left;
                                if (sender == _client.Username) align = HorizontalAlignment.Right;
                                else if (sender == "System") align = HorizontalAlignment.Center;
                                
                                string textHeader = $"[{sender} sent an image: {filename}]\n";
                                int insertPos = insertAtTop ? 0 : rtbChat.TextLength;
                                rtbChat.SelectionStart = insertPos;
                                rtbChat.SelectionLength = 0;
                                rtbChat.SelectedText = textHeader;
                                
                                using (var ms = new MemoryStream(fileBytes))
                                {
                                    Image img = Image.FromStream(ms);
                                    IDataObject oldData = Clipboard.GetDataObject();
                                    Clipboard.SetImage(img);
                                    
                                    insertPos = insertAtTop ? textHeader.Length : rtbChat.TextLength;
                                    rtbChat.SelectionStart = insertPos;
                                    
                                    bool wasReadOnly = rtbChat.ReadOnly;
                                    rtbChat.ReadOnly = false;
                                    rtbChat.Paste();
                                    rtbChat.ReadOnly = wasReadOnly;
                                    
                                    insertPos = insertAtTop ? textHeader.Length + 1 : rtbChat.TextLength;
                                    rtbChat.SelectionStart = insertPos;
                                    rtbChat.SelectedText = "\n";
                                    
                                    try { if (oldData != null) Clipboard.SetDataObject(oldData); } catch { }
                                }
                                
                                int totalLen = rtbChat.SelectionStart - insertPos;
                                rtbChat.SelectionStart = insertPos;
                                rtbChat.SelectionLength = totalLen;
                                rtbChat.SelectionAlignment = align;
                                rtbChat.SelectionLength = 0;
                                
                                if (!insertAtTop) rtbChat.ScrollToCaret();
                                return;
                            }
                            else
                            {
                                string tempPath = Path.Combine(Environment.CurrentDirectory, "TempFiles");
                                Directory.CreateDirectory(tempPath);
                                
                                string uniqueId = Guid.NewGuid().ToString("N");
                                string safeFilename = filename.Replace(" ", "_").Replace("/", "").Replace("\\", "");
                                string tempFilePath = Path.Combine(tempPath, $"{uniqueId}_{safeFilename}");
                                
                                File.WriteAllBytes(tempFilePath, fileBytes);
                                
                                string fakeUrl = $"http://lanchat.file/{uniqueId}/{safeFilename}";
                                
                                HorizontalAlignment align = HorizontalAlignment.Left;
                                if (sender == _client.Username) align = HorizontalAlignment.Right;
                                else if (sender == "System") align = HorizontalAlignment.Center;

                                int insertPos = insertAtTop ? 0 : rtbChat.TextLength;
                                rtbChat.SelectionStart = insertPos;
                                rtbChat.SelectionLength = 0;
                                
                                string textHeader = $"[{sender} sent a file: {filename}]\n   >> Click here to ";
                                rtbChat.SelectedText = textHeader;
                                
                                string rtfLink = @"{\rtf1\ansi{\field{\*\fldinst HYPERLINK """ + fakeUrl + @"""}{\fldrslt [SAVE]}}}";
                                rtbChat.SelectedRtf = rtfLink;
                                
                                rtbChat.SelectedText = "\n";
                                
                                int totalLen = rtbChat.SelectionStart - insertPos;
                                rtbChat.SelectionStart = insertPos;
                                rtbChat.SelectionLength = totalLen;
                                rtbChat.SelectionAlignment = align;
                                rtbChat.SelectionLength = 0;
                                
                                if (!insertAtTop) rtbChat.ScrollToCaret();
                                return;
                            }
                        }
                        catch { /* Fallback to normal text */ }
                    }
                }

                // Normal text message
                HorizontalAlignment textAlign = HorizontalAlignment.Left;
                if (sender == _client.Username) textAlign = HorizontalAlignment.Right;
                else if (sender == "System") textAlign = HorizontalAlignment.Center;

                string normalText = $"[{sender}]: {message}\n";
                int pos = insertAtTop ? 0 : rtbChat.TextLength;
                rtbChat.SelectionStart = pos;
                rtbChat.SelectionLength = 0;
                rtbChat.SelectedText = normalText;
                
                rtbChat.SelectionStart = pos;
                rtbChat.SelectionLength = normalText.Length;
                rtbChat.SelectionAlignment = textAlign;
                rtbChat.SelectionLength = 0;
                if (!insertAtTop) rtbChat.ScrollToCaret();
            }));
        }

        private void AppendChat(string sender, string message)
        {
            InsertMessageOrImage(sender, message, false);
        }

        private void Client_OnHistoryResponse(Packet packet)
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;
            this.Invoke(new Action(() =>
            {
                if (packet.MessageId < _oldestMessageId)
                {
                    _oldestMessageId = packet.MessageId;
                }
                // Call helper with insertAtTop = true
                InsertMessageOrImage(packet.Sender, packet.Content, true);
            }));
        }

        private void rtbChat_VScroll(object sender, EventArgs e)
        {
            if (_isFetchingHistory || rtbChat.TextLength == 0 || !_client.IsConnected) return;

            var pos = rtbChat.GetPositionFromCharIndex(0);
            // Y >= 0 means the top of the chat text is fully visible on the screen
            if (pos.Y >= 0)
            {
                _isFetchingHistory = true;
                _client.Send(new Packet { Type = PacketType.HistoryRequest, MessageId = _oldestMessageId });

                // Reset flag after 1 second to debounce multiple scroll events
                var timer = new System.Windows.Forms.Timer { Interval = 1000 };
                timer.Tick += (s, ev) => 
                { 
                    _isFetchingHistory = false; 
                    timer.Stop(); 
                    timer.Dispose(); 
                };
                timer.Start();
            }
        }

        private void rtbChat_LinkClicked(object sender, LinkClickedEventArgs e)
        {
            if (e.LinkText.StartsWith("http://lanchat.file/"))
            {
                try
                {
                    string[] parts = e.LinkText.Split('/');
                    if (parts.Length >= 5)
                    {
                        string uniqueId = parts[3];
                        string filename = parts[4];
                        
                        string tempPath = Path.Combine(Environment.CurrentDirectory, "TempFiles");
                        string tempFilePath = Path.Combine(tempPath, $"{uniqueId}_{filename}");
                        
                        if (File.Exists(tempFilePath))
                        {
                            using (SaveFileDialog sfd = new SaveFileDialog())
                            {
                                sfd.FileName = filename;
                                sfd.Title = "Save received file";
                                sfd.Filter = "All Files|*.*";
                                if (sfd.ShowDialog() == DialogResult.OK)
                                {
                                    File.Copy(tempFilePath, sfd.FileName, true);
                                    MessageBox.Show("File saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Temporary file not found. It may have been deleted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving file: " + ex.Message, "Error");
                }
            }
            else
            {
                try { System.Diagnostics.Process.Start(e.LinkText); } catch { }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _client.Disconnect();
        }
    }
}
