namespace OnTrack.Forms
{
    partial class FeedbacksForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FeedbacksForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tlpMainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.pnlLeftContainer = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlLeftOuterLayout = new System.Windows.Forms.Panel();
            this.pnlLeftScrollableContainer = new System.Windows.Forms.Panel();
            this.tlpLeftFormFields = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtTitle = new Guna.UI2.WinForms.Guna2TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbType = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbAssignTo = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtDescription = new Guna.UI2.WinForms.Guna2TextBox();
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
            this.pnlLeftBottom = new System.Windows.Forms.Panel();
            this.tlpActionButtons = new System.Windows.Forms.TableLayoutPanel();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.btnUpdate = new Guna.UI2.WinForms.Guna2Button();
            this.btnDelete = new Guna.UI2.WinForms.Guna2Button();
            this.btnClear = new Guna.UI2.WinForms.Guna2Button();
            this.pnlLeftHeader = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.guna2CirclePictureBox1 = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.tlpRightLayout = new System.Windows.Forms.TableLayoutPanel();
            this.pnlRightTop = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvFeedbacks = new Guna.UI2.WinForms.Guna2DataGridView();
            this.pnlSearchAndExport = new Guna.UI2.WinForms.Guna2Panel();
            this.tblSearchAndExport = new System.Windows.Forms.TableLayoutPanel();
            this.txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.cmbFilterType = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbFilterStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnFilter = new Guna.UI2.WinForms.Guna2Button();
            this.btnClearFilter = new Guna.UI2.WinForms.Guna2Button();
            this.btnExportExcel = new Guna.UI2.WinForms.Guna2Button();
            this.btnExportPdf = new Guna.UI2.WinForms.Guna2Button();
            this.pnlRightBottom = new Guna.UI2.WinForms.Guna2Panel();
            this.gbDetailPanel = new Guna.UI2.WinForms.Guna2GroupBox();
            this.tlpBottomDetails = new System.Windows.Forms.TableLayoutPanel();
            this.txtDetailDescription = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnlGallery = new System.Windows.Forms.Panel();
            this.pbPreview = new Guna.UI2.WinForms.Guna2PictureBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.tlpMainLayout.SuspendLayout();
            this.pnlLeftContainer.SuspendLayout();
            this.pnlLeftOuterLayout.SuspendLayout();
            this.pnlLeftScrollableContainer.SuspendLayout();
            this.tlpLeftFormFields.SuspendLayout();
            this.tlpFileSelect.SuspendLayout();
            this.pnlFileDropZone.SuspendLayout();
            this.pnlFileChip.SuspendLayout();
            this.tlpImageSelect.SuspendLayout();
            this.pnlLeftBottom.SuspendLayout();
            this.tlpActionButtons.SuspendLayout();
            this.pnlLeftHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).BeginInit();
            this.tlpRightLayout.SuspendLayout();
            this.pnlRightTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFeedbacks)).BeginInit();
            this.pnlSearchAndExport.SuspendLayout();
            this.tblSearchAndExport.SuspendLayout();
            this.pnlRightBottom.SuspendLayout();
            this.gbDetailPanel.SuspendLayout();
            this.tlpBottomDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbPreview)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpMainLayout
            // 
            this.tlpMainLayout.ColumnCount = 2;
            this.tlpMainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 350F));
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
            this.pnlLeftContainer.Size = new System.Drawing.Size(350, 923);
            this.pnlLeftContainer.TabIndex = 0;
            // 
            // pnlLeftOuterLayout
            // 
            this.pnlLeftOuterLayout.Controls.Add(this.pnlLeftScrollableContainer);
            this.pnlLeftOuterLayout.Controls.Add(this.pnlLeftBottom);
            this.pnlLeftOuterLayout.Controls.Add(this.pnlLeftHeader);
            this.pnlLeftOuterLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeftOuterLayout.Location = new System.Drawing.Point(12, 12);
            this.pnlLeftOuterLayout.Margin = new System.Windows.Forms.Padding(0);
            this.pnlLeftOuterLayout.Name = "pnlLeftOuterLayout";
            this.pnlLeftOuterLayout.Size = new System.Drawing.Size(326, 899);
            this.pnlLeftOuterLayout.TabIndex = 0;
            // 
            // pnlLeftScrollableContainer
            // 
            this.pnlLeftScrollableContainer.AutoScroll = true;
            this.pnlLeftScrollableContainer.Controls.Add(this.tlpLeftFormFields);
            this.pnlLeftScrollableContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeftScrollableContainer.Location = new System.Drawing.Point(0, 45);
            this.pnlLeftScrollableContainer.Name = "pnlLeftScrollableContainer";
            this.pnlLeftScrollableContainer.Padding = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.pnlLeftScrollableContainer.Size = new System.Drawing.Size(326, 759);
            this.pnlLeftScrollableContainer.TabIndex = 1;
            // 
            // tlpLeftFormFields
            // 
            this.tlpLeftFormFields.AutoSize = true;
            this.tlpLeftFormFields.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpLeftFormFields.ColumnCount = 1;
            this.tlpLeftFormFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLeftFormFields.Controls.Add(this.lblTitle, 0, 0);
            this.tlpLeftFormFields.Controls.Add(this.txtTitle, 0, 1);
            this.tlpLeftFormFields.Controls.Add(this.label3, 0, 2);
            this.tlpLeftFormFields.Controls.Add(this.cmbType, 0, 3);
            this.tlpLeftFormFields.Controls.Add(this.label7, 0, 4);
            this.tlpLeftFormFields.Controls.Add(this.cmbStatus, 0, 5);
            this.tlpLeftFormFields.Controls.Add(this.label8, 0, 6);
            this.tlpLeftFormFields.Controls.Add(this.cmbAssignTo, 0, 7);
            this.tlpLeftFormFields.Controls.Add(this.label4, 0, 8);
            this.tlpLeftFormFields.Controls.Add(this.txtDescription, 0, 9);
            this.tlpLeftFormFields.Controls.Add(this.tlpFileSelect, 0, 10);
            this.tlpLeftFormFields.Controls.Add(this.tlpImageSelect, 0, 11);
            this.tlpLeftFormFields.Controls.Add(this.flpMiniPreviews, 0, 12);
            this.tlpLeftFormFields.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpLeftFormFields.Location = new System.Drawing.Point(0, 0);
            this.tlpLeftFormFields.Margin = new System.Windows.Forms.Padding(0);
            this.tlpLeftFormFields.Name = "tlpLeftFormFields";
            this.tlpLeftFormFields.RowCount = 13;
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 105F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpLeftFormFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tlpLeftFormFields.Size = new System.Drawing.Size(322, 715);
            this.tlpLeftFormFields.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(322, 22);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Geri Bildirim Başlığı";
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
            this.txtTitle.Location = new System.Drawing.Point(0, 23);
            this.txtTitle.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtTitle.PlaceholderText = "Başlık Giriniz...";
            this.txtTitle.SelectedText = "";
            this.txtTitle.Size = new System.Drawing.Size(322, 36);
            this.txtTitle.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.label3.Location = new System.Drawing.Point(0, 60);
            this.label3.Margin = new System.Windows.Forms.Padding(0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(322, 22);
            this.label3.TabIndex = 2;
            this.label3.Text = "Tür Seç";
            this.label3.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // cmbType
            // 
            this.cmbType.BackColor = System.Drawing.Color.Transparent;
            this.cmbType.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.cmbType.BorderRadius = 6;
            this.cmbType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.cmbType.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.cmbType.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cmbType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbType.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(140)))), ((int)(((byte)(248)))));
            this.cmbType.ItemHeight = 28;
            this.cmbType.Items.AddRange(new object[] {
            "Bug",
            "Geliştirme",
            "Hata",
            "Diğer"});
            this.cmbType.Location = new System.Drawing.Point(0, 83);
            this.cmbType.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(322, 34);
            this.cmbType.TabIndex = 3;
            // 
            // label7
            // 
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.label7.Location = new System.Drawing.Point(0, 120);
            this.label7.Margin = new System.Windows.Forms.Padding(0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(322, 22);
            this.label7.TabIndex = 4;
            this.label7.Text = "Durumu Seç";
            this.label7.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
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
            "Devam Ediyor",
            "Tamamlandı"});
            this.cmbStatus.Location = new System.Drawing.Point(0, 143);
            this.cmbStatus.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(322, 34);
            this.cmbStatus.TabIndex = 5;
            // 
            // label8
            // 
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.label8.Location = new System.Drawing.Point(0, 180);
            this.label8.Margin = new System.Windows.Forms.Padding(0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(322, 22);
            this.label8.TabIndex = 6;
            this.label8.Text = "Alıcı Kullanıcı";
            this.label8.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // cmbAssignTo
            // 
            this.cmbAssignTo.BackColor = System.Drawing.Color.Transparent;
            this.cmbAssignTo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.cmbAssignTo.BorderRadius = 6;
            this.cmbAssignTo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbAssignTo.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbAssignTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAssignTo.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.cmbAssignTo.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.cmbAssignTo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cmbAssignTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbAssignTo.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(140)))), ((int)(((byte)(248)))));
            this.cmbAssignTo.ItemHeight = 28;
            this.cmbAssignTo.Location = new System.Drawing.Point(0, 203);
            this.cmbAssignTo.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.cmbAssignTo.Name = "cmbAssignTo";
            this.cmbAssignTo.Size = new System.Drawing.Size(322, 34);
            this.cmbAssignTo.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.label4.Location = new System.Drawing.Point(0, 240);
            this.label4.Margin = new System.Windows.Forms.Padding(0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(322, 22);
            this.label4.TabIndex = 8;
            this.label4.Text = "Açıklama";
            this.label4.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtDescription
            // 
            this.txtDescription.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtDescription.BorderRadius = 6;
            this.txtDescription.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDescription.DefaultText = "";
            this.txtDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDescription.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.txtDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtDescription.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(140)))), ((int)(((byte)(248)))));
            this.txtDescription.Location = new System.Drawing.Point(0, 263);
            this.txtDescription.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtDescription.PlaceholderText = "Açıklama detaylarını buraya giriniz...";
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.SelectedText = "";
            this.txtDescription.Size = new System.Drawing.Size(322, 108);
            this.txtDescription.TabIndex = 9;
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
            this.tlpFileSelect.Location = new System.Drawing.Point(0, 373);
            this.tlpFileSelect.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.tlpFileSelect.Name = "tlpFileSelect";
            this.tlpFileSelect.RowCount = 2;
            this.tlpFileSelect.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tlpFileSelect.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tlpFileSelect.Size = new System.Drawing.Size(322, 103);
            this.tlpFileSelect.TabIndex = 10;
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
            this.pnlFileDropZone.Size = new System.Drawing.Size(239, 55);
            this.pnlFileDropZone.TabIndex = 0;
            // 
            // lblDropFileText
            // 
            this.lblDropFileText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDropFileText.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.lblDropFileText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.lblDropFileText.Location = new System.Drawing.Point(0, 0);
            this.lblDropFileText.Name = "lblDropFileText";
            this.lblDropFileText.Size = new System.Drawing.Size(239, 55);
            this.lblDropFileText.TabIndex = 0;
            this.lblDropFileText.Text = "📁 Dosyayı Sürükleyin\r\nveya Tıklayın";
            this.lblDropFileText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDropFileText.Click += new System.EventHandler(this.btnSelectDocument_Click);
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
            this.btnDownloadFile.Location = new System.Drawing.Point(243, 0);
            this.btnDownloadFile.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.btnDownloadFile.Name = "btnDownloadFile";
            this.btnDownloadFile.Size = new System.Drawing.Size(79, 55);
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
            this.pnlFileChip.Location = new System.Drawing.Point(0, 57);
            this.pnlFileChip.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.pnlFileChip.Name = "pnlFileChip";
            this.pnlFileChip.Padding = new System.Windows.Forms.Padding(4);
            this.pnlFileChip.Size = new System.Drawing.Size(322, 46);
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
            this.btnRemoveFileChip.Location = new System.Drawing.Point(290, 4);
            this.btnRemoveFileChip.Name = "btnRemoveFileChip";
            this.btnRemoveFileChip.Size = new System.Drawing.Size(28, 38);
            this.btnRemoveFileChip.TabIndex = 2;
            this.btnRemoveFileChip.Text = "✕";
            this.btnRemoveFileChip.Click += new System.EventHandler(this.btnCancelDocument_Click);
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
            this.lblChipFileName.Size = new System.Drawing.Size(288, 38);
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
            this.lblChipIcon.Size = new System.Drawing.Size(26, 38);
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
            this.tlpImageSelect.Location = new System.Drawing.Point(0, 478);
            this.tlpImageSelect.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.tlpImageSelect.Name = "tlpImageSelect";
            this.tlpImageSelect.RowCount = 1;
            this.tlpImageSelect.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpImageSelect.Size = new System.Drawing.Size(322, 36);
            this.tlpImageSelect.TabIndex = 11;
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
            this.btnSelectImage.Size = new System.Drawing.Size(133, 34);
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
            this.lblImagePath.Location = new System.Drawing.Point(137, 0);
            this.lblImagePath.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.lblImagePath.Name = "lblImagePath";
            this.lblImagePath.Size = new System.Drawing.Size(185, 36);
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
            this.flpMiniPreviews.Location = new System.Drawing.Point(0, 516);
            this.flpMiniPreviews.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.flpMiniPreviews.Name = "flpMiniPreviews";
            this.flpMiniPreviews.Padding = new System.Windows.Forms.Padding(4);
            this.flpMiniPreviews.Size = new System.Drawing.Size(322, 198);
            this.flpMiniPreviews.TabIndex = 13;
            // 
            // pnlLeftBottom
            // 
            this.pnlLeftBottom.Controls.Add(this.tlpActionButtons);
            this.pnlLeftBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLeftBottom.Location = new System.Drawing.Point(0, 804);
            this.pnlLeftBottom.Margin = new System.Windows.Forms.Padding(0);
            this.pnlLeftBottom.Name = "pnlLeftBottom";
            this.pnlLeftBottom.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.pnlLeftBottom.Size = new System.Drawing.Size(326, 95);
            this.pnlLeftBottom.TabIndex = 2;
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
            this.tlpActionButtons.Size = new System.Drawing.Size(326, 91);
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
            this.btnSave.Location = new System.Drawing.Point(0, 1);
            this.btnSave.Margin = new System.Windows.Forms.Padding(0, 1, 2, 2);
            this.btnSave.Name = "btnSave";
            this.btnSave.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.btnSave.Size = new System.Drawing.Size(161, 42);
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
            this.btnUpdate.Location = new System.Drawing.Point(165, 1);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(2, 1, 0, 2);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(56)))), ((int)(((byte)(202)))));
            this.btnUpdate.Size = new System.Drawing.Size(161, 42);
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
            this.btnDelete.Size = new System.Drawing.Size(161, 44);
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
            this.btnClear.Location = new System.Drawing.Point(165, 47);
            this.btnClear.Margin = new System.Windows.Forms.Padding(2, 2, 0, 0);
            this.btnClear.Name = "btnClear";
            this.btnClear.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnClear.Size = new System.Drawing.Size(161, 44);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "🧹 Temizle";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // pnlLeftHeader
            // 
            this.pnlLeftHeader.Controls.Add(this.label1);
            this.pnlLeftHeader.Controls.Add(this.guna2CirclePictureBox1);
            this.pnlLeftHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLeftHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlLeftHeader.Margin = new System.Windows.Forms.Padding(0);
            this.pnlLeftHeader.Name = "pnlLeftHeader";
            this.pnlLeftHeader.Size = new System.Drawing.Size(326, 45);
            this.pnlLeftHeader.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.label1.Location = new System.Drawing.Point(40, 0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.label1.Size = new System.Drawing.Size(286, 45);
            this.label1.TabIndex = 1;
            this.label1.Text = "GERİ BİLDİRİM YÖNETİMİ";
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
            this.guna2CirclePictureBox1.Size = new System.Drawing.Size(40, 45);
            this.guna2CirclePictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2CirclePictureBox1.TabIndex = 0;
            this.guna2CirclePictureBox1.TabStop = false;
            // 
            // tlpRightLayout
            // 
            this.tlpRightLayout.ColumnCount = 1;
            this.tlpRightLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRightLayout.Controls.Add(this.pnlRightTop, 0, 0);
            this.tlpRightLayout.Controls.Add(this.pnlRightBottom, 0, 1);
            this.tlpRightLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRightLayout.Location = new System.Drawing.Point(350, 0);
            this.tlpRightLayout.Margin = new System.Windows.Forms.Padding(0);
            this.tlpRightLayout.Name = "tlpRightLayout";
            this.tlpRightLayout.RowCount = 2;
            this.tlpRightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tlpRightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlpRightLayout.Size = new System.Drawing.Size(1250, 923);
            this.tlpRightLayout.TabIndex = 1;
            // 
            // pnlRightTop
            // 
            this.pnlRightTop.Controls.Add(this.dgvFeedbacks);
            this.pnlRightTop.Controls.Add(this.pnlSearchAndExport);
            this.pnlRightTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightTop.Location = new System.Drawing.Point(10, 10);
            this.pnlRightTop.Margin = new System.Windows.Forms.Padding(10, 10, 10, 5);
            this.pnlRightTop.Name = "pnlRightTop";
            this.pnlRightTop.Size = new System.Drawing.Size(1230, 584);
            this.pnlRightTop.TabIndex = 0;
            // 
            // dgvFeedbacks
            // 
            this.dgvFeedbacks.AllowUserToAddRows = false;
            this.dgvFeedbacks.AllowUserToResizeColumns = false;
            this.dgvFeedbacks.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvFeedbacks.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(28)))), ((int)(((byte)(46)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(28)))), ((int)(((byte)(46)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvFeedbacks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvFeedbacks.ColumnHeadersHeight = 38;
            this.dgvFeedbacks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(231)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvFeedbacks.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvFeedbacks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFeedbacks.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvFeedbacks.Location = new System.Drawing.Point(0, 50);
            this.dgvFeedbacks.Name = "dgvFeedbacks";
            this.dgvFeedbacks.ReadOnly = true;
            this.dgvFeedbacks.RowHeadersVisible = false;
            this.dgvFeedbacks.RowHeadersWidth = 51;
            this.dgvFeedbacks.RowTemplate.Height = 32;
            this.dgvFeedbacks.Size = new System.Drawing.Size(1230, 534);
            this.dgvFeedbacks.TabIndex = 1;
            this.dgvFeedbacks.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dgvFeedbacks.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvFeedbacks.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvFeedbacks.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(28)))), ((int)(((byte)(46)))));
            this.dgvFeedbacks.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgvFeedbacks.ThemeStyle.HeaderStyle.Height = 38;
            this.dgvFeedbacks.ThemeStyle.ReadOnly = true;
            this.dgvFeedbacks.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvFeedbacks.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.dgvFeedbacks.ThemeStyle.RowsStyle.Height = 32;
            this.dgvFeedbacks.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(231)))), ((int)(((byte)(255)))));
            this.dgvFeedbacks.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            // 
            // pnlSearchAndExport
            // 
            this.pnlSearchAndExport.Controls.Add(this.tblSearchAndExport);
            this.pnlSearchAndExport.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearchAndExport.Location = new System.Drawing.Point(0, 0);
            this.pnlSearchAndExport.Name = "pnlSearchAndExport";
            this.pnlSearchAndExport.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.pnlSearchAndExport.Size = new System.Drawing.Size(1230, 50);
            this.pnlSearchAndExport.TabIndex = 0;
            // 
            // tblSearchAndExport
            // 
            this.tblSearchAndExport.ColumnCount = 7;
            this.tblSearchAndExport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblSearchAndExport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tblSearchAndExport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tblSearchAndExport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11F));
            this.tblSearchAndExport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11F));
            this.tblSearchAndExport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12F));
            this.tblSearchAndExport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11F));
            this.tblSearchAndExport.Controls.Add(this.txtSearch, 0, 0);
            this.tblSearchAndExport.Controls.Add(this.cmbFilterType, 1, 0);
            this.tblSearchAndExport.Controls.Add(this.cmbFilterStatus, 2, 0);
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
            this.tblSearchAndExport.Size = new System.Drawing.Size(1230, 42);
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
            this.txtSearch.Size = new System.Drawing.Size(304, 40);
            this.txtSearch.TabIndex = 0;
            // 
            // cmbFilterType
            // 
            this.cmbFilterType.BackColor = System.Drawing.Color.Transparent;
            this.cmbFilterType.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.cmbFilterType.BorderRadius = 6;
            this.cmbFilterType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbFilterType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbFilterType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterType.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.cmbFilterType.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.cmbFilterType.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.cmbFilterType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbFilterType.ItemHeight = 30;
            this.cmbFilterType.Items.AddRange(new object[] {
            "Tüm Türler",
            "Bug",
            "Geliştirme",
            "Hata",
            "Diğer"});
            this.cmbFilterType.Location = new System.Drawing.Point(307, 1);
            this.cmbFilterType.Margin = new System.Windows.Forms.Padding(0, 1, 3, 1);
            this.cmbFilterType.Name = "cmbFilterType";
            this.cmbFilterType.Size = new System.Drawing.Size(181, 36);
            this.cmbFilterType.StartIndex = 0;
            this.cmbFilterType.TabIndex = 1;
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
            "Devam Ediyor",
            "Tamamlandı"});
            this.cmbFilterStatus.Location = new System.Drawing.Point(491, 1);
            this.cmbFilterStatus.Margin = new System.Windows.Forms.Padding(0, 1, 3, 1);
            this.cmbFilterStatus.Name = "cmbFilterStatus";
            this.cmbFilterStatus.Size = new System.Drawing.Size(181, 36);
            this.cmbFilterStatus.StartIndex = 0;
            this.cmbFilterStatus.TabIndex = 2;
            // 
            // btnFilter
            // 
            this.btnFilter.BorderRadius = 6;
            this.btnFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFilter.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnFilter.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnFilter.ForeColor = System.Drawing.Color.White;
            this.btnFilter.Location = new System.Drawing.Point(675, 1);
            this.btnFilter.Margin = new System.Windows.Forms.Padding(0, 1, 3, 1);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(132, 40);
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
            this.btnClearFilter.Location = new System.Drawing.Point(810, 1);
            this.btnClearFilter.Margin = new System.Windows.Forms.Padding(0, 1, 3, 1);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(132, 40);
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
            this.btnExportExcel.Location = new System.Drawing.Point(945, 1);
            this.btnExportExcel.Margin = new System.Windows.Forms.Padding(0, 1, 3, 1);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(144, 40);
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
            this.btnExportPdf.Location = new System.Drawing.Point(1092, 1);
            this.btnExportPdf.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnExportPdf.Name = "btnExportPdf";
            this.btnExportPdf.Size = new System.Drawing.Size(138, 40);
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
            this.pnlRightBottom.Size = new System.Drawing.Size(1230, 309);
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
            this.gbDetailPanel.Size = new System.Drawing.Size(1226, 305);
            this.gbDetailPanel.TabIndex = 0;
            this.gbDetailPanel.Text = " Geri Bildirim Detay Paneli";
            this.gbDetailPanel.TextOffset = new System.Drawing.Point(0, -4);
            // 
            // tlpBottomDetails
            // 
            this.tlpBottomDetails.BackColor = System.Drawing.Color.White;
            this.tlpBottomDetails.ColumnCount = 2;
            this.tlpBottomDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tlpBottomDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tlpBottomDetails.Controls.Add(this.txtDetailDescription, 0, 0);
            this.tlpBottomDetails.Controls.Add(this.pnlGallery, 0, 1);
            this.tlpBottomDetails.Controls.Add(this.pbPreview, 1, 0);
            this.tlpBottomDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBottomDetails.Location = new System.Drawing.Point(6, 38);
            this.tlpBottomDetails.Margin = new System.Windows.Forms.Padding(0);
            this.tlpBottomDetails.Name = "tlpBottomDetails";
            this.tlpBottomDetails.RowCount = 2;
            this.tlpBottomDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tlpBottomDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlpBottomDetails.Size = new System.Drawing.Size(1214, 261);
            this.tlpBottomDetails.TabIndex = 0;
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
            this.txtDetailDescription.Margin = new System.Windows.Forms.Padding(0, 0, 6, 6);
            this.txtDetailDescription.Multiline = true;
            this.txtDetailDescription.Name = "txtDetailDescription";
            this.txtDetailDescription.PlaceholderText = "";
            this.txtDetailDescription.ReadOnly = true;
            this.txtDetailDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDetailDescription.SelectedText = "";
            this.txtDetailDescription.Size = new System.Drawing.Size(843, 163);
            this.txtDetailDescription.TabIndex = 0;
            // 
            // pnlGallery
            // 
            this.pnlGallery.AutoScroll = true;
            this.pnlGallery.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlGallery.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlGallery.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGallery.Location = new System.Drawing.Point(0, 169);
            this.pnlGallery.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.pnlGallery.Name = "pnlGallery";
            this.pnlGallery.Padding = new System.Windows.Forms.Padding(4);
            this.pnlGallery.Size = new System.Drawing.Size(843, 92);
            this.pnlGallery.TabIndex = 1;
            // 
            // pbPreview
            // 
            this.pbPreview.BorderRadius = 6;
            this.pbPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbPreview.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pbPreview.ImageRotate = 0F;
            this.pbPreview.Location = new System.Drawing.Point(849, 0);
            this.pbPreview.Margin = new System.Windows.Forms.Padding(0);
            this.pbPreview.Name = "pbPreview";
            this.tlpBottomDetails.SetRowSpan(this.pbPreview, 2);
            this.pbPreview.Size = new System.Drawing.Size(365, 261);
            this.pbPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbPreview.TabIndex = 2;
            this.pbPreview.TabStop = false;
            // 
            // FeedbacksForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1600, 923);
            this.Controls.Add(this.tlpMainLayout);
            this.Name = "FeedbacksForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Geri Bildirim Paneli";
            this.Load += new System.EventHandler(this.FeedbacksForm_Load);
            this.tlpMainLayout.ResumeLayout(false);
            this.pnlLeftContainer.ResumeLayout(false);
            this.pnlLeftOuterLayout.ResumeLayout(false);
            this.pnlLeftScrollableContainer.ResumeLayout(false);
            this.pnlLeftScrollableContainer.PerformLayout();
            this.tlpLeftFormFields.ResumeLayout(false);
            this.tlpFileSelect.ResumeLayout(false);
            this.pnlFileDropZone.ResumeLayout(false);
            this.pnlFileChip.ResumeLayout(false);
            this.pnlFileChip.PerformLayout();
            this.tlpImageSelect.ResumeLayout(false);
            this.tlpImageSelect.PerformLayout();
            this.pnlLeftBottom.ResumeLayout(false);
            this.tlpActionButtons.ResumeLayout(false);
            this.pnlLeftHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).EndInit();
            this.tlpRightLayout.ResumeLayout(false);
            this.pnlRightTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFeedbacks)).EndInit();
            this.pnlSearchAndExport.ResumeLayout(false);
            this.tblSearchAndExport.ResumeLayout(false);
            this.pnlRightBottom.ResumeLayout(false);
            this.gbDetailPanel.ResumeLayout(false);
            this.tlpBottomDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbPreview)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpMainLayout;
        private Guna.UI2.WinForms.Guna2Panel pnlLeftContainer;
        private System.Windows.Forms.Panel pnlLeftOuterLayout;
        private System.Windows.Forms.Panel pnlLeftHeader;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2CirclePictureBox guna2CirclePictureBox1;
        private System.Windows.Forms.Panel pnlLeftScrollableContainer;
        private System.Windows.Forms.TableLayoutPanel tlpLeftFormFields;
        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2TextBox txtTitle;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2ComboBox cmbType;
        private System.Windows.Forms.Label label7;
        private Guna.UI2.WinForms.Guna2ComboBox cmbStatus;
        private System.Windows.Forms.Label label8;
        private Guna.UI2.WinForms.Guna2ComboBox cmbAssignTo;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2TextBox txtDescription;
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
        private System.Windows.Forms.Panel pnlLeftBottom;
        private System.Windows.Forms.TableLayoutPanel tlpActionButtons;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private Guna.UI2.WinForms.Guna2Button btnUpdate;
        private Guna.UI2.WinForms.Guna2Button btnDelete;
        private Guna.UI2.WinForms.Guna2Button btnClear;
        private System.Windows.Forms.TableLayoutPanel tlpRightLayout;
        private Guna.UI2.WinForms.Guna2Panel pnlRightTop;
        private Guna.UI2.WinForms.Guna2DataGridView dgvFeedbacks;
        private Guna.UI2.WinForms.Guna2Panel pnlSearchAndExport;
        private System.Windows.Forms.TableLayoutPanel tblSearchAndExport;
        private Guna.UI2.WinForms.Guna2TextBox txtSearch;
        private Guna.UI2.WinForms.Guna2ComboBox cmbFilterType;
        private Guna.UI2.WinForms.Guna2ComboBox cmbFilterStatus;
        private Guna.UI2.WinForms.Guna2Button btnFilter;
        private Guna.UI2.WinForms.Guna2Button btnClearFilter;
        private Guna.UI2.WinForms.Guna2Button btnExportExcel;
        private Guna.UI2.WinForms.Guna2Button btnExportPdf;
        private Guna.UI2.WinForms.Guna2Panel pnlRightBottom;
        private Guna.UI2.WinForms.Guna2GroupBox gbDetailPanel;
        private System.Windows.Forms.TableLayoutPanel tlpBottomDetails;
        private System.Windows.Forms.Panel pnlGallery;
        private Guna.UI2.WinForms.Guna2PictureBox pbPreview;
        private Guna.UI2.WinForms.Guna2TextBox txtDetailDescription;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.FlowLayoutPanel flpMiniPreviews;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblChipFileName;
    }
}