namespace OnTrack.Forms
{
    partial class ForgotPasswordForm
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
            this.components = new System.ComponentModel.Container();
            this.txtUsername = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnFindUser = new Guna.UI2.WinForms.Guna2Button();
            this.pnlResetArea = new Guna.UI2.WinForms.Guna2Panel();
            this.lblQuestion = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.txtAnswer = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtNewPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtConfirmPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnResetPassword = new Guna.UI2.WinForms.Guna2Button();
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.btnClose = new Guna.UI2.WinForms.Guna2Button();
            this.pnlResetArea.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtUsername
            // 
            this.txtUsername.BorderRadius = 8;
            this.txtUsername.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUsername.DefaultText = "";
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtUsername.Location = new System.Drawing.Point(30, 30);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PasswordChar = '\0';
            this.txtUsername.PlaceholderText = "Kullanıcı Adınız...";
            this.txtUsername.Size = new System.Drawing.Size(280, 42);
            this.txtUsername.TabIndex = 0;
            // 
            // btnFindUser
            // 
            this.btnFindUser.BorderRadius = 8;
            this.btnFindUser.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.btnFindUser.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnFindUser.ForeColor = System.Drawing.Color.White;
            this.btnFindUser.Location = new System.Drawing.Point(320, 30);
            this.btnFindUser.Name = "btnFindUser";
            this.btnFindUser.Size = new System.Drawing.Size(130, 42);
            this.btnFindUser.TabIndex = 1;
            this.btnFindUser.Text = "Soru Getir";
            this.btnFindUser.Click += new System.EventHandler(this.btnFindUser_Click);
            // 
            // pnlResetArea
            // 
            this.pnlResetArea.Controls.Add(this.lblQuestion);
            this.pnlResetArea.Controls.Add(this.txtAnswer);
            this.pnlResetArea.Controls.Add(this.txtNewPassword);
            this.pnlResetArea.Controls.Add(this.txtConfirmPassword);
            this.pnlResetArea.Controls.Add(this.btnResetPassword);
            this.pnlResetArea.Enabled = false;
            this.pnlResetArea.Location = new System.Drawing.Point(20, 85);
            this.pnlResetArea.Name = "pnlResetArea";
            this.pnlResetArea.Size = new System.Drawing.Size(440, 290);
            this.pnlResetArea.TabIndex = 2;
            // 
            // lblQuestion
            // 
            this.lblQuestion.AutoSize = false;
            this.lblQuestion.BackColor = System.Drawing.Color.Transparent;
            this.lblQuestion.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblQuestion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblQuestion.Location = new System.Drawing.Point(10, 10);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Size = new System.Drawing.Size(420, 40);
            this.lblQuestion.TabIndex = 0;
            this.lblQuestion.Text = "Soru: (Kullanıcı adınızı girip buton basınız)";
            // 
            // txtAnswer
            // 
            this.txtAnswer.BorderRadius = 8;
            this.txtAnswer.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtAnswer.Location = new System.Drawing.Point(10, 60);
            this.txtAnswer.Name = "txtAnswer";
            this.txtAnswer.PasswordChar = '\0';
            this.txtAnswer.PlaceholderText = "Güvenlik Soru Cevabınız...";
            this.txtAnswer.Size = new System.Drawing.Size(420, 42);
            this.txtAnswer.TabIndex = 1;
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.BorderRadius = 8;
            this.txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtNewPassword.Location = new System.Drawing.Point(10, 115);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.PasswordChar = '●';
            this.txtNewPassword.PlaceholderText = "Yeni Şifre...";
            this.txtNewPassword.Size = new System.Drawing.Size(420, 42);
            this.txtNewPassword.TabIndex = 2;
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.BorderRadius = 8;
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtConfirmPassword.Location = new System.Drawing.Point(10, 170);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.PasswordChar = '●';
            this.txtConfirmPassword.PlaceholderText = "Yeni Şifre Tekrar...";
            this.txtConfirmPassword.Size = new System.Drawing.Size(420, 42);
            this.txtConfirmPassword.TabIndex = 3;
            // 
            // btnResetPassword
            // 
            this.btnResetPassword.BorderRadius = 8;
            this.btnResetPassword.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnResetPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnResetPassword.ForeColor = System.Drawing.Color.White;
            this.btnResetPassword.Location = new System.Drawing.Point(10, 230);
            this.btnResetPassword.Name = "btnResetPassword";
            this.btnResetPassword.Size = new System.Drawing.Size(420, 45);
            this.btnResetPassword.TabIndex = 4;
            this.btnResetPassword.Text = "ŞİFREYİ GÜNCELLE";
            this.btnResetPassword.Click += new System.EventHandler(this.btnResetPassword_Click);
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.BorderRadius = 12;
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            // 
            // btnClose
            // 
            this.btnClose.BorderRadius = 8;
            this.btnClose.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnClose.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(360, 385);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 35);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "İptal / Kapat";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ForgotPasswordForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(480, 435);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.pnlResetArea);
            this.Controls.Add(this.btnFindUser);
            this.Controls.Add(this.txtUsername);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ForgotPasswordForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Şifremi Unuttum";
            this.pnlResetArea.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2TextBox txtUsername;
        private Guna.UI2.WinForms.Guna2Button btnFindUser;
        private Guna.UI2.WinForms.Guna2Panel pnlResetArea;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblQuestion;
        private Guna.UI2.WinForms.Guna2TextBox txtAnswer;
        private Guna.UI2.WinForms.Guna2TextBox txtNewPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtConfirmPassword;
        private Guna.UI2.WinForms.Guna2Button btnResetPassword;
        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2Button btnClose;
    }
}