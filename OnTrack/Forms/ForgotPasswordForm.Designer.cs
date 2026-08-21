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
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.guna2DragControl1 = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.pnlTopBar = new Guna.UI2.WinForms.Guna2Panel();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.lblMainTitle = new System.Windows.Forms.Label();
            this.btnCloseControl = new Guna.UI2.WinForms.Guna2ControlBox();
            this.pnlContainer = new Guna.UI2.WinForms.Guna2Panel();
            this.txtUsername = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnFindUser = new Guna.UI2.WinForms.Guna2Button();
            this.pnlQuestionArea = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlQuestionCard = new Guna.UI2.WinForms.Guna2Panel();
            this.lblQuestionTitle = new System.Windows.Forms.Label();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.txtAnswer = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnVerifyAnswer = new Guna.UI2.WinForms.Guna2Button();
            this.pnlPasswordArea = new Guna.UI2.WinForms.Guna2Panel();
            this.txtNewPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtConfirmPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnResetPassword = new Guna.UI2.WinForms.Guna2Button();
            this.pnlTopBar.SuspendLayout();
            this.pnlContainer.SuspendLayout();
            this.pnlQuestionArea.SuspendLayout();
            this.pnlQuestionCard.SuspendLayout();
            this.pnlPasswordArea.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.BorderRadius = 16;
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.ResizeForm = false;
            this.guna2BorderlessForm1.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            // 
            // guna2DragControl1
            // 
            this.guna2DragControl1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2DragControl1.TargetControl = this.pnlTopBar;
            this.guna2DragControl1.UseTransparentDrag = true;
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlTopBar.Controls.Add(this.lblSubTitle);
            this.pnlTopBar.Controls.Add(this.lblMainTitle);
            this.pnlTopBar.Controls.Add(this.btnCloseControl);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(460, 80);
            this.pnlTopBar.TabIndex = 0;
            // 
            // lblSubTitle
            // 
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblSubTitle.Location = new System.Drawing.Point(24, 46);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(262, 15);
            this.lblSubTitle.TabIndex = 2;
            this.lblSubTitle.Text = "Hesap bilgilerinizi doğrulayarak şifrenizi sıfırlayın";
            // 
            // lblMainTitle
            // 
            this.lblMainTitle.AutoSize = true;
            this.lblMainTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblMainTitle.ForeColor = System.Drawing.Color.White;
            this.lblMainTitle.Location = new System.Drawing.Point(23, 18);
            this.lblMainTitle.Name = "lblMainTitle";
            this.lblMainTitle.Size = new System.Drawing.Size(149, 25);
            this.lblMainTitle.TabIndex = 1;
            this.lblMainTitle.Text = "Şifremi Unuttum";
            // 
            // btnCloseControl
            // 
            this.btnCloseControl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCloseControl.BorderRadius = 6;
            this.btnCloseControl.FillColor = System.Drawing.Color.Transparent;
            this.btnCloseControl.IconColor = System.Drawing.Color.White;
            this.btnCloseControl.Location = new System.Drawing.Point(415, 12);
            this.btnCloseControl.Name = "btnCloseControl";
            this.btnCloseControl.Size = new System.Drawing.Size(30, 30);
            this.btnCloseControl.TabIndex = 0;
            // 
            // pnlContainer
            // 
            this.pnlContainer.Controls.Add(this.pnlPasswordArea);
            this.pnlContainer.Controls.Add(this.pnlQuestionArea);
            this.pnlContainer.Controls.Add(this.txtUsername);
            this.pnlContainer.Controls.Add(this.btnFindUser);
            this.pnlContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContainer.Location = new System.Drawing.Point(0, 80);
            this.pnlContainer.Name = "pnlContainer";
            this.pnlContainer.Size = new System.Drawing.Size(460, 380);
            this.pnlContainer.TabIndex = 1;
            // 
            // txtUsername
            // 
            this.txtUsername.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.txtUsername.BorderRadius = 10;
            this.txtUsername.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUsername.DefaultText = "";
            this.txtUsername.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtUsername.Location = new System.Drawing.Point(25, 15);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PasswordChar = '\0';
            this.txtUsername.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtUsername.PlaceholderText = "Kullanıcı adınızı giriniz";
            this.txtUsername.Size = new System.Drawing.Size(265, 45);
            this.txtUsername.TabIndex = 0;
            // 
            // btnFindUser
            // 
            this.btnFindUser.Animated = true;
            this.btnFindUser.BorderRadius = 10;
            this.btnFindUser.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnFindUser.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnFindUser.ForeColor = System.Drawing.Color.White;
            this.btnFindUser.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(56)))), ((int)(((byte)(202)))));
            this.btnFindUser.Location = new System.Drawing.Point(300, 15);
            this.btnFindUser.Name = "btnFindUser";
            this.btnFindUser.Size = new System.Drawing.Size(135, 45);
            this.btnFindUser.TabIndex = 1;
            this.btnFindUser.Text = "Soru Getir";
            this.btnFindUser.Click += new System.EventHandler(this.btnFindUser_Click);
            // 
            // pnlQuestionArea
            // 
            this.pnlQuestionArea.Controls.Add(this.pnlQuestionCard);
            this.pnlQuestionArea.Controls.Add(this.txtAnswer);
            this.pnlQuestionArea.Controls.Add(this.btnVerifyAnswer);
            this.pnlQuestionArea.Location = new System.Drawing.Point(25, 72);
            this.pnlQuestionArea.Name = "pnlQuestionArea";
            this.pnlQuestionArea.Size = new System.Drawing.Size(410, 110);
            this.pnlQuestionArea.TabIndex = 2;
            // 
            // pnlQuestionCard
            // 
            this.pnlQuestionCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.pnlQuestionCard.BorderRadius = 10;
            this.pnlQuestionCard.BorderThickness = 1;
            this.pnlQuestionCard.Controls.Add(this.lblQuestionTitle);
            this.pnlQuestionCard.Controls.Add(this.lblQuestion);
            this.pnlQuestionCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlQuestionCard.Location = new System.Drawing.Point(0, 0);
            this.pnlQuestionCard.Name = "pnlQuestionCard";
            this.pnlQuestionCard.Size = new System.Drawing.Size(410, 52);
            this.pnlQuestionCard.TabIndex = 0;
            // 
            // lblQuestionTitle
            // 
            this.lblQuestionTitle.AutoSize = true;
            this.lblQuestionTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblQuestionTitle.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblQuestionTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.lblQuestionTitle.Location = new System.Drawing.Point(12, 6);
            this.lblQuestionTitle.Name = "lblQuestionTitle";
            this.lblQuestionTitle.Size = new System.Drawing.Size(95, 12);
            this.lblQuestionTitle.TabIndex = 0;
            this.lblQuestionTitle.Text = "GÜVENLİK SORUNUZ";
            // 
            // lblQuestion
            // 
            this.lblQuestion.BackColor = System.Drawing.Color.Transparent;
            this.lblQuestion.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.lblQuestion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblQuestion.Location = new System.Drawing.Point(12, 23);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Size = new System.Drawing.Size(386, 22);
            this.lblQuestion.TabIndex = 1;
            // 
            // txtAnswer
            // 
            this.txtAnswer.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.txtAnswer.BorderRadius = 10;
            this.txtAnswer.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAnswer.DefaultText = "";
            this.txtAnswer.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.txtAnswer.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtAnswer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtAnswer.Location = new System.Drawing.Point(0, 60);
            this.txtAnswer.Name = "txtAnswer";
            this.txtAnswer.PasswordChar = '\0';
            this.txtAnswer.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtAnswer.PlaceholderText = "Cevabınızı giriniz";
            this.txtAnswer.Size = new System.Drawing.Size(265, 45);
            this.txtAnswer.TabIndex = 1;
            // 
            // btnVerifyAnswer
            // 
            this.btnVerifyAnswer.Animated = true;
            this.btnVerifyAnswer.BorderRadius = 10;
            this.btnVerifyAnswer.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.btnVerifyAnswer.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnVerifyAnswer.ForeColor = System.Drawing.Color.White;
            this.btnVerifyAnswer.Location = new System.Drawing.Point(275, 60);
            this.btnVerifyAnswer.Name = "btnVerifyAnswer";
            this.btnVerifyAnswer.Size = new System.Drawing.Size(135, 45);
            this.btnVerifyAnswer.TabIndex = 2;
            this.btnVerifyAnswer.Text = "Cevabı Doğrula";
            this.btnVerifyAnswer.Click += new System.EventHandler(this.btnVerifyAnswer_Click);
            // 
            // pnlPasswordArea
            // 
            this.pnlPasswordArea.Controls.Add(this.txtNewPassword);
            this.pnlPasswordArea.Controls.Add(this.txtConfirmPassword);
            this.pnlPasswordArea.Controls.Add(this.btnResetPassword);
            this.pnlPasswordArea.Location = new System.Drawing.Point(25, 190);
            this.pnlPasswordArea.Name = "pnlPasswordArea";
            this.pnlPasswordArea.Size = new System.Drawing.Size(410, 160);
            this.pnlPasswordArea.TabIndex = 3;
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.txtNewPassword.BorderRadius = 10;
            this.txtNewPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNewPassword.DefaultText = "";
            this.txtNewPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtNewPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtNewPassword.Location = new System.Drawing.Point(0, 0);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.PasswordChar = '●';
            this.txtNewPassword.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtNewPassword.PlaceholderText = "Yeni Şifre";
            this.txtNewPassword.Size = new System.Drawing.Size(410, 42);
            this.txtNewPassword.TabIndex = 0;
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.txtConfirmPassword.BorderRadius = 10;
            this.txtConfirmPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtConfirmPassword.DefaultText = "";
            this.txtConfirmPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtConfirmPassword.Location = new System.Drawing.Point(0, 52);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.PasswordChar = '●';
            this.txtConfirmPassword.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtConfirmPassword.PlaceholderText = "Yeni Şifre (Tekrar)";
            this.txtConfirmPassword.Size = new System.Drawing.Size(410, 42);
            this.txtConfirmPassword.TabIndex = 1;
            // 
            // btnResetPassword
            // 
            this.btnResetPassword.Animated = true;
            this.btnResetPassword.BorderRadius = 10;
            this.btnResetPassword.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnResetPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnResetPassword.ForeColor = System.Drawing.Color.White;
            this.btnResetPassword.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnResetPassword.Location = new System.Drawing.Point(0, 105);
            this.btnResetPassword.Name = "btnResetPassword";
            this.btnResetPassword.Size = new System.Drawing.Size(410, 46);
            this.btnResetPassword.TabIndex = 2;
            this.btnResetPassword.Text = "Şifreyi Güncelle";
            this.btnResetPassword.Click += new System.EventHandler(this.btnResetPassword_Click);
            // 
            // ForgotPasswordForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(460, 460);
            this.Controls.Add(this.pnlContainer);
            this.Controls.Add(this.pnlTopBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ForgotPasswordForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Şifre Sıfırlama";
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlContainer.ResumeLayout(false);
            this.pnlQuestionArea.ResumeLayout(false);
            this.pnlQuestionCard.ResumeLayout(false);
            this.pnlQuestionCard.PerformLayout();
            this.pnlPasswordArea.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl1;
        private Guna.UI2.WinForms.Guna2Panel pnlTopBar;
        private Guna.UI2.WinForms.Guna2ControlBox btnCloseControl;
        private System.Windows.Forms.Label lblMainTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlContainer;
        private Guna.UI2.WinForms.Guna2TextBox txtUsername;
        private Guna.UI2.WinForms.Guna2Button btnFindUser;
        private Guna.UI2.WinForms.Guna2Panel pnlQuestionArea;
        private Guna.UI2.WinForms.Guna2Panel pnlQuestionCard;
        private System.Windows.Forms.Label lblQuestionTitle;
        private System.Windows.Forms.Label lblQuestion;
        private Guna.UI2.WinForms.Guna2TextBox txtAnswer;
        private Guna.UI2.WinForms.Guna2Button btnVerifyAnswer;
        private Guna.UI2.WinForms.Guna2Panel pnlPasswordArea;
        private Guna.UI2.WinForms.Guna2TextBox txtNewPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtConfirmPassword;
        private Guna.UI2.WinForms.Guna2Button btnResetPassword;
    }
}