namespace OnTrackDB
{
    partial class PermissionsForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSelectedUser = new System.Windows.Forms.Label();
            this.cmbUsers = new System.Windows.Forms.ComboBox();
            this.lblPermissionsHeader = new System.Windows.Forms.Label();
            this.pnlPermissionsBox = new System.Windows.Forms.Panel();
            this.chkUserManagement = new System.Windows.Forms.CheckBox();
            this.lblUserMgmtDesc = new System.Windows.Forms.Label();
            this.chkRoleManagement = new System.Windows.Forms.CheckBox();
            this.lblRoleMgmtDesc = new System.Windows.Forms.Label();
            this.chkFeedbackManagement = new System.Windows.Forms.CheckBox();
            this.lblFeedbackMgmtDesc = new System.Windows.Forms.Label();
            this.chkNotes = new System.Windows.Forms.CheckBox();
            this.lblNotesDesc = new System.Windows.Forms.Label();
            this.chkReminders = new System.Windows.Forms.CheckBox();
            this.lblRemindersDesc = new System.Windows.Forms.Label();
            this.btnSavePermissions = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.pnlMain.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlPermissionsBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.AutoScroll = true;
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlMain.Controls.Add(this.pnlContent);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1690, 960);
            this.pnlMain.TabIndex = 0;
            this.pnlMain.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMain_Paint);
            // 
            // pnlContent
            // 
            this.pnlContent.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlContent.BackColor = System.Drawing.Color.White;
            this.pnlContent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlContent.Controls.Add(this.lblTitle);
            this.pnlContent.Controls.Add(this.lblSelectedUser);
            this.pnlContent.Controls.Add(this.cmbUsers);
            this.pnlContent.Controls.Add(this.lblPermissionsHeader);
            this.pnlContent.Controls.Add(this.pnlPermissionsBox);
            this.pnlContent.Controls.Add(this.btnSavePermissions);
            this.pnlContent.Controls.Add(this.btnClear);
            this.pnlContent.Location = new System.Drawing.Point(30, 30);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1630, 900);
            this.pnlContent.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblTitle.Location = new System.Drawing.Point(21, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(554, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "⚙ SAYFA YETKİLENDİRME PANELİ";
            this.lblTitle.UseCompatibleTextRendering = true;
            // 
            // lblSelectedUser
            // 
            this.lblSelectedUser.AutoSize = true;
            this.lblSelectedUser.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSelectedUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblSelectedUser.Location = new System.Drawing.Point(33, 95);
            this.lblSelectedUser.Name = "lblSelectedUser";
            this.lblSelectedUser.Size = new System.Drawing.Size(205, 28);
            this.lblSelectedUser.TabIndex = 0;
            this.lblSelectedUser.Text = "👥 Kullanıcı Seçiniz:";
            // 
            // cmbUsers
            // 
            this.cmbUsers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUsers.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbUsers.FormattingEnabled = true;
            this.cmbUsers.Location = new System.Drawing.Point(38, 135);
            this.cmbUsers.Name = "cmbUsers";
            this.cmbUsers.Size = new System.Drawing.Size(342, 36);
            this.cmbUsers.TabIndex = 1;
            this.cmbUsers.SelectedIndexChanged += new System.EventHandler(this.cmbUsers_SelectedIndexChanged);
            // 
            // lblPermissionsHeader
            // 
            this.lblPermissionsHeader.AutoSize = true;
            this.lblPermissionsHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPermissionsHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblPermissionsHeader.Location = new System.Drawing.Point(26, 200);
            this.lblPermissionsHeader.Name = "lblPermissionsHeader";
            this.lblPermissionsHeader.Size = new System.Drawing.Size(305, 33);
            this.lblPermissionsHeader.TabIndex = 2;
            this.lblPermissionsHeader.Text = "Modül / Sayfa Erişimi Yetkileri:";
            this.lblPermissionsHeader.UseCompatibleTextRendering = true;
            // 
            // pnlPermissionsBox
            // 
            this.pnlPermissionsBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPermissionsBox.AutoScroll = true;
            this.pnlPermissionsBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlPermissionsBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPermissionsBox.Controls.Add(this.chkUserManagement);
            this.pnlPermissionsBox.Controls.Add(this.lblUserMgmtDesc);
            this.pnlPermissionsBox.Controls.Add(this.chkRoleManagement);
            this.pnlPermissionsBox.Controls.Add(this.lblRoleMgmtDesc);
            this.pnlPermissionsBox.Controls.Add(this.chkFeedbackManagement);
            this.pnlPermissionsBox.Controls.Add(this.lblFeedbackMgmtDesc);
            this.pnlPermissionsBox.Controls.Add(this.chkNotes);
            this.pnlPermissionsBox.Controls.Add(this.lblNotesDesc);
            this.pnlPermissionsBox.Controls.Add(this.chkReminders);
            this.pnlPermissionsBox.Controls.Add(this.lblRemindersDesc);
            this.pnlPermissionsBox.Location = new System.Drawing.Point(29, 235);
            this.pnlPermissionsBox.Name = "pnlPermissionsBox";
            this.pnlPermissionsBox.Size = new System.Drawing.Size(1568, 575);
            this.pnlPermissionsBox.TabIndex = 3;
            // 
            // chkUserManagement
            // 
            this.chkUserManagement.AutoSize = true;
            this.chkUserManagement.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.chkUserManagement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkUserManagement.Location = new System.Drawing.Point(30, 25);
            this.chkUserManagement.Name = "chkUserManagement";
            this.chkUserManagement.Size = new System.Drawing.Size(239, 32);
            this.chkUserManagement.TabIndex = 0;
            this.chkUserManagement.Text = "👥 Kullanıcı Yönetimi";
            this.chkUserManagement.UseVisualStyleBackColor = true;
            // 
            // lblUserMgmtDesc
            // 
            this.lblUserMgmtDesc.AutoSize = true;
            this.lblUserMgmtDesc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblUserMgmtDesc.ForeColor = System.Drawing.Color.Gray;
            this.lblUserMgmtDesc.Location = new System.Drawing.Point(60, 58);
            this.lblUserMgmtDesc.Name = "lblUserMgmtDesc";
            this.lblUserMgmtDesc.Size = new System.Drawing.Size(470, 23);
            this.lblUserMgmtDesc.TabIndex = 1;
            this.lblUserMgmtDesc.Text = "(Sistemdeki kullanıcıları görme, ekleme ve düzenleme yetkisi)";
            // 
            // chkRoleManagement
            // 
            this.chkRoleManagement.AutoSize = true;
            this.chkRoleManagement.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.chkRoleManagement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkRoleManagement.Location = new System.Drawing.Point(30, 120);
            this.chkRoleManagement.Name = "chkRoleManagement";
            this.chkRoleManagement.Size = new System.Drawing.Size(397, 32);
            this.chkRoleManagement.TabIndex = 2;
            this.chkRoleManagement.Text = "🔑 Rol Yönetimi / Sayfa Yetkilendirme";
            this.chkRoleManagement.UseVisualStyleBackColor = true;
            // 
            // lblRoleMgmtDesc
            // 
            this.lblRoleMgmtDesc.AutoSize = true;
            this.lblRoleMgmtDesc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRoleMgmtDesc.ForeColor = System.Drawing.Color.Gray;
            this.lblRoleMgmtDesc.Location = new System.Drawing.Point(60, 153);
            this.lblRoleMgmtDesc.Name = "lblRoleMgmtDesc";
            this.lblRoleMgmtDesc.Size = new System.Drawing.Size(314, 23);
            this.lblRoleMgmtDesc.TabIndex = 3;
            this.lblRoleMgmtDesc.Text = "(Sayfa erişim izinlerini değiştirme yetkisi)";
            // 
            // chkFeedbackManagement
            // 
            this.chkFeedbackManagement.AutoSize = true;
            this.chkFeedbackManagement.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.chkFeedbackManagement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkFeedbackManagement.Location = new System.Drawing.Point(30, 215);
            this.chkFeedbackManagement.Name = "chkFeedbackManagement";
            this.chkFeedbackManagement.Size = new System.Drawing.Size(277, 32);
            this.chkFeedbackManagement.TabIndex = 4;
            this.chkFeedbackManagement.Text = "💭 Geri Bildirim Yönetimi";
            this.chkFeedbackManagement.UseVisualStyleBackColor = true;
            // 
            // lblFeedbackMgmtDesc
            // 
            this.lblFeedbackMgmtDesc.AutoSize = true;
            this.lblFeedbackMgmtDesc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFeedbackMgmtDesc.ForeColor = System.Drawing.Color.Gray;
            this.lblFeedbackMgmtDesc.Location = new System.Drawing.Point(60, 248);
            this.lblFeedbackMgmtDesc.Name = "lblFeedbackMgmtDesc";
            this.lblFeedbackMgmtDesc.Size = new System.Drawing.Size(400, 23);
            this.lblFeedbackMgmtDesc.TabIndex = 5;
            this.lblFeedbackMgmtDesc.Text = "(Geri bildirimleri görme, ekleme ve inceleme yetkisi)";
            // 
            // chkNotes
            // 
            this.chkNotes.AutoSize = true;
            this.chkNotes.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.chkNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkNotes.Location = new System.Drawing.Point(30, 310);
            this.chkNotes.Name = "chkNotes";
            this.chkNotes.Size = new System.Drawing.Size(129, 32);
            this.chkNotes.TabIndex = 6;
            this.chkNotes.Text = "✏ Notlar";
            this.chkNotes.UseVisualStyleBackColor = true;
            // 
            // lblNotesDesc
            // 
            this.lblNotesDesc.AutoSize = true;
            this.lblNotesDesc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNotesDesc.ForeColor = System.Drawing.Color.Gray;
            this.lblNotesDesc.Location = new System.Drawing.Point(60, 343);
            this.lblNotesDesc.Name = "lblNotesDesc";
            this.lblNotesDesc.Size = new System.Drawing.Size(331, 23);
            this.lblNotesDesc.TabIndex = 7;
            this.lblNotesDesc.Text = "(Kişisel veya ortak notlar modülüne erişim)";
            // 
            // chkReminders
            // 
            this.chkReminders.AutoSize = true;
            this.chkReminders.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.chkReminders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkReminders.Location = new System.Drawing.Point(30, 405);
            this.chkReminders.Name = "chkReminders";
            this.chkReminders.Size = new System.Drawing.Size(195, 32);
            this.chkReminders.TabIndex = 8;
            this.chkReminders.Text = "⏰ Hatırlatmalar";
            this.chkReminders.UseVisualStyleBackColor = true;
            // 
            // lblRemindersDesc
            // 
            this.lblRemindersDesc.AutoSize = true;
            this.lblRemindersDesc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRemindersDesc.ForeColor = System.Drawing.Color.Gray;
            this.lblRemindersDesc.Location = new System.Drawing.Point(60, 438);
            this.lblRemindersDesc.Name = "lblRemindersDesc";
            this.lblRemindersDesc.Size = new System.Drawing.Size(310, 23);
            this.lblRemindersDesc.TabIndex = 9;
            this.lblRemindersDesc.Text = "(Hatırlatma ve takvim modülüne erişim)";
            // 
            // btnSavePermissions
            // 
            this.btnSavePermissions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSavePermissions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(28)))), ((int)(((byte)(46)))));
            this.btnSavePermissions.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSavePermissions.FlatAppearance.BorderSize = 0;
            this.btnSavePermissions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSavePermissions.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSavePermissions.ForeColor = System.Drawing.Color.White;
            this.btnSavePermissions.Location = new System.Drawing.Point(1347, 825);
            this.btnSavePermissions.Name = "btnSavePermissions";
            this.btnSavePermissions.Size = new System.Drawing.Size(250, 55);
            this.btnSavePermissions.TabIndex = 4;
            this.btnSavePermissions.Text = "💾 Yetkileri Kaydet";
            this.btnSavePermissions.UseVisualStyleBackColor = false;
            this.btnSavePermissions.Click += new System.EventHandler(this.btnSavePermissions_Click);
            // 
            // btnClear
            // 
            this.btnClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnClear.Location = new System.Drawing.Point(1177, 825);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(150, 55);
            this.btnClear.TabIndex = 5;
            this.btnClear.Text = "🔄 Temizle";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // PermissionsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1690, 960);
            this.Controls.Add(this.pnlMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PermissionsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PermissionsForm";
            this.pnlMain.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.pnlPermissionsBox.ResumeLayout(false);
            this.pnlPermissionsBox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblSelectedUser;
        private System.Windows.Forms.ComboBox cmbUsers;
        private System.Windows.Forms.Label lblPermissionsHeader;
        private System.Windows.Forms.Panel pnlPermissionsBox;
        private System.Windows.Forms.CheckBox chkUserManagement;
        private System.Windows.Forms.Label lblUserMgmtDesc;
        private System.Windows.Forms.CheckBox chkRoleManagement;
        private System.Windows.Forms.Label lblRoleMgmtDesc;
        private System.Windows.Forms.CheckBox chkFeedbackManagement;
        private System.Windows.Forms.Label lblFeedbackMgmtDesc;
        private System.Windows.Forms.CheckBox chkNotes;
        private System.Windows.Forms.Label lblNotesDesc;
        private System.Windows.Forms.CheckBox chkReminders;
        private System.Windows.Forms.Label lblRemindersDesc;
        private System.Windows.Forms.Button btnSavePermissions;
        private System.Windows.Forms.Button btnClear;
    }
}