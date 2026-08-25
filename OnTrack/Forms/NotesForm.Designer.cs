namespace OnTrack
{
    partial class NotesForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tlpMainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.pnlLeft = new Guna.UI2.WinForms.Guna2Panel();
            this.tlpLeftContent = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.guna2CirclePictureBox1 = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtTitle = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblReceiver = new System.Windows.Forms.Label();
            this.cmbReceiverUser = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblContent = new System.Windows.Forms.Label();
            this.txtContent = new Guna.UI2.WinForms.Guna2TextBox();
            this.tlpImageSelect = new System.Windows.Forms.TableLayoutPanel();
            this.btnSelectImage = new Guna.UI2.WinForms.Guna2Button();
            this.lblImagePath = new System.Windows.Forms.Label();
            this.flpMiniPreviews = new System.Windows.Forms.FlowLayoutPanel();
            this.tlpActionButtons = new System.Windows.Forms.TableLayoutPanel();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.btnUpdate = new Guna.UI2.WinForms.Guna2Button();
            this.btnDelete = new Guna.UI2.WinForms.Guna2Button();
            this.btnClear = new Guna.UI2.WinForms.Guna2Button();
            this.tlpRightLayout = new System.Windows.Forms.TableLayoutPanel();
            this.pnlRightTop = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvNotes = new Guna.UI2.WinForms.Guna2DataGridView();
            this.pnlSearchContainer = new Guna.UI2.WinForms.Guna2Panel();
            this.tlpSearch = new System.Windows.Forms.TableLayoutPanel();
            this.txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.cmbFilterStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbFilterUser = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnFilter = new Guna.UI2.WinForms.Guna2Button();
            this.btnClearFilter = new Guna.UI2.WinForms.Guna2Button();
            this.btnExportExcel = new Guna.UI2.WinForms.Guna2Button();
            this.btnExportPdf = new Guna.UI2.WinForms.Guna2Button();
            this.pnlRightBottom = new Guna.UI2.WinForms.Guna2Panel();
            this.tlpBottomDetails = new System.Windows.Forms.TableLayoutPanel();
            this.pbDetailMainPreview = new Guna.UI2.WinForms.Guna2PictureBox();
            this.tlpRightTextAndGallery = new System.Windows.Forms.TableLayoutPanel();
            this.txtDetailDescription = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnlGallery = new System.Windows.Forms.FlowLayoutPanel();
            this.label5 = new System.Windows.Forms.Label();
            this.tlpMainLayout.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.tlpLeftContent.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).BeginInit();
            this.tlpImageSelect.SuspendLayout();
            this.tlpActionButtons.SuspendLayout();
            this.tlpRightLayout.SuspendLayout();
            this.pnlRightTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotes)).BeginInit();
            this.pnlSearchContainer.SuspendLayout();
            this.tlpSearch.SuspendLayout();
            this.pnlRightBottom.SuspendLayout();
            this.tlpBottomDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbDetailMainPreview)).BeginInit();
            this.tlpRightTextAndGallery.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpMainLayout
            // 
            this.tlpMainLayout.ColumnCount = 2;
            this.tlpMainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 310F));
            this.tlpMainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMainLayout.Controls.Add(this.pnlLeft, 0, 0);
            this.tlpMainLayout.Controls.Add(this.tlpRightLayout, 1, 0);
            this.tlpMainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMainLayout.Location = new System.Drawing.Point(0, 0);
            this.tlpMainLayout.Margin = new System.Windows.Forms.Padding(0);
            this.tlpMainLayout.Name = "tlpMainLayout";
            this.tlpMainLayout.RowCount = 1;
            this.tlpMainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMainLayout.Size = new System.Drawing.Size(1690, 960);
            this.tlpMainLayout.TabIndex = 0;
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlLeft.Controls.Add(this.tlpLeftContent);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Margin = new System.Windows.Forms.Padding(0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Padding = new System.Windows.Forms.Padding(10);
            this.pnlLeft.Size = new System.Drawing.Size(310, 960);
            this.pnlLeft.TabIndex = 0;
            // 
            // tlpLeftContent
            // 
            this.tlpLeftContent.ColumnCount = 1;
            this.tlpLeftContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLeftContent.Controls.Add(this.panel1, 0, 0);
            this.tlpLeftContent.Controls.Add(this.lblTitle, 0, 1);
            this.tlpLeftContent.Controls.Add(this.txtTitle, 0, 2);
            this.tlpLeftContent.Controls.Add(this.lblStatus, 0, 3);
            this.tlpLeftContent.Controls.Add(this.cmbStatus, 0, 4);
            this.tlpLeftContent.Controls.Add(this.lblReceiver, 0, 5);
            this.tlpLeftContent.Controls.Add(this.cmbReceiverUser, 0, 6);
            this.tlpLeftContent.Controls.Add(this.lblContent, 0, 7);
            this.tlpLeftContent.Controls.Add(this.txtContent, 0, 8);
            this.tlpLeftContent.Controls.Add(this.tlpImageSelect, 0, 9);
            this.tlpLeftContent.Controls.Add(this.flpMiniPreviews, 0, 10);
            this.tlpLeftContent.Controls.Add(this.tlpActionButtons, 0, 11);
            this.tlpLeftContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpLeftContent.Location = new System.Drawing.Point(10, 10);
            this.tlpLeftContent.Name = "tlpLeftContent";
            this.tlpLeftContent.RowCount = 12;
            this.tlpLeftContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpLeftContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpLeftContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpLeftContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpLeftContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpLeftContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpLeftContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpLeftContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpLeftContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpLeftContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpLeftContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpLeftContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tlpLeftContent.Size = new System.Drawing.Size(290, 940);
            this.tlpLeftContent.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.guna2CirclePictureBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(290, 36);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
            this.label1.Location = new System.Drawing.Point(36, 0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.label1.Size = new System.Drawing.Size(254, 36);
            this.label1.TabIndex = 1;
            this.label1.Text = "📌 NOT YÖNETİMİ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // guna2CirclePictureBox1
            // 
            this.guna2CirclePictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.guna2CirclePictureBox1.ImageRotate = 0F;
            this.guna2CirclePictureBox1.Location = new System.Drawing.Point(0, 0);
            this.guna2CirclePictureBox1.Name = "guna2CirclePictureBox1";
            this.guna2CirclePictureBox1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CirclePictureBox1.Size = new System.Drawing.Size(36, 36);
            this.guna2CirclePictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2CirclePictureBox1.TabIndex = 0;
            this.guna2CirclePictureBox1.TabStop = false;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 40);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(290, 22);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Not Başlığı:";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtTitle
            // 
            this.txtTitle.BorderRadius = 5;
            this.txtTitle.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTitle.DefaultText = "";
            this.txtTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.txtTitle.Location = new System.Drawing.Point(0, 63);
            this.txtTitle.Margin = new System.Windows.Forms.Padding(0, 1, 0, 2);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.PlaceholderText = "Başlık Giriniz...";
            this.txtTitle.SelectedText = "";
            this.txtTitle.Size = new System.Drawing.Size(290, 33);
            this.txtTitle.TabIndex = 2;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblStatus.Location = new System.Drawing.Point(0, 98);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(290, 22);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = "Durumunu Seç:";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // cmbStatus
            // 
            this.cmbStatus.BackColor = System.Drawing.Color.Transparent;
            this.cmbStatus.BorderRadius = 5;
            this.cmbStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FocusedColor = System.Drawing.Color.Empty;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cmbStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbStatus.ItemHeight = 24;
            this.cmbStatus.Location = new System.Drawing.Point(0, 121);
            this.cmbStatus.Margin = new System.Windows.Forms.Padding(0, 1, 0, 2);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(290, 30);
            this.cmbStatus.TabIndex = 4;
            // 
            // lblReceiver
            // 
            this.lblReceiver.AutoSize = true;
            this.lblReceiver.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReceiver.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblReceiver.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblReceiver.Location = new System.Drawing.Point(0, 156);
            this.lblReceiver.Margin = new System.Windows.Forms.Padding(0);
            this.lblReceiver.Name = "lblReceiver";
            this.lblReceiver.Size = new System.Drawing.Size(290, 22);
            this.lblReceiver.TabIndex = 5;
            this.lblReceiver.Text = "Alıcı Kullanıcı:";
            this.lblReceiver.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // cmbReceiverUser
            // 
            this.cmbReceiverUser.BackColor = System.Drawing.Color.Transparent;
            this.cmbReceiverUser.BorderRadius = 5;
            this.cmbReceiverUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbReceiverUser.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbReceiverUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReceiverUser.FocusedColor = System.Drawing.Color.Empty;
            this.cmbReceiverUser.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cmbReceiverUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbReceiverUser.ItemHeight = 24;
            this.cmbReceiverUser.Location = new System.Drawing.Point(0, 179);
            this.cmbReceiverUser.Margin = new System.Windows.Forms.Padding(0, 1, 0, 2);
            this.cmbReceiverUser.Name = "cmbReceiverUser";
            this.cmbReceiverUser.Size = new System.Drawing.Size(290, 30);
            this.cmbReceiverUser.TabIndex = 6;
            // 
            // lblContent
            // 
            this.lblContent.AutoSize = true;
            this.lblContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContent.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblContent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblContent.Location = new System.Drawing.Point(0, 214);
            this.lblContent.Margin = new System.Windows.Forms.Padding(0);
            this.lblContent.Name = "lblContent";
            this.lblContent.Size = new System.Drawing.Size(290, 22);
            this.lblContent.TabIndex = 7;
            this.lblContent.Text = "Not İçeriği:";
            this.lblContent.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtContent
            // 
            this.txtContent.BorderRadius = 5;
            this.txtContent.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtContent.DefaultText = "";
            this.txtContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtContent.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.txtContent.Location = new System.Drawing.Point(0, 237);
            this.txtContent.Margin = new System.Windows.Forms.Padding(0, 1, 0, 4);
            this.txtContent.Multiline = true;
            this.txtContent.Name = "txtContent";
            this.txtContent.PlaceholderText = "Açıklama detaylarını buraya giriniz...";
            this.txtContent.SelectedText = "";
            this.txtContent.Size = new System.Drawing.Size(290, 284);
            this.txtContent.TabIndex = 8;
            // 
            // tlpImageSelect
            // 
            this.tlpImageSelect.ColumnCount = 2;
            this.tlpImageSelect.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tlpImageSelect.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpImageSelect.Controls.Add(this.btnSelectImage, 0, 0);
            this.tlpImageSelect.Controls.Add(this.lblImagePath, 1, 0);
            this.tlpImageSelect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpImageSelect.Location = new System.Drawing.Point(0, 526);
            this.tlpImageSelect.Margin = new System.Windows.Forms.Padding(0, 1, 0, 2);
            this.tlpImageSelect.Name = "tlpImageSelect";
            this.tlpImageSelect.RowCount = 1;
            this.tlpImageSelect.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpImageSelect.Size = new System.Drawing.Size(290, 33);
            this.tlpImageSelect.TabIndex = 9;
            // 
            // btnSelectImage
            // 
            this.btnSelectImage.BorderRadius = 5;
            this.btnSelectImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSelectImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSelectImage.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.btnSelectImage.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnSelectImage.ForeColor = System.Drawing.Color.White;
            this.btnSelectImage.Location = new System.Drawing.Point(0, 1);
            this.btnSelectImage.Margin = new System.Windows.Forms.Padding(0, 1, 4, 1);
            this.btnSelectImage.Name = "btnSelectImage";
            this.btnSelectImage.Size = new System.Drawing.Size(96, 31);
            this.btnSelectImage.TabIndex = 0;
            this.btnSelectImage.Text = "📁 Görsel";
            // 
            // lblImagePath
            // 
            this.lblImagePath.AutoSize = true;
            this.lblImagePath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblImagePath.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblImagePath.ForeColor = System.Drawing.Color.Gray;
            this.lblImagePath.Location = new System.Drawing.Point(103, 0);
            this.lblImagePath.Name = "lblImagePath";
            this.lblImagePath.Size = new System.Drawing.Size(184, 33);
            this.lblImagePath.TabIndex = 1;
            this.lblImagePath.Text = "Dosya Seçilmedi";
            this.lblImagePath.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpMiniPreviews
            // 
            this.flpMiniPreviews.AutoScroll = true;
            this.flpMiniPreviews.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.flpMiniPreviews.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpMiniPreviews.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMiniPreviews.Location = new System.Drawing.Point(0, 562);
            this.flpMiniPreviews.Margin = new System.Windows.Forms.Padding(0, 1, 0, 4);
            this.flpMiniPreviews.Name = "flpMiniPreviews";
            this.flpMiniPreviews.Size = new System.Drawing.Size(290, 284);
            this.flpMiniPreviews.TabIndex = 10;
            // 
            // tlpActionButtons
            // 
            this.tlpActionButtons.ColumnCount = 2;
            this.tlpActionButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpActionButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpActionButtons.Controls.Add(this.btnSave, 0, 0);
            this.tlpActionButtons.Controls.Add(this.btnUpdate, 1, 0);
            this.tlpActionButtons.Controls.Add(this.btnDelete, 0, 1);
            this.tlpActionButtons.Controls.Add(this.btnClear, 1, 1);
            this.tlpActionButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpActionButtons.Location = new System.Drawing.Point(0, 850);
            this.tlpActionButtons.Margin = new System.Windows.Forms.Padding(0);
            this.tlpActionButtons.Name = "tlpActionButtons";
            this.tlpActionButtons.RowCount = 2;
            this.tlpActionButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpActionButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpActionButtons.Size = new System.Drawing.Size(290, 90);
            this.tlpActionButtons.TabIndex = 11;
            // 
            // btnSave
            // 
            this.btnSave.BorderRadius = 5;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(0, 2);
            this.btnSave.Margin = new System.Windows.Forms.Padding(0, 2, 3, 3);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(142, 40);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "+ Kaydet";
            // 
            // btnUpdate
            // 
            this.btnUpdate.BorderRadius = 5;
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnUpdate.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(148, 2);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 2, 0, 3);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(142, 40);
            this.btnUpdate.TabIndex = 1;
            this.btnUpdate.Text = "✏️ Güncelle";
            // 
            // btnDelete
            // 
            this.btnDelete.BorderRadius = 5;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDelete.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(0, 48);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(0, 3, 3, 2);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(142, 40);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "🗑️ Sil";
            // 
            // btnClear
            // 
            this.btnClear.BorderRadius = 5;
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnClear.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(148, 48);
            this.btnClear.Margin = new System.Windows.Forms.Padding(3, 3, 0, 2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(142, 40);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "🧹 Temizle";
            // 
            // tlpRightLayout
            // 
            this.tlpRightLayout.ColumnCount = 1;
            this.tlpRightLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRightLayout.Controls.Add(this.pnlRightTop, 0, 0);
            this.tlpRightLayout.Controls.Add(this.pnlRightBottom, 0, 1);
            this.tlpRightLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRightLayout.Location = new System.Drawing.Point(310, 0);
            this.tlpRightLayout.Margin = new System.Windows.Forms.Padding(0);
            this.tlpRightLayout.Name = "tlpRightLayout";
            this.tlpRightLayout.RowCount = 2;
            this.tlpRightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpRightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpRightLayout.Size = new System.Drawing.Size(1380, 960);
            this.tlpRightLayout.TabIndex = 1;
            // 
            // pnlRightTop
            // 
            this.pnlRightTop.Controls.Add(this.dgvNotes);
            this.pnlRightTop.Controls.Add(this.pnlSearchContainer);
            this.pnlRightTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightTop.Location = new System.Drawing.Point(8, 8);
            this.pnlRightTop.Margin = new System.Windows.Forms.Padding(8, 8, 8, 4);
            this.pnlRightTop.Name = "pnlRightTop";
            this.pnlRightTop.Size = new System.Drawing.Size(1364, 564);
            this.pnlRightTop.TabIndex = 0;
            // 
            // dgvNotes
            // 
            this.dgvNotes.AllowUserToAddRows = false;
            this.dgvNotes.AllowUserToResizeColumns = false;
            this.dgvNotes.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvNotes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvNotes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvNotes.ColumnHeadersHeight = 32;
            this.dgvNotes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 8F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvNotes.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNotes.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.dgvNotes.Location = new System.Drawing.Point(0, 42);
            this.dgvNotes.Name = "dgvNotes";
            this.dgvNotes.ReadOnly = true;
            this.dgvNotes.RowHeadersVisible = false;
            this.dgvNotes.RowHeadersWidth = 51;
            this.dgvNotes.RowTemplate.Height = 28;
            this.dgvNotes.Size = new System.Drawing.Size(1364, 522);
            this.dgvNotes.TabIndex = 1;
            this.dgvNotes.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvNotes.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.dgvNotes.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
            this.dgvNotes.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.dgvNotes.ThemeStyle.HeaderStyle.Height = 32;
            this.dgvNotes.ThemeStyle.ReadOnly = true;
            this.dgvNotes.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.dgvNotes.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.dgvNotes.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.dgvNotes.ThemeStyle.RowsStyle.Height = 28;
            this.dgvNotes.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            this.dgvNotes.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            // 
            // pnlSearchContainer
            // 
            this.pnlSearchContainer.Controls.Add(this.tlpSearch);
            this.pnlSearchContainer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearchContainer.Location = new System.Drawing.Point(0, 0);
            this.pnlSearchContainer.Name = "pnlSearchContainer";
            this.pnlSearchContainer.Size = new System.Drawing.Size(1364, 42);
            this.pnlSearchContainer.TabIndex = 0;
            // 
            // tlpSearch
            // 
            this.tlpSearch.ColumnCount = 7;
            this.tlpSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.tlpSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14F));
            this.tlpSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14F));
            this.tlpSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11F));
            this.tlpSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11F));
            this.tlpSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11F));
            this.tlpSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11F));
            this.tlpSearch.Controls.Add(this.txtSearch, 0, 0);
            this.tlpSearch.Controls.Add(this.cmbFilterStatus, 1, 0);
            this.tlpSearch.Controls.Add(this.cmbFilterUser, 2, 0);
            this.tlpSearch.Controls.Add(this.btnFilter, 3, 0);
            this.tlpSearch.Controls.Add(this.btnClearFilter, 4, 0);
            this.tlpSearch.Controls.Add(this.btnExportExcel, 5, 0);
            this.tlpSearch.Controls.Add(this.btnExportPdf, 6, 0);
            this.tlpSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSearch.Location = new System.Drawing.Point(0, 0);
            this.tlpSearch.Margin = new System.Windows.Forms.Padding(0);
            this.tlpSearch.Name = "tlpSearch";
            this.tlpSearch.RowCount = 1;
            this.tlpSearch.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSearch.Size = new System.Drawing.Size(1364, 42);
            this.tlpSearch.TabIndex = 0;
            // 
            // txtSearch
            // 
            this.txtSearch.BorderRadius = 5;
            this.txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearch.DefaultText = "";
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.txtSearch.Location = new System.Drawing.Point(2, 2);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(2);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "🔍 Arama yapın...";
            this.txtSearch.SelectedText = "";
            this.txtSearch.Size = new System.Drawing.Size(377, 38);
            this.txtSearch.TabIndex = 0;
            // 
            // cmbFilterStatus
            // 
            this.cmbFilterStatus.BackColor = System.Drawing.Color.Transparent;
            this.cmbFilterStatus.BorderRadius = 5;
            this.cmbFilterStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbFilterStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterStatus.FocusedColor = System.Drawing.Color.Empty;
            this.cmbFilterStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cmbFilterStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbFilterStatus.ItemHeight = 28;
            this.cmbFilterStatus.Location = new System.Drawing.Point(383, 2);
            this.cmbFilterStatus.Margin = new System.Windows.Forms.Padding(2);
            this.cmbFilterStatus.Name = "cmbFilterStatus";
            this.cmbFilterStatus.Size = new System.Drawing.Size(186, 34);
            this.cmbFilterStatus.TabIndex = 1;
            // 
            // cmbFilterUser
            // 
            this.cmbFilterUser.BackColor = System.Drawing.Color.Transparent;
            this.cmbFilterUser.BorderRadius = 5;
            this.cmbFilterUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbFilterUser.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbFilterUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterUser.FocusedColor = System.Drawing.Color.Empty;
            this.cmbFilterUser.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cmbFilterUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbFilterUser.ItemHeight = 28;
            this.cmbFilterUser.Location = new System.Drawing.Point(573, 2);
            this.cmbFilterUser.Margin = new System.Windows.Forms.Padding(2);
            this.cmbFilterUser.Name = "cmbFilterUser";
            this.cmbFilterUser.Size = new System.Drawing.Size(186, 34);
            this.cmbFilterUser.TabIndex = 2;
            // 
            // btnFilter
            // 
            this.btnFilter.BorderRadius = 5;
            this.btnFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFilter.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.btnFilter.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnFilter.ForeColor = System.Drawing.Color.White;
            this.btnFilter.Location = new System.Drawing.Point(763, 2);
            this.btnFilter.Margin = new System.Windows.Forms.Padding(2);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(146, 38);
            this.btnFilter.TabIndex = 3;
            this.btnFilter.Text = "🔍 Filtrele";
            // 
            // btnClearFilter
            // 
            this.btnClearFilter.BorderRadius = 5;
            this.btnClearFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnClearFilter.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnClearFilter.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnClearFilter.ForeColor = System.Drawing.Color.White;
            this.btnClearFilter.Location = new System.Drawing.Point(913, 2);
            this.btnClearFilter.Margin = new System.Windows.Forms.Padding(2);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(146, 38);
            this.btnClearFilter.TabIndex = 4;
            this.btnClearFilter.Text = "🧹 Temizle";
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.BorderRadius = 5;
            this.btnExportExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportExcel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnExportExcel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnExportExcel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnExportExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportExcel.Location = new System.Drawing.Point(1063, 2);
            this.btnExportExcel.Margin = new System.Windows.Forms.Padding(2);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(146, 38);
            this.btnExportExcel.TabIndex = 5;
            this.btnExportExcel.Text = "📊 Excel";
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // btnExportPdf
            // 
            this.btnExportPdf.BorderRadius = 5;
            this.btnExportPdf.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportPdf.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnExportPdf.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnExportPdf.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnExportPdf.ForeColor = System.Drawing.Color.White;
            this.btnExportPdf.Location = new System.Drawing.Point(1213, 2);
            this.btnExportPdf.Margin = new System.Windows.Forms.Padding(2);
            this.btnExportPdf.Name = "btnExportPdf";
            this.btnExportPdf.Size = new System.Drawing.Size(149, 38);
            this.btnExportPdf.TabIndex = 6;
            this.btnExportPdf.Text = "📄 PDF";
            this.btnExportPdf.Click += new System.EventHandler(this.btnExportPdf_Click);
            // 
            // pnlRightBottom
            // 
            this.pnlRightBottom.Controls.Add(this.tlpBottomDetails);
            this.pnlRightBottom.Controls.Add(this.label5);
            this.pnlRightBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightBottom.Location = new System.Drawing.Point(8, 580);
            this.pnlRightBottom.Margin = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this.pnlRightBottom.Name = "pnlRightBottom";
            this.pnlRightBottom.Size = new System.Drawing.Size(1364, 372);
            this.pnlRightBottom.TabIndex = 1;
            // 
            // tlpBottomDetails
            // 
            this.tlpBottomDetails.ColumnCount = 2;
            this.tlpBottomDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpBottomDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpBottomDetails.Controls.Add(this.pbDetailMainPreview, 0, 0);
            this.tlpBottomDetails.Controls.Add(this.tlpRightTextAndGallery, 1, 0);
            this.tlpBottomDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBottomDetails.Location = new System.Drawing.Point(0, 23);
            this.tlpBottomDetails.Margin = new System.Windows.Forms.Padding(0);
            this.tlpBottomDetails.Name = "tlpBottomDetails";
            this.tlpBottomDetails.RowCount = 1;
            this.tlpBottomDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBottomDetails.Size = new System.Drawing.Size(1364, 349);
            this.tlpBottomDetails.TabIndex = 1;
            // 
            // pbDetailMainPreview
            // 
            this.pbDetailMainPreview.BorderRadius = 5;
            this.pbDetailMainPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbDetailMainPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbDetailMainPreview.ImageRotate = 0F;
            this.pbDetailMainPreview.Location = new System.Drawing.Point(0, 0);
            this.pbDetailMainPreview.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.pbDetailMainPreview.Name = "pbDetailMainPreview";
            this.pbDetailMainPreview.Size = new System.Drawing.Size(539, 349);
            this.pbDetailMainPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbDetailMainPreview.TabIndex = 0;
            this.pbDetailMainPreview.TabStop = false;
            // 
            // tlpRightTextAndGallery
            // 
            this.tlpRightTextAndGallery.ColumnCount = 1;
            this.tlpRightTextAndGallery.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRightTextAndGallery.Controls.Add(this.txtDetailDescription, 0, 0);
            this.tlpRightTextAndGallery.Controls.Add(this.pnlGallery, 0, 1);
            this.tlpRightTextAndGallery.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRightTextAndGallery.Location = new System.Drawing.Point(545, 0);
            this.tlpRightTextAndGallery.Margin = new System.Windows.Forms.Padding(0);
            this.tlpRightTextAndGallery.Name = "tlpRightTextAndGallery";
            this.tlpRightTextAndGallery.RowCount = 2;
            this.tlpRightTextAndGallery.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRightTextAndGallery.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tlpRightTextAndGallery.Size = new System.Drawing.Size(819, 349);
            this.tlpRightTextAndGallery.TabIndex = 1;
            // 
            // txtDetailDescription
            // 
            this.txtDetailDescription.BorderRadius = 5;
            this.txtDetailDescription.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDetailDescription.DefaultText = "";
            this.txtDetailDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDetailDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDetailDescription.Location = new System.Drawing.Point(0, 0);
            this.txtDetailDescription.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.txtDetailDescription.Multiline = true;
            this.txtDetailDescription.Name = "txtDetailDescription";
            this.txtDetailDescription.PlaceholderText = "";
            this.txtDetailDescription.ReadOnly = true;
            this.txtDetailDescription.SelectedText = "";
            this.txtDetailDescription.Size = new System.Drawing.Size(819, 276);
            this.txtDetailDescription.TabIndex = 0;
            // 
            // pnlGallery
            // 
            this.pnlGallery.AutoScroll = true;
            this.pnlGallery.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.pnlGallery.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGallery.Location = new System.Drawing.Point(0, 281);
            this.pnlGallery.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.pnlGallery.Name = "pnlGallery";
            this.pnlGallery.Padding = new System.Windows.Forms.Padding(2);
            this.pnlGallery.Size = new System.Drawing.Size(819, 68);
            this.pnlGallery.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Dock = System.Windows.Forms.DockStyle.Top;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
            this.label5.Location = new System.Drawing.Point(0, 0);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label5.Size = new System.Drawing.Size(241, 23);
            this.label5.TabIndex = 0;
            this.label5.Text = "📌 Seçili Not Detayı ve Görselleri";
            // 
            // NotesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1690, 960);
            this.Controls.Add(this.tlpMainLayout);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "NotesForm";
            this.Text = "Not Yönetimi";
            this.tlpMainLayout.ResumeLayout(false);
            this.pnlLeft.ResumeLayout(false);
            this.tlpLeftContent.ResumeLayout(false);
            this.tlpLeftContent.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).EndInit();
            this.tlpImageSelect.ResumeLayout(false);
            this.tlpImageSelect.PerformLayout();
            this.tlpActionButtons.ResumeLayout(false);
            this.tlpRightLayout.ResumeLayout(false);
            this.pnlRightTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotes)).EndInit();
            this.pnlSearchContainer.ResumeLayout(false);
            this.tlpSearch.ResumeLayout(false);
            this.pnlRightBottom.ResumeLayout(false);
            this.pnlRightBottom.PerformLayout();
            this.tlpBottomDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbDetailMainPreview)).EndInit();
            this.tlpRightTextAndGallery.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpMainLayout;
        private Guna.UI2.WinForms.Guna2Panel pnlLeft;
        private System.Windows.Forms.TableLayoutPanel tlpLeftContent;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2CirclePictureBox guna2CirclePictureBox1;
        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2TextBox txtTitle;
        private System.Windows.Forms.Label lblStatus;
        private Guna.UI2.WinForms.Guna2ComboBox cmbStatus;
        private System.Windows.Forms.Label lblReceiver;
        private Guna.UI2.WinForms.Guna2ComboBox cmbReceiverUser;
        private System.Windows.Forms.Label lblContent;
        private Guna.UI2.WinForms.Guna2TextBox txtContent;
        private System.Windows.Forms.TableLayoutPanel tlpImageSelect;
        private Guna.UI2.WinForms.Guna2Button btnSelectImage;
        private System.Windows.Forms.Label lblImagePath;
        private System.Windows.Forms.FlowLayoutPanel flpMiniPreviews;
        private System.Windows.Forms.TableLayoutPanel tlpActionButtons;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private Guna.UI2.WinForms.Guna2Button btnUpdate;
        private Guna.UI2.WinForms.Guna2Button btnDelete;
        private Guna.UI2.WinForms.Guna2Button btnClear;
        private System.Windows.Forms.TableLayoutPanel tlpRightLayout;
        private Guna.UI2.WinForms.Guna2Panel pnlRightTop;
        private Guna.UI2.WinForms.Guna2Panel pnlSearchContainer;
        private System.Windows.Forms.TableLayoutPanel tlpSearch;
        private Guna.UI2.WinForms.Guna2TextBox txtSearch;
        private Guna.UI2.WinForms.Guna2ComboBox cmbFilterStatus;
        private Guna.UI2.WinForms.Guna2ComboBox cmbFilterUser;
        private Guna.UI2.WinForms.Guna2Button btnFilter;
        private Guna.UI2.WinForms.Guna2Button btnClearFilter;
        private Guna.UI2.WinForms.Guna2Button btnExportExcel;
        private Guna.UI2.WinForms.Guna2Button btnExportPdf;
        private Guna.UI2.WinForms.Guna2DataGridView dgvNotes;
        private Guna.UI2.WinForms.Guna2Panel pnlRightBottom;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TableLayoutPanel tlpBottomDetails;
        private Guna.UI2.WinForms.Guna2PictureBox pbDetailMainPreview;
        private System.Windows.Forms.TableLayoutPanel tlpRightTextAndGallery;
        private Guna.UI2.WinForms.Guna2TextBox txtDetailDescription;
        private System.Windows.Forms.FlowLayoutPanel pnlGallery;
    }
}