namespace OnTrack.Forms
{
    partial class SetSecurityQuestionForm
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
            this.guna2DragControl1 = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.pnlTopBar = new Guna.UI2.WinForms.Guna2Panel();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.lblMainTitle = new System.Windows.Forms.Label();
            this.btnCloseControl = new Guna.UI2.WinForms.Guna2ControlBox();
            this.pnlContainer = new Guna.UI2.WinForms.Guna2Panel();
            this.lblAnswerHeader = new System.Windows.Forms.Label();
            this.lblSelectHeader = new System.Windows.Forms.Label();
            this.cmbQuestions = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtAnswer = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.pnlTopBar.SuspendLayout();
            this.pnlContainer.SuspendLayout();
            this.SuspendLayout();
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
            this.pnlTopBar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(613, 105);
            this.pnlTopBar.TabIndex = 0;
            // 
            // lblSubTitle
            // 
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblSubTitle.Location = new System.Drawing.Point(27, 59);
            this.lblSubTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(335, 20);
            this.lblSubTitle.TabIndex = 2;
            this.lblSubTitle.Text = "Hesap güvenliğiniz için bir soru seçip yanıtlayınız.";
            // 
            // lblMainTitle
            // 
            this.lblMainTitle.AutoSize = true;
            this.lblMainTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblMainTitle.ForeColor = System.Drawing.Color.White;
            this.lblMainTitle.Location = new System.Drawing.Point(27, 22);
            this.lblMainTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMainTitle.Name = "lblMainTitle";
            this.lblMainTitle.Size = new System.Drawing.Size(275, 30);
            this.lblMainTitle.TabIndex = 1;
            this.lblMainTitle.Text = "Güvenlik Sorusu Belirleme";
            // 
            // btnCloseControl
            // 
            this.btnCloseControl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCloseControl.BorderRadius = 6;
            this.btnCloseControl.FillColor = System.Drawing.Color.Transparent;
            this.btnCloseControl.IconColor = System.Drawing.Color.White;
            this.btnCloseControl.Location = new System.Drawing.Point(557, 15);
            this.btnCloseControl.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCloseControl.Name = "btnCloseControl";
            this.btnCloseControl.Size = new System.Drawing.Size(40, 37);
            this.btnCloseControl.TabIndex = 0;
            // 
            // pnlContainer
            // 
            this.pnlContainer.BackColor = System.Drawing.Color.White;
            this.pnlContainer.Controls.Add(this.lblAnswerHeader);
            this.pnlContainer.Controls.Add(this.lblSelectHeader);
            this.pnlContainer.Controls.Add(this.cmbQuestions);
            this.pnlContainer.Controls.Add(this.txtAnswer);
            this.pnlContainer.Controls.Add(this.btnSave);
            this.pnlContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContainer.Location = new System.Drawing.Point(0, 105);
            this.pnlContainer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlContainer.Name = "pnlContainer";
            this.pnlContainer.Size = new System.Drawing.Size(613, 338);
            this.pnlContainer.TabIndex = 1;
            // 
            // lblAnswerHeader
            // 
            this.lblAnswerHeader.AutoSize = true;
            this.lblAnswerHeader.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblAnswerHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.lblAnswerHeader.Location = new System.Drawing.Point(29, 121);
            this.lblAnswerHeader.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAnswerHeader.Name = "lblAnswerHeader";
            this.lblAnswerHeader.Size = new System.Drawing.Size(126, 19);
            this.lblAnswerHeader.TabIndex = 4;
            this.lblAnswerHeader.Text = "CEVABINIZI GİRİN";
            // 
            // lblSelectHeader
            // 
            this.lblSelectHeader.AutoSize = true;
            this.lblSelectHeader.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblSelectHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.lblSelectHeader.Location = new System.Drawing.Point(29, 22);
            this.lblSelectHeader.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSelectHeader.Name = "lblSelectHeader";
            this.lblSelectHeader.Size = new System.Drawing.Size(148, 19);
            this.lblSelectHeader.TabIndex = 3;
            this.lblSelectHeader.Text = "GÜVENLİK SORUNUZ";
            // 
            // cmbQuestions
            // 
            this.cmbQuestions.BackColor = System.Drawing.Color.Transparent;
            this.cmbQuestions.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cmbQuestions.BorderRadius = 10;
            this.cmbQuestions.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbQuestions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbQuestions.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.cmbQuestions.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.cmbQuestions.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbQuestions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbQuestions.ItemHeight = 36;
            this.cmbQuestions.Items.AddRange(new object[] {
            "İlk evcil hayvanınızın adı nedir?",
            "En sevdiğiniz ilkokul öğretmeninizin adı nedir?",
            "Doğduğunuz şehir neresidir?",
            "Annenizin kızlık soyadı nedir?",
            "Çocukluktaki en yakın arkadaşınızın adı nedir?"});
            this.cmbQuestions.Location = new System.Drawing.Point(29, 47);
            this.cmbQuestions.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbQuestions.Name = "cmbQuestions";
            this.cmbQuestions.Size = new System.Drawing.Size(553, 42);
            this.cmbQuestions.TabIndex = 0;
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
            this.txtAnswer.Location = new System.Drawing.Point(29, 145);
            this.txtAnswer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtAnswer.Name = "txtAnswer";
            this.txtAnswer.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtAnswer.PlaceholderText = "Cevabınızı giriniz";
            this.txtAnswer.SelectedText = "";
            this.txtAnswer.Size = new System.Drawing.Size(555, 55);
            this.txtAnswer.TabIndex = 1;
            // 
            // btnSave
            // 
            this.btnSave.Animated = true;
            this.btnSave.BorderRadius = 10;
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnSave.Location = new System.Drawing.Point(29, 236);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(555, 59);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "GÜVENLİK SORUSUNU KAYDET";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // SetSecurityQuestionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(613, 443);
            this.Controls.Add(this.pnlContainer);
            this.Controls.Add(this.pnlTopBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "SetSecurityQuestionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Güvenlik Sorusu Belirleme";
            this.Load += new System.EventHandler(this.SetSecurityQuestionForm_Load);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlContainer.ResumeLayout(false);
            this.pnlContainer.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl1;
        private Guna.UI2.WinForms.Guna2Panel pnlTopBar;
        private Guna.UI2.WinForms.Guna2ControlBox btnCloseControl;
        private System.Windows.Forms.Label lblMainTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlContainer;
        private System.Windows.Forms.Label lblSelectHeader;
        private System.Windows.Forms.Label lblAnswerHeader;
        private Guna.UI2.WinForms.Guna2ComboBox cmbQuestions;
        private Guna.UI2.WinForms.Guna2TextBox txtAnswer;
        private Guna.UI2.WinForms.Guna2Button btnSave;
    }
}