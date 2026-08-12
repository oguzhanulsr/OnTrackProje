namespace OnTrack.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.btnLogOut = new Guna.UI2.WinForms.Guna2Button();
            this.btnChangePassword = new Guna.UI2.WinForms.Guna2Button();
            this.btnLogs = new Guna.UI2.WinForms.Guna2Button();
            this.btnPermissions = new Guna.UI2.WinForms.Guna2Button();
            this.btnUsers = new Guna.UI2.WinForms.Guna2Button();
            this.btnReminders = new Guna.UI2.WinForms.Guna2Button();
            this.btnNotes = new Guna.UI2.WinForms.Guna2Button();
            this.btnFeedbacks = new Guna.UI2.WinForms.Guna2Button();
            this.btnDashboard = new Guna.UI2.WinForms.Guna2Button();
            this.label1 = new System.Windows.Forms.Label();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(25)))), ((int)(((byte)(39)))));
            this.guna2Panel1.Controls.Add(this.btnLogOut);
            this.guna2Panel1.Controls.Add(this.btnChangePassword);
            this.guna2Panel1.Controls.Add(this.btnLogs);
            this.guna2Panel1.Controls.Add(this.btnPermissions);
            this.guna2Panel1.Controls.Add(this.btnUsers);
            this.guna2Panel1.Controls.Add(this.btnReminders);
            this.guna2Panel1.Controls.Add(this.btnNotes);
            this.guna2Panel1.Controls.Add(this.btnFeedbacks);
            this.guna2Panel1.Controls.Add(this.btnDashboard);
            this.guna2Panel1.Controls.Add(this.label1);
            this.guna2Panel1.Controls.Add(this.guna2PictureBox1);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(240, 1000);
            this.guna2Panel1.TabIndex = 0;
            // 
            // btnLogOut
            // 
            this.btnLogOut.BorderRadius = 8;
            this.btnLogOut.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(76)))), ((int)(((byte)(92)))));
            this.btnLogOut.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogOut.ForeColor = System.Drawing.Color.White;
            this.btnLogOut.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(50)))), ((int)(((byte)(65)))));
            this.btnLogOut.Image = ((System.Drawing.Image)(resources.GetObject("btnLogOut.Image")));
            this.btnLogOut.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnLogOut.ImageOffset = new System.Drawing.Point(5, 0);
            this.btnLogOut.Location = new System.Drawing.Point(15, 930);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Size = new System.Drawing.Size(210, 45);
            this.btnLogOut.TabIndex = 6;
            this.btnLogOut.Text = "Çıkış Yap";
            this.btnLogOut.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnLogOut.TextOffset = new System.Drawing.Point(10, 0);
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click);
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.BorderRadius = 8;
            this.btnChangePassword.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnChangePassword.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(114)))), ((int)(((byte)(228)))));
            this.btnChangePassword.CheckedState.ForeColor = System.Drawing.Color.White;
            this.btnChangePassword.FillColor = System.Drawing.Color.Transparent;
            this.btnChangePassword.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnChangePassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(186)))));
            this.btnChangePassword.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(56)))));
            this.btnChangePassword.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnChangePassword.Image = ((System.Drawing.Image)(resources.GetObject("btnChangePassword.Image")));
            this.btnChangePassword.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnChangePassword.ImageOffset = new System.Drawing.Point(5, 0);
            this.btnChangePassword.Location = new System.Drawing.Point(15, 495);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(210, 45);
            this.btnChangePassword.TabIndex = 5;
            this.btnChangePassword.Text = "Şifre Değiştir";
            this.btnChangePassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnChangePassword.TextOffset = new System.Drawing.Point(10, 0);
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // btnLogs
            // 
            this.btnLogs.BorderRadius = 8;
            this.btnLogs.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnLogs.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(114)))), ((int)(((byte)(228)))));
            this.btnLogs.CheckedState.ForeColor = System.Drawing.Color.White;
            this.btnLogs.FillColor = System.Drawing.Color.Transparent;
            this.btnLogs.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(186)))));
            this.btnLogs.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(56)))));
            this.btnLogs.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnLogs.Image = ((System.Drawing.Image)(resources.GetObject("btnLogs.Image")));
            this.btnLogs.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnLogs.ImageOffset = new System.Drawing.Point(5, 0);
            this.btnLogs.Location = new System.Drawing.Point(15, 440);
            this.btnLogs.Name = "btnLogs";
            this.btnLogs.Size = new System.Drawing.Size(210, 45);
            this.btnLogs.TabIndex = 9;
            this.btnLogs.Text = "Sistem Kayıtları";
            this.btnLogs.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnLogs.TextOffset = new System.Drawing.Point(10, 0);
            this.btnLogs.Click += new System.EventHandler(this.btnLogs_Click);
            // 
            // btnPermissions
            // 
            this.btnPermissions.BorderRadius = 8;
            this.btnPermissions.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnPermissions.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(114)))), ((int)(((byte)(228)))));
            this.btnPermissions.CheckedState.ForeColor = System.Drawing.Color.White;
            this.btnPermissions.FillColor = System.Drawing.Color.Transparent;
            this.btnPermissions.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnPermissions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(186)))));
            this.btnPermissions.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(56)))));
            this.btnPermissions.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnPermissions.Image = ((System.Drawing.Image)(resources.GetObject("btnPermissions.Image")));
            this.btnPermissions.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnPermissions.ImageOffset = new System.Drawing.Point(5, 0);
            this.btnPermissions.Location = new System.Drawing.Point(15, 385);
            this.btnPermissions.Name = "btnPermissions";
            this.btnPermissions.Size = new System.Drawing.Size(210, 45);
            this.btnPermissions.TabIndex = 10;
            this.btnPermissions.Text = "Rol ve Yetkiler";
            this.btnPermissions.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnPermissions.TextOffset = new System.Drawing.Point(10, 0);
            this.btnPermissions.Click += new System.EventHandler(this.btnPermissions_Click);
            // 
            // btnUsers
            // 
            this.btnUsers.BorderRadius = 8;
            this.btnUsers.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnUsers.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(114)))), ((int)(((byte)(228)))));
            this.btnUsers.CheckedState.ForeColor = System.Drawing.Color.White;
            this.btnUsers.FillColor = System.Drawing.Color.Transparent;
            this.btnUsers.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnUsers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(186)))));
            this.btnUsers.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(56)))));
            this.btnUsers.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnUsers.Image = ((System.Drawing.Image)(resources.GetObject("btnUsers.Image")));
            this.btnUsers.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnUsers.ImageOffset = new System.Drawing.Point(5, 0);
            this.btnUsers.Location = new System.Drawing.Point(15, 330);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(210, 45);
            this.btnUsers.TabIndex = 4;
            this.btnUsers.Text = "Kullanıcılar";
            this.btnUsers.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnUsers.TextOffset = new System.Drawing.Point(10, 0);
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // btnReminders
            // 
            this.btnReminders.BorderRadius = 8;
            this.btnReminders.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnReminders.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(114)))), ((int)(((byte)(228)))));
            this.btnReminders.CheckedState.ForeColor = System.Drawing.Color.White;
            this.btnReminders.FillColor = System.Drawing.Color.Transparent;
            this.btnReminders.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnReminders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(186)))));
            this.btnReminders.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(56)))));
            this.btnReminders.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnReminders.Image = ((System.Drawing.Image)(resources.GetObject("btnReminders.Image")));
            this.btnReminders.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnReminders.ImageOffset = new System.Drawing.Point(5, 0);
            this.btnReminders.Location = new System.Drawing.Point(15, 275);
            this.btnReminders.Name = "btnReminders";
            this.btnReminders.Size = new System.Drawing.Size(210, 45);
            this.btnReminders.TabIndex = 8;
            this.btnReminders.Text = "Hatırlatmalar";
            this.btnReminders.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnReminders.TextOffset = new System.Drawing.Point(10, 0);
            this.btnReminders.Click += new System.EventHandler(this.btnReminders_Click);
            // 
            // btnNotes
            // 
            this.btnNotes.BorderRadius = 8;
            this.btnNotes.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnNotes.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(114)))), ((int)(((byte)(228)))));
            this.btnNotes.CheckedState.ForeColor = System.Drawing.Color.White;
            this.btnNotes.FillColor = System.Drawing.Color.Transparent;
            this.btnNotes.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(186)))));
            this.btnNotes.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(56)))));
            this.btnNotes.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnNotes.Image = ((System.Drawing.Image)(resources.GetObject("btnNotes.Image")));
            this.btnNotes.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNotes.ImageOffset = new System.Drawing.Point(5, 0);
            this.btnNotes.Location = new System.Drawing.Point(15, 220);
            this.btnNotes.Name = "btnNotes";
            this.btnNotes.Size = new System.Drawing.Size(210, 45);
            this.btnNotes.TabIndex = 3;
            this.btnNotes.Text = "Notlar";
            this.btnNotes.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNotes.TextOffset = new System.Drawing.Point(10, 0);
            this.btnNotes.Click += new System.EventHandler(this.btnNotes_Click);
            // 
            // btnFeedbacks
            // 
            this.btnFeedbacks.BorderRadius = 8;
            this.btnFeedbacks.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnFeedbacks.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(114)))), ((int)(((byte)(228)))));
            this.btnFeedbacks.CheckedState.ForeColor = System.Drawing.Color.White;
            this.btnFeedbacks.FillColor = System.Drawing.Color.Transparent;
            this.btnFeedbacks.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnFeedbacks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(186)))));
            this.btnFeedbacks.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(56)))));
            this.btnFeedbacks.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnFeedbacks.Image = ((System.Drawing.Image)(resources.GetObject("btnFeedbacks.Image")));
            this.btnFeedbacks.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnFeedbacks.ImageOffset = new System.Drawing.Point(5, 0);
            this.btnFeedbacks.Location = new System.Drawing.Point(15, 165);
            this.btnFeedbacks.Name = "btnFeedbacks";
            this.btnFeedbacks.Size = new System.Drawing.Size(210, 45);
            this.btnFeedbacks.TabIndex = 7;
            this.btnFeedbacks.Text = "Geri Bildirimler";
            this.btnFeedbacks.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnFeedbacks.TextOffset = new System.Drawing.Point(10, 0);
            this.btnFeedbacks.Click += new System.EventHandler(this.btnFeedbacks_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.BorderRadius = 8;
            this.btnDashboard.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnDashboard.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(114)))), ((int)(((byte)(228)))));
            this.btnDashboard.CheckedState.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.FillColor = System.Drawing.Color.Transparent;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(186)))));
            this.btnDashboard.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(56)))));
            this.btnDashboard.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Image = ((System.Drawing.Image)(resources.GetObject("btnDashboard.Image")));
            this.btnDashboard.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnDashboard.ImageOffset = new System.Drawing.Point(5, 0);
            this.btnDashboard.Location = new System.Drawing.Point(15, 110);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(210, 45);
            this.btnDashboard.TabIndex = 2;
            this.btnDashboard.Text = "Ana Sayfa";
            this.btnDashboard.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnDashboard.TextOffset = new System.Drawing.Point(10, 0);
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(85, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 32);
            this.label1.TabIndex = 1;
            this.label1.Text = "OnTrack";
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox1.Image")));
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(25, 28);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(48, 48);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox1.TabIndex = 0;
            this.guna2PictureBox1.TabStop = false;
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.BackColor = System.Drawing.Color.White;
            this.guna2Panel2.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.guna2Panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel2.Location = new System.Drawing.Point(240, 0);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(1680, 40);
            this.guna2Panel2.TabIndex = 1;
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(254)))));
            this.guna2Panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel3.Location = new System.Drawing.Point(240, 40);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(1680, 960);
            this.guna2Panel3.TabIndex = 2;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1920, 1000);
            this.Controls.Add(this.guna2Panel3);
            this.Controls.Add(this.guna2Panel2);
            this.Controls.Add(this.guna2Panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private Guna.UI2.WinForms.Guna2Button btnDashboard;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2Button btnNotes;
        private Guna.UI2.WinForms.Guna2Button btnChangePassword;
        private Guna.UI2.WinForms.Guna2Button btnUsers;
        private Guna.UI2.WinForms.Guna2Button btnLogOut;
        private Guna.UI2.WinForms.Guna2Button btnFeedbacks;
        private Guna.UI2.WinForms.Guna2Button btnReminders;
        private Guna.UI2.WinForms.Guna2Button btnPermissions;
        private Guna.UI2.WinForms.Guna2Button btnLogs;
    }
}