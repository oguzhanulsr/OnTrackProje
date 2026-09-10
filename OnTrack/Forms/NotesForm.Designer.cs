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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NotesForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tlpMainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.pnlLeftContainer = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlLeftOuterLayout = new System.Windows.Forms.Panel();
            this.pnlLeftScrollableContainer = new System.Windows.Forms.Panel();
            this.tlpLeftFormFields = new System.Windows.Forms.TableLayoutPanel();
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
            this.tlpFileSelect = new System.Windows.Forms.TableLayoutPanel();
            this.pnlFileDropZone = new Guna.UI2.WinForms.Guna2Panel();
            this.lblDropFileText = new System.Windows.Forms.Label();
            this.btnDownloadFile = new Guna.UI2.WinForms.Guna2Button();
            this.pnlFileChip = new Guna.UI2.WinForms.Guna2Panel();
            this.btnRemoveFileChip = new Guna.UI2.WinForms.Guna2Button();
            this.lblChipFileName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblChipIcon = new System.Windows.Forms.Label();
            this.tlpImageSelect = new System.Windows.Forms.TableLayoutPanel();
            this.btnSelectImage = new Guna.UI2.WinForms.Guna2Button();
            this.lblImagePath = new System.Windows.Forms.Label();
            this.flpMiniPreviews = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlActionButtonsContainer = new Guna.UI2.WinForms.Guna2Panel();
            this.tlpActionButtons = new System.Windows.Forms.TableLayoutPanel();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.btnUpdate = new Guna.UI2.WinForms.Guna2Button();
            this.btnDelete = new Guna.UI2.WinForms.Guna2Button();
            this.btnClear = new Guna.UI2.WinForms.Guna2Button();
            this.tlpRightLayout = new System.Windows.Forms.TableLayoutPanel();
            this.pnlRightTop = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvNotes = new Guna.UI2.WinForms.Guna2DataGridView();
            this.pnlSearchAndExport = new Guna.UI2.WinForms.Guna2Panel();
            this.tblSearchAndExport = new System.Windows.Forms.TableLayoutPanel();
            this.txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.cmbFilterStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbFilterUser = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnFilter = new Guna.UI2.WinForms.Guna2Button();
            this.btnClearFilter = new Guna.UI2.WinForms.Guna2Button();
            this.btnExportExcel = new Guna.UI2.WinForms.Guna2Button();
            this.btnExportPdf = new Guna.UI2.WinForms.Guna2Button();
            this.pnlRightBottom = new Guna.UI2.WinForms.Guna2Panel();
            this.gbDetailPanel = new Guna.UI2.WinForms.Guna2GroupBox();
            this.tlpBottomDetails = new System.Windows.Forms.TableLayoutPanel();
            this.tlpRightTextAndGallery = new System.Windows.Forms.TableLayoutPanel();
            this.txtDetailDescription = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnlGallery = new System.Windows.Forms.FlowLayoutPanel();
            this.pbDetailMainPreview = new Guna.UI2.WinForms.Guna2PictureBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.tlpMainLayout.SuspendLayout();
            this.pnlLeftContainer.SuspendLayout();
            this.pnlLeftOuterLayout.SuspendLayout();
            this.pnlLeftScrollableContainer.SuspendLayout();
            this.tlpLeftFormFields.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).BeginInit();
            this.tlpFileSelect.SuspendLayout();
            this.pnlFileDropZone.SuspendLayout();
            this.pnlFileChip.SuspendLayout();
            this.tlpImageSelect.SuspendLayout();
            this.pnlActionButtonsContainer.SuspendLayout();
            this.tlpActionButtons.SuspendLayout();
            this.tlpRightLayout.SuspendLayout();
            this.pnlRightTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotes)).BeginInit();
            this.pnlSearchAndExport.SuspendLayout();
            this.tblSearchAndExport.SuspendLayout();
            this.pnlRightBottom.SuspendLayout();
            this.gbDetailPanel.SuspendLayout();
            this.tlpBottomDetails.SuspendLayout();
            this.tlpRightTextAndGallery.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbDetailMainPreview)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpMainLayout
            // 
            this.tlpMainLayout.ColumnCount = 2;
            this.tlpMainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 340F));
            this.tlpMainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMainLayout.Controls.Add(this.pnlLeftContainer, 0, 0);
            this.tlpMainLayout.Controls.Add(this.tlpRightLayout, 1, 0);
            this.tlpMainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMainLayout.Location = new System.Drawing.Point(0, 0);
            this.tlpMainLayout.Margin = new System.Windows.Forms.Padding(0);
            this.tlpMainLayout.Name = "tlpMainLayout";
            this.tlpMainLayout.RowCount = 1;
            this.tlpMainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMainLayout.Size = new System.Drawing.Size(1600, 923);
            this.tlpMainLayout.TabIndex = 0;
            // 
            // pnlLeftContainer
            // 
            this.pnlLeftContainer.BackColor = System.Drawing.Color.White;
            this.pnlLeftContainer.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.pnlLeftContainer.BorderThickness = 1;
            this.pnlLeftContainer.Controls.Add(this.pnlLeftOuterLayout);
            this.pnlLeftContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeftContainer.Location = new System.Drawing.Point(0, 0);
            this.pnlLeftContainer.Margin = new System.Windows.Forms.Padding(0);
            this.pnlLeftContainer.Name = "pnlLeftContainer";
            this.pnlLeftContainer.Padding = new System.Windows.Forms.Padding(12);
            this.pnlLeftContainer.Size = new System.Drawing.Size(340, 923);
            this.pnlLeftContainer.TabIndex = 0;
            // 
            // pnlLeftOuterLayout
            // 
            this.pnlLeftOuterLayout.Controls.Add(this.pnlLeftScrollableContainer);
            this.pnlLeftOuterLayout.Controls.Add(this.pnlActionButtonsContainer);
            this.pnlLeftOuterLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeftOuterLayout.Location = new System.Drawing.Point(12, 12);
            this.pnlLeftOuterLayout.Margin = new System.Windows.Forms.Padding(0);
            this.pnlLeftOuterLayout.Name = "pnlLeftOuterLayout";
            this.pnlLeftOuterLayout.Size = new System.Drawing.Size(316, 899);
            this.pnlLeftOuterLayout.TabIndex = 0;
            // 
            // pnlLeftScrollableContainer
            // 
            this.pnlLeftScrollableContainer.AutoScroll = true;
            this.pnlLeftScrollableContainer.Controls.Add(this.tlpLeftFormFields);
            this.pnlLeftScrollableContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeftScrollableContainer.Location = new System.Drawing.Point(0, 0);
            this.pnlLeftScrollableContainer.Margin = new System.Windows.Forms.Padding(0);
            this.pnlLeftScrollableContainer.Name = "pnlLeftScrollableContainer";
            this.pnlLeftScrollableContainer.Size = new System.Drawing.Size(316, 804);
            this.pnlLeftScrollableContainer.TabIndex = 0;
            // 
            // tlpLeftFormFields
            // 
            this.tlpLeftFormFields.AutoSize = true;
            this.tlpLeftFormFields.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpLeftFormFields.ColumnCount = 1;
            this.tlpLeftFormFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLeftFormFields.Controls.Add(this.panel1, 0, 0);
            this.tlpLeftFormFields.Controls.Add(this.lblTitle, 0, 1);
            this.tlpLeftFormFields.Controls.Add(this.txtTitle, 0, 2);
            this.tlpLeftFormFields.Controls.Add(this.lblStatus, 0, 3);
            this.tlpLeftFormFields.Controls.Add(this.cmbStatus, 0, 4);
            this.tlpLeftFormFields.Controls.Add(this.lblReceiver, 0, 5);
            this.tlpLeftFormFields.Controls.Add(this.cmbReceiverUser, 0, 6);
            this.tlpLeftFormFields.Controls.Add(this.lblContent, 0, 7);
            this.tlpLeftFormFields.Controls.Add(this.txtContent, 0, 8);
            this.tlpLeftFormFields.Controls.Add(this.tlpFileSelect, 0, 9);
            this.tlpLeftFormFields.Controls.Add(this.tlpImageSelect, 0, 10);
            this.tlpLeftFormFields.Controls.Add(this.flpMiniPreviews, 0, 11);
            this.tlpLeftFormFields.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpLeftFormFields.Location = new System.Drawing.Point(0, 0);
            this.tlpLeftFormFields.Margin = new System.Windows.Forms.Padding(0);
            this.tlpLeftFormFields.Name = "tlpLeftFormFields";
            this.tlpLeftFormFields.RowCount = 12;
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 105F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 220F));
            this.tlpLeftFormFields.Size = new System.Drawing.Size(316, 760);
            this.tlpLeftFormFields.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.guna2CirclePictureBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(316, 45);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.label1.Location = new System.Drawing.Point(36, 0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.label1.Size = new System.Drawing.Size(280, 45);
            this.label1.TabIndex = 1;
            this.label1.Text = "NOT YÖNETİMİ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // guna2CirclePictureBox1
            // 
            this.guna2CirclePictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.guna2CirclePictureBox1.ErrorImage = null;
            this.guna2CirclePictureBox1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            this.guna2CirclePictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("guna2CirclePictureBox1.Image")));
            this.guna2CirclePictureBox1.ImageRotate = 0F;
            this.guna2CirclePictureBox1.Location = new System.Drawing.Point(0, 0);
            this.guna2CirclePictureBox1.Name = "guna2CirclePictureBox1";
            this.guna2CirclePictureBox1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CirclePictureBox1.Size = new System.Drawing.Size(36, 45);
            this.guna2CirclePictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2CirclePictureBox1.TabIndex = 0;
            this.guna2CirclePictureBox1.TabStop = false;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 45);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(316, 22);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Not Başlığı";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtTitle
            // 
            this.txtTitle.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtTitle.BorderRadius = 6;
            this.txtTitle.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTitle.DefaultText = "";
            this.txtTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTitle.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.txtTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.txtTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtTitle.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(140)))), ((int)(((byte)(248)))));
            this.txtTitle.Location = new System.Drawing.Point(0, 69);
            this.txtTitle.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtTitle.PlaceholderText = "Başlık Giriniz...";
            this.txtTitle.SelectedText = "";
            this.txtTitle.Size = new System.Drawing.Size(316, 34);
            this.txtTitle.TabIndex = 2;
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblStatus.Location = new System.Drawing.Point(0, 105);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(316, 22);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = "Durumunu Seç";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // cmbStatus
            // 
            this.cmbStatus.BackColor = System.Drawing.Color.Transparent;
            this.cmbStatus.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.cmbStatus.BorderRadius = 6;
            this.cmbStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.cmbStatus.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cmbStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbStatus.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(140)))), ((int)(((byte)(248)))));
            this.cmbStatus.ItemHeight = 28;
            this.cmbStatus.Items.AddRange(new object[] {
            "Yeni",
            "Beklemede",
            "Tamamlandı"});
            this.cmbStatus.Location = new System.Drawing.Point(0, 129);
            this.cmbStatus.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(316, 34);
            this.cmbStatus.TabIndex = 4;
            // 
            // lblReceiver
            // 
            this.lblReceiver.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReceiver.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblReceiver.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblReceiver.Location = new System.Drawing.Point(0, 165);
            this.lblReceiver.Margin = new System.Windows.Forms.Padding(0);
            this.lblReceiver.Name = "lblReceiver";
            this.lblReceiver.Size = new System.Drawing.Size(316, 22);
            this.lblReceiver.TabIndex = 5;
            this.lblReceiver.Text = "Alıcı Kullanıcı";
            this.lblReceiver.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // cmbReceiverUser
            // 
            this.cmbReceiverUser.BackColor = System.Drawing.Color.Transparent;
            this.cmbReceiverUser.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.cmbReceiverUser.BorderRadius = 6;
            this.cmbReceiverUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbReceiverUser.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbReceiverUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReceiverUser.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.cmbReceiverUser.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.cmbReceiverUser.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cmbReceiverUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbReceiverUser.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(140)))), ((int)(((byte)(248)))));
            this.cmbReceiverUser.ItemHeight = 28;
            this.cmbReceiverUser.Location = new System.Drawing.Point(0, 189);
            this.cmbReceiverUser.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.cmbReceiverUser.Name = "cmbReceiverUser";
            this.cmbReceiverUser.Size = new System.Drawing.Size(316, 34);
            this.cmbReceiverUser.TabIndex = 6;
            // 
            // lblContent
            // 
            this.lblContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContent.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblContent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblContent.Location = new System.Drawing.Point(0, 225);
            this.lblContent.Margin = new System.Windows.Forms.Padding(0);
            this.lblContent.Name = "lblContent";
            this.lblContent.Size = new System.Drawing.Size(316, 22);
            this.lblContent.TabIndex = 7;
            this.lblContent.Text = "Not İçeriği";
            this.lblContent.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtContent
            // 
            this.txtContent.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtContent.BorderRadius = 6;
            this.txtContent.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtContent.DefaultText = "";
            this.txtContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtContent.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.txtContent.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.txtContent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtContent.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(140)))), ((int)(((byte)(248)))));
            this.txtContent.Location = new System.Drawing.Point(0, 249);
            this.txtContent.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.txtContent.Multiline = true;
            this.txtContent.Name = "txtContent";
            this.txtContent.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtContent.PlaceholderText = "Not içeriğini buraya giriniz...";
            this.txtContent.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtContent.SelectedText = "";
            this.txtContent.Size = new System.Drawing.Size(316, 146);
            this.txtContent.TabIndex = 8;
            // 
            // tlpFileSelect
            // 
            this.tlpFileSelect.ColumnCount = 2;
            this.tlpFileSelect.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 75F));
            this.tlpFileSelect.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpFileSelect.Controls.Add(this.pnlFileDropZone, 0, 0);
            this.tlpFileSelect.Controls.Add(this.btnDownloadFile, 1, 0);
            this.tlpFileSelect.Controls.Add(this.pnlFileChip, 0, 1);
            this.tlpFileSelect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFileSelect.Location = new System.Drawing.Point(0, 399);
            this.tlpFileSelect.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.tlpFileSelect.Name = "tlpFileSelect";
            this.tlpFileSelect.RowCount = 2;
            this.tlpFileSelect.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tlpFileSelect.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpFileSelect.Size = new System.Drawing.Size(316, 101);
            this.tlpFileSelect.TabIndex = 9;
            // 
            // pnlFileDropZone
            // 
            this.pnlFileDropZone.AllowDrop = true;
            this.pnlFileDropZone.BackColor = System.Drawing.Color.Transparent;
            this.pnlFileDropZone.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.pnlFileDropZone.BorderRadius = 6;
            this.pnlFileDropZone.BorderStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            this.pnlFileDropZone.BorderThickness = 1;
            this.pnlFileDropZone.Controls.Add(this.lblDropFileText);
            this.pnlFileDropZone.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlFileDropZone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFileDropZone.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            this.pnlFileDropZone.Location = new System.Drawing.Point(0, 0);
            this.pnlFileDropZone.Margin = new System.Windows.Forms.Padding(0, 0, 2, 0);
            this.pnlFileDropZone.Name = "pnlFileDropZone";
            this.pnlFileDropZone.Size = new System.Drawing.Size(235, 55);
            this.pnlFileDropZone.TabIndex = 0;
            this.pnlFileDropZone.DragDrop += new System.Windows.Forms.DragEventHandler(this.pnlFileDropZone_DragDrop);
            this.pnlFileDropZone.DragEnter += new System.Windows.Forms.DragEventHandler(this.pnlFileDropZone_DragEnter);
            // 
            // lblDropFileText
            // 
            this.lblDropFileText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDropFileText.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.lblDropFileText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.lblDropFileText.Location = new System.Drawing.Point(0, 0);
            this.lblDropFileText.Name = "lblDropFileText";
            this.lblDropFileText.Size = new System.Drawing.Size(235, 55);
            this.lblDropFileText.TabIndex = 0;
            this.lblDropFileText.Text = "📁 Dosyayı Sürükleyin\r\nveya Tıklayın";
            this.lblDropFileText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDropFileText.Click += new System.EventHandler(this.lblDropFileText_Click);
            // 
            // btnDownloadFile
            // 
            this.btnDownloadFile.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnDownloadFile.BorderRadius = 6;
            this.btnDownloadFile.BorderThickness = 1;
            this.btnDownloadFile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDownloadFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDownloadFile.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.btnDownloadFile.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnDownloadFile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnDownloadFile.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnDownloadFile.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnDownloadFile.Location = new System.Drawing.Point(239, 0);
            this.btnDownloadFile.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.btnDownloadFile.Name = "btnDownloadFile";
            this.btnDownloadFile.Size = new System.Drawing.Size(77, 55);
            this.btnDownloadFile.TabIndex = 1;
            this.btnDownloadFile.Text = "📥 Aç";
            this.btnDownloadFile.Click += new System.EventHandler(this.btnDownloadFile_Click);
            // 
            // pnlFileChip
            // 
            this.pnlFileChip.BackColor = System.Drawing.Color.Transparent;
            this.pnlFileChip.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.pnlFileChip.BorderRadius = 6;
            this.pnlFileChip.BorderThickness = 1;
            this.tlpFileSelect.SetColumnSpan(this.pnlFileChip, 2);
            this.pnlFileChip.Controls.Add(this.btnRemoveFileChip);
            this.pnlFileChip.Controls.Add(this.lblChipFileName);
            this.pnlFileChip.Controls.Add(this.lblChipIcon);
            this.pnlFileChip.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFileChip.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlFileChip.Location = new System.Drawing.Point(0, 59);
            this.pnlFileChip.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.pnlFileChip.Name = "pnlFileChip";
            this.pnlFileChip.Padding = new System.Windows.Forms.Padding(4);
            this.pnlFileChip.Size = new System.Drawing.Size(316, 42);
            this.pnlFileChip.TabIndex = 2;
            // 
            // btnRemoveFileChip
            // 
            this.btnRemoveFileChip.BorderRadius = 4;
            this.btnRemoveFileChip.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveFileChip.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnRemoveFileChip.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.btnRemoveFileChip.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnRemoveFileChip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnRemoveFileChip.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnRemoveFileChip.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnRemoveFileChip.Location = new System.Drawing.Point(284, 4);
            this.btnRemoveFileChip.Name = "btnRemoveFileChip";
            this.btnRemoveFileChip.Size = new System.Drawing.Size(28, 34);
            this.btnRemoveFileChip.TabIndex = 2;
            this.btnRemoveFileChip.Text = "✕";
            this.btnRemoveFileChip.Click += new System.EventHandler(this.btnRemoveFileChip_Click);
            // 
            // lblChipFileName
            // 
            this.lblChipFileName.BackColor = System.Drawing.Color.Transparent;
            this.lblChipFileName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChipFileName.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblChipFileName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblChipFileName.Location = new System.Drawing.Point(30, 4);
            this.lblChipFileName.Name = "lblChipFileName";
            this.lblChipFileName.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.lblChipFileName.Size = new System.Drawing.Size(282, 34);
            this.lblChipFileName.TabIndex = 1;
            this.lblChipFileName.Text = "Ekli dosya yok";
            this.lblChipFileName.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblChipIcon
            // 
            this.lblChipIcon.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblChipIcon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblChipIcon.Location = new System.Drawing.Point(4, 4);
            this.lblChipIcon.Name = "lblChipIcon";
            this.lblChipIcon.Size = new System.Drawing.Size(26, 34);
            this.lblChipIcon.TabIndex = 0;
            this.lblChipIcon.Text = "📄";
            this.lblChipIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tlpImageSelect
            // 
            this.tlpImageSelect.ColumnCount = 2;
            this.tlpImageSelect.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpImageSelect.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpImageSelect.Controls.Add(this.btnSelectImage, 0, 0);
            this.tlpImageSelect.Controls.Add(this.lblImagePath, 1, 0);
            this.tlpImageSelect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpImageSelect.Location = new System.Drawing.Point(0, 504);
            this.tlpImageSelect.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.tlpImageSelect.Name = "tlpImageSelect";
            this.tlpImageSelect.RowCount = 1;
            this.tlpImageSelect.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpImageSelect.Size = new System.Drawing.Size(316, 34);
            this.tlpImageSelect.TabIndex = 10;
            // 
            // btnSelectImage
            // 
            this.btnSelectImage.BorderRadius = 6;
            this.btnSelectImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSelectImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSelectImage.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.btnSelectImage.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnSelectImage.ForeColor = System.Drawing.Color.White;
            this.btnSelectImage.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnSelectImage.Location = new System.Drawing.Point(0, 1);
            this.btnSelectImage.Margin = new System.Windows.Forms.Padding(0, 1, 2, 1);
            this.btnSelectImage.Name = "btnSelectImage";
            this.btnSelectImage.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(56)))), ((int)(((byte)(202)))));
            this.btnSelectImage.Size = new System.Drawing.Size(130, 32);
            this.btnSelectImage.TabIndex = 0;
            this.btnSelectImage.Text = "📷 Görsel Yükle";
            this.btnSelectImage.Click += new System.EventHandler(this.btnSelectImage_Click);
            // 
            // lblImagePath
            // 
            this.lblImagePath.AutoSize = true;
            this.lblImagePath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblImagePath.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblImagePath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblImagePath.Location = new System.Drawing.Point(134, 0);
            this.lblImagePath.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.lblImagePath.Name = "lblImagePath";
            this.lblImagePath.Size = new System.Drawing.Size(182, 34);
            this.lblImagePath.TabIndex = 1;
            this.lblImagePath.Text = "Henüz görsel seçilmedi";
            this.lblImagePath.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpMiniPreviews
            // 
            this.flpMiniPreviews.AutoScroll = true;
            this.flpMiniPreviews.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.flpMiniPreviews.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpMiniPreviews.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMiniPreviews.Location = new System.Drawing.Point(0, 542);
            this.flpMiniPreviews.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.flpMiniPreviews.Name = "flpMiniPreviews";
            this.flpMiniPreviews.Padding = new System.Windows.Forms.Padding(4);
            this.flpMiniPreviews.Size = new System.Drawing.Size(316, 216);
            this.flpMiniPreviews.TabIndex = 11;
            // 
            // pnlActionButtonsContainer
            // 
            this.pnlActionButtonsContainer.Controls.Add(this.tlpActionButtons);
            this.pnlActionButtonsContainer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlActionButtonsContainer.Location = new System.Drawing.Point(0, 804);
            this.pnlActionButtonsContainer.Margin = new System.Windows.Forms.Padding(0);
            this.pnlActionButtonsContainer.Name = "pnlActionButtonsContainer";
            this.pnlActionButtonsContainer.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.pnlActionButtonsContainer.Size = new System.Drawing.Size(316, 95);
            this.pnlActionButtonsContainer.TabIndex = 1;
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
            this.tlpActionButtons.Location = new System.Drawing.Point(0, 4);
            this.tlpActionButtons.Margin = new System.Windows.Forms.Padding(0);
            this.tlpActionButtons.Name = "tlpActionButtons";
            this.tlpActionButtons.RowCount = 2;
            this.tlpActionButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpActionButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpActionButtons.Size = new System.Drawing.Size(316, 91);
            this.tlpActionButtons.TabIndex = 0;
            // 
            // btnSave
            // 
            this.btnSave.BorderRadius = 6;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnSave.Location = new System.Drawing.Point(0, 2);
            this.btnSave.Margin = new System.Windows.Forms.Padding(0, 2, 2, 2);
            this.btnSave.Name = "btnSave";
            this.btnSave.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.btnSave.Size = new System.Drawing.Size(156, 41);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "+ Kaydet";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BorderRadius = 6;
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnUpdate.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnUpdate.Location = new System.Drawing.Point(160, 2);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(56)))), ((int)(((byte)(202)))));
            this.btnUpdate.Size = new System.Drawing.Size(156, 41);
            this.btnUpdate.TabIndex = 1;
            this.btnUpdate.Text = "✏️ Güncelle";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BorderRadius = 6;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDelete.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnDelete.Location = new System.Drawing.Point(0, 47);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(0, 2, 2, 0);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnDelete.Size = new System.Drawing.Size(156, 44);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "🗑 Sil";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.BorderRadius = 6;
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnClear.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnClear.Location = new System.Drawing.Point(160, 47);
            this.btnClear.Margin = new System.Windows.Forms.Padding(2, 2, 0, 0);
            this.btnClear.Name = "btnClear";
            this.btnClear.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnClear.Size = new System.Drawing.Size(156, 44);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "🧹 Temizle";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // tlpRightLayout
            // 
            this.tlpRightLayout.ColumnCount = 1;
            this.tlpRightLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRightLayout.Controls.Add(this.pnlRightTop, 0, 0);
            this.tlpRightLayout.Controls.Add(this.pnlRightBottom, 0, 1);
            this.tlpRightLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRightLayout.Location = new System.Drawing.Point(340, 0);
            this.tlpRightLayout.Margin = new System.Windows.Forms.Padding(0);
            this.tlpRightLayout.Name = "tlpRightLayout";
            this.tlpRightLayout.RowCount = 2;
            this.tlpRightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tlpRightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlpRightLayout.Size = new System.Drawing.Size(1260, 923);
            this.tlpRightLayout.TabIndex = 1;
            // 
            // pnlRightTop
            // 
            this.pnlRightTop.Controls.Add(this.dgvNotes);
            this.pnlRightTop.Controls.Add(this.pnlSearchAndExport);
            this.pnlRightTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightTop.Location = new System.Drawing.Point(10, 10);
            this.pnlRightTop.Margin = new System.Windows.Forms.Padding(10, 10, 10, 5);
            this.pnlRightTop.Name = "pnlRightTop";
            this.pnlRightTop.Size = new System.Drawing.Size(1240, 584);
            this.pnlRightTop.TabIndex = 0;
            // 
            // dgvNotes
            // 
            this.dgvNotes.AllowUserToAddRows = false;
            this.dgvNotes.AllowUserToResizeColumns = false;
            this.dgvNotes.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvNotes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(28)))), ((int)(((byte)(46)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(28)))), ((int)(((byte)(46)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvNotes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvNotes.ColumnHeadersHeight = 38;
            this.dgvNotes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(231)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvNotes.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNotes.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvNotes.Location = new System.Drawing.Point(0, 50);
            this.dgvNotes.Name = "dgvNotes";
            this.dgvNotes.ReadOnly = true;
            this.dgvNotes.RowHeadersVisible = false;
            this.dgvNotes.RowHeadersWidth = 51;
            this.dgvNotes.RowTemplate.Height = 32;
            this.dgvNotes.Size = new System.Drawing.Size(1240, 534);
            this.dgvNotes.TabIndex = 1;
            this.dgvNotes.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dgvNotes.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvNotes.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvNotes.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(28)))), ((int)(((byte)(46)))));
            this.dgvNotes.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgvNotes.ThemeStyle.HeaderStyle.Height = 38;
            this.dgvNotes.ThemeStyle.ReadOnly = true;
            this.dgvNotes.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvNotes.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.dgvNotes.ThemeStyle.RowsStyle.Height = 32;
            this.dgvNotes.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(231)))), ((int)(((byte)(255)))));
            this.dgvNotes.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvNotes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNotes_CellClick);
            // 
            // pnlSearchAndExport
            // 
            this.pnlSearchAndExport.Controls.Add(this.tblSearchAndExport);
            this.pnlSearchAndExport.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearchAndExport.Location = new System.Drawing.Point(0, 0);
            this.pnlSearchAndExport.Name = "pnlSearchAndExport";
            this.pnlSearchAndExport.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.pnlSearchAndExport.Size = new System.Drawing.Size(1240, 50);
            this.pnlSearchAndExport.TabIndex = 0;
            // 
            // tblSearchAndExport
            // 
            this.tblSearchAndExport.ColumnCount = 7;
            this.tblSearchAndExport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tblSearchAndExport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblSearchAndExport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblSearchAndExport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 7.5F));
            this.tblSearchAndExport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 7.5F));
            this.tblSearchAndExport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 7.5F));
            this.tblSearchAndExport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 7.5F));
            this.tblSearchAndExport.Controls.Add(this.txtSearch, 0, 0);
            this.tblSearchAndExport.Controls.Add(this.cmbFilterStatus, 1, 0);
            this.tblSearchAndExport.Controls.Add(this.cmbFilterUser, 2, 0);
            this.tblSearchAndExport.Controls.Add(this.btnFilter, 3, 0);
            this.tblSearchAndExport.Controls.Add(this.btnClearFilter, 4, 0);
            this.tblSearchAndExport.Controls.Add(this.btnExportExcel, 5, 0);
            this.tblSearchAndExport.Controls.Add(this.btnExportPdf, 6, 0);
            this.tblSearchAndExport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblSearchAndExport.Location = new System.Drawing.Point(0, 0);
            this.tblSearchAndExport.Margin = new System.Windows.Forms.Padding(0);
            this.tblSearchAndExport.Name = "tblSearchAndExport";
            this.tblSearchAndExport.RowCount = 1;
            this.tblSearchAndExport.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblSearchAndExport.Size = new System.Drawing.Size(1240, 42);
            this.tblSearchAndExport.TabIndex = 0;
            // 
            // txtSearch
            // 
            this.txtSearch.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtSearch.BorderRadius = 6;
            this.txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearch.DefaultText = "";
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtSearch.Location = new System.Drawing.Point(0, 1);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 1, 3, 1);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtSearch.PlaceholderText = "🔍 Ara...";
            this.txtSearch.SelectedText = "";
            this.txtSearch.Size = new System.Drawing.Size(369, 40);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // cmbFilterStatus
            // 
            this.cmbFilterStatus.BackColor = System.Drawing.Color.Transparent;
            this.cmbFilterStatus.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.cmbFilterStatus.BorderRadius = 6;
            this.cmbFilterStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbFilterStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterStatus.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.cmbFilterStatus.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.cmbFilterStatus.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.cmbFilterStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbFilterStatus.ItemHeight = 30;
            this.cmbFilterStatus.Items.AddRange(new object[] {
            "Tüm Durumlar",
            "Yeni",
            "Beklemede",
            "Tamamlandı"});
            this.cmbFilterStatus.Location = new System.Drawing.Point(372, 1);
            this.cmbFilterStatus.Margin = new System.Windows.Forms.Padding(0, 1, 3, 1);
            this.cmbFilterStatus.Name = "cmbFilterStatus";
            this.cmbFilterStatus.Size = new System.Drawing.Size(245, 36);
            this.cmbFilterStatus.StartIndex = 0;
            this.cmbFilterStatus.TabIndex = 1;
            // 
            // cmbFilterUser
            // 
            this.cmbFilterUser.BackColor = System.Drawing.Color.Transparent;
            this.cmbFilterUser.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.cmbFilterUser.BorderRadius = 6;
            this.cmbFilterUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbFilterUser.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbFilterUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterUser.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.cmbFilterUser.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.cmbFilterUser.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.cmbFilterUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbFilterUser.ItemHeight = 30;
            this.cmbFilterUser.Location = new System.Drawing.Point(620, 1);
            this.cmbFilterUser.Margin = new System.Windows.Forms.Padding(0, 1, 3, 1);
            this.cmbFilterUser.Name = "cmbFilterUser";
            this.cmbFilterUser.Size = new System.Drawing.Size(245, 36);
            this.cmbFilterUser.TabIndex = 2;
            // 
            // btnFilter
            // 
            this.btnFilter.BorderRadius = 6;
            this.btnFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFilter.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnFilter.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnFilter.ForeColor = System.Drawing.Color.White;
            this.btnFilter.Location = new System.Drawing.Point(868, 1);
            this.btnFilter.Margin = new System.Windows.Forms.Padding(0, 1, 3, 1);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(90, 40);
            this.btnFilter.TabIndex = 3;
            this.btnFilter.Text = "Filtrele";
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // btnClearFilter
            // 
            this.btnClearFilter.BorderRadius = 6;
            this.btnClearFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnClearFilter.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnClearFilter.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnClearFilter.ForeColor = System.Drawing.Color.White;
            this.btnClearFilter.Location = new System.Drawing.Point(961, 1);
            this.btnClearFilter.Margin = new System.Windows.Forms.Padding(0, 1, 3, 1);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(90, 40);
            this.btnClearFilter.TabIndex = 4;
            this.btnClearFilter.Text = "Temizle";
            this.btnClearFilter.Click += new System.EventHandler(this.btnClearFilter_Click);
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.BorderRadius = 6;
            this.btnExportExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportExcel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnExportExcel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnExportExcel.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnExportExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportExcel.Location = new System.Drawing.Point(1054, 1);
            this.btnExportExcel.Margin = new System.Windows.Forms.Padding(0, 1, 3, 1);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(90, 40);
            this.btnExportExcel.TabIndex = 5;
            this.btnExportExcel.Text = "Excel ";
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // btnExportPdf
            // 
            this.btnExportPdf.BorderRadius = 6;
            this.btnExportPdf.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportPdf.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnExportPdf.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnExportPdf.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnExportPdf.ForeColor = System.Drawing.Color.White;
            this.btnExportPdf.Location = new System.Drawing.Point(1147, 1);
            this.btnExportPdf.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnExportPdf.Name = "btnExportPdf";
            this.btnExportPdf.Size = new System.Drawing.Size(93, 40);
            this.btnExportPdf.TabIndex = 6;
            this.btnExportPdf.Text = "PDF ";
            this.btnExportPdf.Click += new System.EventHandler(this.btnExportPdf_Click);
            // 
            // pnlRightBottom
            // 
            this.pnlRightBottom.Controls.Add(this.gbDetailPanel);
            this.pnlRightBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightBottom.Location = new System.Drawing.Point(10, 604);
            this.pnlRightBottom.Margin = new System.Windows.Forms.Padding(10, 5, 10, 10);
            this.pnlRightBottom.Name = "pnlRightBottom";
            this.pnlRightBottom.Padding = new System.Windows.Forms.Padding(2);
            this.pnlRightBottom.Size = new System.Drawing.Size(1240, 309);
            this.pnlRightBottom.TabIndex = 1;
            // 
            // gbDetailPanel
            // 
            this.gbDetailPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.gbDetailPanel.BorderRadius = 8;
            this.gbDetailPanel.Controls.Add(this.tlpBottomDetails);
            this.gbDetailPanel.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(28)))), ((int)(((byte)(46)))));
            this.gbDetailPanel.CustomBorderThickness = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.gbDetailPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbDetailPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.gbDetailPanel.ForeColor = System.Drawing.Color.White;
            this.gbDetailPanel.Location = new System.Drawing.Point(2, 2);
            this.gbDetailPanel.Name = "gbDetailPanel";
            this.gbDetailPanel.Padding = new System.Windows.Forms.Padding(6);
            this.gbDetailPanel.Size = new System.Drawing.Size(1236, 305);
            this.gbDetailPanel.TabIndex = 0;
            this.gbDetailPanel.Text = " Not Detay Paneli";
            this.gbDetailPanel.TextOffset = new System.Drawing.Point(0, -4);
            // 
            // tlpBottomDetails
            // 
            this.tlpBottomDetails.BackColor = System.Drawing.Color.White;
            this.tlpBottomDetails.ColumnCount = 2;
            this.tlpBottomDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 72F));
            this.tlpBottomDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.tlpBottomDetails.Controls.Add(this.tlpRightTextAndGallery, 0, 0);
            this.tlpBottomDetails.Controls.Add(this.pbDetailMainPreview, 1, 0);
            this.tlpBottomDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBottomDetails.Location = new System.Drawing.Point(6, 38);
            this.tlpBottomDetails.Margin = new System.Windows.Forms.Padding(0);
            this.tlpBottomDetails.Name = "tlpBottomDetails";
            this.tlpBottomDetails.RowCount = 1;
            this.tlpBottomDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBottomDetails.Size = new System.Drawing.Size(1224, 261);
            this.tlpBottomDetails.TabIndex = 0;
            // 
            // tlpRightTextAndGallery
            // 
            this.tlpRightTextAndGallery.ColumnCount = 1;
            this.tlpRightTextAndGallery.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRightTextAndGallery.Controls.Add(this.txtDetailDescription, 0, 0);
            this.tlpRightTextAndGallery.Controls.Add(this.pnlGallery, 0, 1);
            this.tlpRightTextAndGallery.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRightTextAndGallery.Location = new System.Drawing.Point(0, 0);
            this.tlpRightTextAndGallery.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.tlpRightTextAndGallery.Name = "tlpRightTextAndGallery";
            this.tlpRightTextAndGallery.RowCount = 2;
            this.tlpRightTextAndGallery.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tlpRightTextAndGallery.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tlpRightTextAndGallery.Size = new System.Drawing.Size(873, 261);
            this.tlpRightTextAndGallery.TabIndex = 0;
            // 
            // txtDetailDescription
            // 
            this.txtDetailDescription.BackColor = System.Drawing.Color.Transparent;
            this.txtDetailDescription.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.txtDetailDescription.BorderRadius = 6;
            this.txtDetailDescription.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDetailDescription.DefaultText = "";
            this.txtDetailDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDetailDescription.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtDetailDescription.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.txtDetailDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDetailDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtDetailDescription.Location = new System.Drawing.Point(0, 0);
            this.txtDetailDescription.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.txtDetailDescription.Multiline = true;
            this.txtDetailDescription.Name = "txtDetailDescription";
            this.txtDetailDescription.PlaceholderText = "";
            this.txtDetailDescription.ReadOnly = true;
            this.txtDetailDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDetailDescription.SelectedText = "";
            this.txtDetailDescription.Size = new System.Drawing.Size(873, 178);
            this.txtDetailDescription.TabIndex = 0;
            // 
            // pnlGallery
            // 
            this.pnlGallery.AutoScroll = true;
            this.pnlGallery.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlGallery.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlGallery.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGallery.Location = new System.Drawing.Point(0, 186);
            this.pnlGallery.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.pnlGallery.Name = "pnlGallery";
            this.pnlGallery.Padding = new System.Windows.Forms.Padding(4);
            this.pnlGallery.Size = new System.Drawing.Size(873, 75);
            this.pnlGallery.TabIndex = 1;
            // 
            // pbDetailMainPreview
            // 
            this.pbDetailMainPreview.BorderRadius = 6;
            this.pbDetailMainPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbDetailMainPreview.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pbDetailMainPreview.ImageRotate = 0F;
            this.pbDetailMainPreview.Location = new System.Drawing.Point(881, 0);
            this.pbDetailMainPreview.Margin = new System.Windows.Forms.Padding(0);
            this.pbDetailMainPreview.Name = "pbDetailMainPreview";
            this.pbDetailMainPreview.Size = new System.Drawing.Size(343, 261);
            this.pbDetailMainPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbDetailMainPreview.TabIndex = 1;
            this.pbDetailMainPreview.TabStop = false;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // NotesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1600, 923);
            this.Controls.Add(this.tlpMainLayout);
            this.Name = "NotesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Not Yönetim Paneli";
            this.Load += new System.EventHandler(this.NotesForm_Load);
            this.tlpMainLayout.ResumeLayout(false);
            this.pnlLeftContainer.ResumeLayout(false);
            this.pnlLeftOuterLayout.ResumeLayout(false);
            this.pnlLeftScrollableContainer.ResumeLayout(false);
            this.pnlLeftScrollableContainer.PerformLayout();
            this.tlpLeftFormFields.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).EndInit();
            this.tlpFileSelect.ResumeLayout(false);
            this.pnlFileDropZone.ResumeLayout(false);
            this.pnlFileChip.ResumeLayout(false);
            this.pnlFileChip.PerformLayout();
            this.tlpImageSelect.ResumeLayout(false);
            this.tlpImageSelect.PerformLayout();
            this.pnlActionButtonsContainer.ResumeLayout(false);
            this.tlpActionButtons.ResumeLayout(false);
            this.tlpRightLayout.ResumeLayout(false);
            this.pnlRightTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotes)).EndInit();
            this.pnlSearchAndExport.ResumeLayout(false);
            this.tblSearchAndExport.ResumeLayout(false);
            this.pnlRightBottom.ResumeLayout(false);
            this.gbDetailPanel.ResumeLayout(false);
            this.tlpBottomDetails.ResumeLayout(false);
            this.tlpRightTextAndGallery.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbDetailMainPreview)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpMainLayout;
        private Guna.UI2.WinForms.Guna2Panel pnlLeftContainer;
        private System.Windows.Forms.Panel pnlLeftOuterLayout;
        private System.Windows.Forms.Panel pnlLeftScrollableContainer;
        private System.Windows.Forms.TableLayoutPanel tlpLeftFormFields;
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
        private System.Windows.Forms.TableLayoutPanel tlpFileSelect;
        private Guna.UI2.WinForms.Guna2Panel pnlFileDropZone;
        private System.Windows.Forms.Label lblDropFileText;
        private Guna.UI2.WinForms.Guna2Button btnDownloadFile;
        private Guna.UI2.WinForms.Guna2Panel pnlFileChip;
        private Guna.UI2.WinForms.Guna2Button btnRemoveFileChip;
        private System.Windows.Forms.Label lblChipIcon;
        private System.Windows.Forms.TableLayoutPanel tlpImageSelect;
        private Guna.UI2.WinForms.Guna2Button btnSelectImage;
        private System.Windows.Forms.Label lblImagePath;
        private System.Windows.Forms.FlowLayoutPanel flpMiniPreviews;
        private Guna.UI2.WinForms.Guna2Panel pnlActionButtonsContainer;
        private System.Windows.Forms.TableLayoutPanel tlpActionButtons;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private Guna.UI2.WinForms.Guna2Button btnUpdate;
        private Guna.UI2.WinForms.Guna2Button btnDelete;
        private Guna.UI2.WinForms.Guna2Button btnClear;
        private System.Windows.Forms.TableLayoutPanel tlpRightLayout;
        private Guna.UI2.WinForms.Guna2Panel pnlRightTop;
        private Guna.UI2.WinForms.Guna2DataGridView dgvNotes;
        private Guna.UI2.WinForms.Guna2Panel pnlSearchAndExport;
        private System.Windows.Forms.TableLayoutPanel tblSearchAndExport;
        private Guna.UI2.WinForms.Guna2TextBox txtSearch;
        private Guna.UI2.WinForms.Guna2ComboBox cmbFilterStatus;
        private Guna.UI2.WinForms.Guna2ComboBox cmbFilterUser;
        private Guna.UI2.WinForms.Guna2Button btnFilter;
        private Guna.UI2.WinForms.Guna2Button btnClearFilter;
        private Guna.UI2.WinForms.Guna2Button btnExportExcel;
        private Guna.UI2.WinForms.Guna2Button btnExportPdf;
        private Guna.UI2.WinForms.Guna2Panel pnlRightBottom;
        private Guna.UI2.WinForms.Guna2GroupBox gbDetailPanel;
        private System.Windows.Forms.TableLayoutPanel tlpBottomDetails;
        private System.Windows.Forms.TableLayoutPanel tlpRightTextAndGallery;
        private Guna.UI2.WinForms.Guna2TextBox txtDetailDescription;
        private System.Windows.Forms.FlowLayoutPanel pnlGallery;
        private Guna.UI2.WinForms.Guna2PictureBox pbDetailMainPreview;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblChipFileName;
    }
}