namespace OnTrack.Forms
{
    partial class OvertimeForm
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

        #region Windows Form Designer generated

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlLeftContainer = new Guna.UI2.WinForms.Guna2Panel();
            this.flpLeftControl = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.chipStatus = new Guna.UI2.WinForms.Guna2Chip();
            this.pnlTimerCard = new Guna.UI2.WinForms.Guna2Panel();
            this.lblWorkTimer = new System.Windows.Forms.Label();
            this.lblBreakTimer = new System.Windows.Forms.Label();
            this.cmbBreakType = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtNote = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnStartOvertime = new Guna.UI2.WinForms.Guna2Button();
            this.btnStartBreak = new Guna.UI2.WinForms.Guna2Button();
            this.btnEndBreak = new Guna.UI2.WinForms.Guna2Button();
            this.btnEndOvertime = new Guna.UI2.WinForms.Guna2Button();
            this.pnlRightContainer = new System.Windows.Forms.Panel();
            this.splMainContent = new System.Windows.Forms.SplitContainer();
            this.pnlTopGridGroup = new System.Windows.Forms.Panel();
            this.dgvOvertimeSummary = new Guna.UI2.WinForms.Guna2DataGridView();
            this.pnlBottomGridGroup = new System.Windows.Forms.Panel();
            this.dgvBreakHistory = new Guna.UI2.WinForms.Guna2DataGridView();
            this.lblDetailHeader = new System.Windows.Forms.Label();
            this.flpGridHeader = new System.Windows.Forms.FlowLayoutPanel();
            this.dtpFilterDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.btnFilterToday = new Guna.UI2.WinForms.Guna2Button();
            this.btnFilterWeek = new Guna.UI2.WinForms.Guna2Button();
            this.btnFilterMonth = new Guna.UI2.WinForms.Guna2Button();
            this.txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.cmbFilterBreakType = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbFilterStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnApplyFilter = new Guna.UI2.WinForms.Guna2Button();
            this.btnClearFilter = new Guna.UI2.WinForms.Guna2Button();
            this.btnExportExcel = new Guna.UI2.WinForms.Guna2Button();
            this.btnExportPdf = new Guna.UI2.WinForms.Guna2Button();
            this.tlpCards = new System.Windows.Forms.TableLayoutPanel();
            this.cardTotalWork = new Guna.UI2.WinForms.Guna2Panel();
            this.lblCardWorkVal = new System.Windows.Forms.Label();
            this.lblCardWorkTitle = new System.Windows.Forms.Label();
            this.cardTotalBreak = new Guna.UI2.WinForms.Guna2Panel();
            this.lblCardBreakVal = new System.Windows.Forms.Label();
            this.lblCardBreakTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.cardOverdueCount = new Guna.UI2.WinForms.Guna2Panel();
            this.lblCardOverdueVal = new System.Windows.Forms.Label();
            this.lblCardOverdueTitle = new System.Windows.Forms.Label();
            this.timerOvertime = new System.Windows.Forms.Timer(this.components);
            this.timerBreak = new System.Windows.Forms.Timer(this.components);
            this.pnlLeftContainer.SuspendLayout();
            this.flpLeftControl.SuspendLayout();
            this.pnlTimerCard.SuspendLayout();
            this.pnlRightContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splMainContent)).BeginInit();
            this.splMainContent.Panel1.SuspendLayout();
            this.splMainContent.Panel2.SuspendLayout();
            this.splMainContent.SuspendLayout();
            this.pnlTopGridGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOvertimeSummary)).BeginInit();
            this.pnlBottomGridGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBreakHistory)).BeginInit();
            this.flpGridHeader.SuspendLayout();
            this.tlpCards.SuspendLayout();
            this.cardTotalWork.SuspendLayout();
            this.cardTotalBreak.SuspendLayout();
            this.cardOverdueCount.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLeftContainer
            // 
            this.pnlLeftContainer.BackColor = System.Drawing.Color.Transparent;
            this.pnlLeftContainer.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.pnlLeftContainer.BorderThickness = 1;
            this.pnlLeftContainer.Controls.Add(this.flpLeftControl);
            this.pnlLeftContainer.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeftContainer.FillColor = System.Drawing.Color.White;
            this.pnlLeftContainer.Location = new System.Drawing.Point(0, 0);
            this.pnlLeftContainer.Margin = new System.Windows.Forms.Padding(0);
            this.pnlLeftContainer.Name = "pnlLeftContainer";
            this.pnlLeftContainer.Padding = new System.Windows.Forms.Padding(12);
            this.pnlLeftContainer.Size = new System.Drawing.Size(250, 750);
            this.pnlLeftContainer.TabIndex = 0;
            // 
            // flpLeftControl
            // 
            this.flpLeftControl.AutoScroll = true;
            this.flpLeftControl.Controls.Add(this.lblTitle);
            this.flpLeftControl.Controls.Add(this.chipStatus);
            this.flpLeftControl.Controls.Add(this.pnlTimerCard);
            this.flpLeftControl.Controls.Add(this.cmbBreakType);
            this.flpLeftControl.Controls.Add(this.txtNote);
            this.flpLeftControl.Controls.Add(this.btnStartOvertime);
            this.flpLeftControl.Controls.Add(this.btnStartBreak);
            this.flpLeftControl.Controls.Add(this.btnEndBreak);
            this.flpLeftControl.Controls.Add(this.btnEndOvertime);
            this.flpLeftControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpLeftControl.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpLeftControl.Location = new System.Drawing.Point(12, 12);
            this.flpLeftControl.Name = "flpLeftControl";
            this.flpLeftControl.Size = new System.Drawing.Size(226, 726);
            this.flpLeftControl.TabIndex = 0;
            this.flpLeftControl.WrapContents = false;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(215, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Mesai-Mola İzleme";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chipStatus
            // 
            this.chipStatus.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.chipStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.chipStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.chipStatus.IsClosable = false;
            this.chipStatus.Location = new System.Drawing.Point(0, 38);
            this.chipStatus.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.chipStatus.Name = "chipStatus";
            this.chipStatus.Size = new System.Drawing.Size(215, 32);
            this.chipStatus.TabIndex = 1;
            this.chipStatus.Text = "Mesai Başlamadı";
            // 
            // pnlTimerCard
            // 
            this.pnlTimerCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.pnlTimerCard.BorderRadius = 10;
            this.pnlTimerCard.BorderThickness = 1;
            this.pnlTimerCard.Controls.Add(this.lblWorkTimer);
            this.pnlTimerCard.Controls.Add(this.lblBreakTimer);
            this.pnlTimerCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlTimerCard.Location = new System.Drawing.Point(0, 82);
            this.pnlTimerCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlTimerCard.Name = "pnlTimerCard";
            this.pnlTimerCard.Size = new System.Drawing.Size(215, 110);
            this.pnlTimerCard.TabIndex = 2;
            // 
            // lblWorkTimer
            // 
            this.lblWorkTimer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWorkTimer.Font = new System.Drawing.Font("Consolas", 20F, System.Drawing.FontStyle.Bold);
            this.lblWorkTimer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.lblWorkTimer.Location = new System.Drawing.Point(0, 0);
            this.lblWorkTimer.Name = "lblWorkTimer";
            this.lblWorkTimer.Size = new System.Drawing.Size(215, 80);
            this.lblWorkTimer.TabIndex = 0;
            this.lblWorkTimer.Text = "00:00:00";
            this.lblWorkTimer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBreakTimer
            // 
            this.lblBreakTimer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblBreakTimer.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBreakTimer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.lblBreakTimer.Location = new System.Drawing.Point(0, 80);
            this.lblBreakTimer.Name = "lblBreakTimer";
            this.lblBreakTimer.Size = new System.Drawing.Size(215, 30);
            this.lblBreakTimer.TabIndex = 1;
            this.lblBreakTimer.Text = "Mola Süresi: 00:00";
            this.lblBreakTimer.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // cmbBreakType
            // 
            this.cmbBreakType.BackColor = System.Drawing.Color.Transparent;
            this.cmbBreakType.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.cmbBreakType.BorderRadius = 6;
            this.cmbBreakType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbBreakType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBreakType.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.cmbBreakType.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.cmbBreakType.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cmbBreakType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbBreakType.ItemHeight = 30;
            this.cmbBreakType.Items.AddRange(new object[] {
            "Yemek Molası (30 dk)",
            "Çay Molası (15 dk)",
            "Kişisel Mola (10 dk)",
            "Serbest Mola"});
            this.cmbBreakType.Location = new System.Drawing.Point(0, 204);
            this.cmbBreakType.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cmbBreakType.Name = "cmbBreakType";
            this.cmbBreakType.Size = new System.Drawing.Size(215, 36);
            this.cmbBreakType.StartIndex = 0;
            this.cmbBreakType.TabIndex = 3;
            // 
            // txtNote
            // 
            this.txtNote.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.txtNote.BorderRadius = 6;
            this.txtNote.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNote.DefaultText = "";
            this.txtNote.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.txtNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtNote.Location = new System.Drawing.Point(0, 250);
            this.txtNote.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.txtNote.Name = "txtNote";
            this.txtNote.PlaceholderText = "Mesai/Mola için not...";
            this.txtNote.SelectedText = "";
            this.txtNote.Size = new System.Drawing.Size(215, 38);
            this.txtNote.TabIndex = 4;
            // 
            // btnStartOvertime
            // 
            this.btnStartOvertime.Animated = true;
            this.btnStartOvertime.BorderRadius = 6;
            this.btnStartOvertime.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnStartOvertime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnStartOvertime.ForeColor = System.Drawing.Color.White;
            this.btnStartOvertime.Location = new System.Drawing.Point(0, 302);
            this.btnStartOvertime.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnStartOvertime.Name = "btnStartOvertime";
            this.btnStartOvertime.Size = new System.Drawing.Size(215, 42);
            this.btnStartOvertime.TabIndex = 5;
            this.btnStartOvertime.Text = "▶ Mesai Başlat";
            // 
            // btnStartBreak
            // 
            this.btnStartBreak.Animated = true;
            this.btnStartBreak.BorderRadius = 6;
            this.btnStartBreak.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.btnStartBreak.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnStartBreak.ForeColor = System.Drawing.Color.White;
            this.btnStartBreak.Location = new System.Drawing.Point(0, 352);
            this.btnStartBreak.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnStartBreak.Name = "btnStartBreak";
            this.btnStartBreak.Size = new System.Drawing.Size(215, 42);
            this.btnStartBreak.TabIndex = 6;
            this.btnStartBreak.Text = "☕ Molaya Çık";
            // 
            // btnEndBreak
            // 
            this.btnEndBreak.Animated = true;
            this.btnEndBreak.BorderRadius = 6;
            this.btnEndBreak.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.btnEndBreak.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEndBreak.ForeColor = System.Drawing.Color.White;
            this.btnEndBreak.Location = new System.Drawing.Point(0, 402);
            this.btnEndBreak.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnEndBreak.Name = "btnEndBreak";
            this.btnEndBreak.Size = new System.Drawing.Size(215, 42);
            this.btnEndBreak.TabIndex = 7;
            this.btnEndBreak.Text = "✔ Molayı Bitir";
            // 
            // btnEndOvertime
            // 
            this.btnEndOvertime.Animated = true;
            this.btnEndOvertime.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnEndOvertime.BorderRadius = 6;
            this.btnEndOvertime.BorderThickness = 1;
            this.btnEndOvertime.FillColor = System.Drawing.Color.Transparent;
            this.btnEndOvertime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEndOvertime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnEndOvertime.Location = new System.Drawing.Point(0, 452);
            this.btnEndOvertime.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnEndOvertime.Name = "btnEndOvertime";
            this.btnEndOvertime.Size = new System.Drawing.Size(215, 42);
            this.btnEndOvertime.TabIndex = 8;
            this.btnEndOvertime.Text = "⏹ Mesaiyi Bitir";
            // 
            // pnlRightContainer
            // 
            this.pnlRightContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlRightContainer.Controls.Add(this.splMainContent);
            this.pnlRightContainer.Controls.Add(this.flpGridHeader);
            this.pnlRightContainer.Controls.Add(this.tlpCards);
            this.pnlRightContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightContainer.Location = new System.Drawing.Point(250, 0);
            this.pnlRightContainer.Margin = new System.Windows.Forms.Padding(0);
            this.pnlRightContainer.Name = "pnlRightContainer";
            this.pnlRightContainer.Padding = new System.Windows.Forms.Padding(12);
            this.pnlRightContainer.Size = new System.Drawing.Size(950, 750);
            this.pnlRightContainer.TabIndex = 1;
            // 
            // splMainContent
            // 
            this.splMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splMainContent.Location = new System.Drawing.Point(12, 142);
            this.splMainContent.Name = "splMainContent";
            this.splMainContent.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splMainContent.Panel1
            // 
            this.splMainContent.Panel1.Controls.Add(this.pnlTopGridGroup);
            // 
            // splMainContent.Panel2
            // 
            this.splMainContent.Panel2.Controls.Add(this.pnlBottomGridGroup);
            this.splMainContent.Size = new System.Drawing.Size(926, 596);
            this.splMainContent.SplitterDistance = 330;
            this.splMainContent.TabIndex = 3;
            // 
            // pnlTopGridGroup
            // 
            this.pnlTopGridGroup.Controls.Add(this.dgvOvertimeSummary);
            this.pnlTopGridGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTopGridGroup.Location = new System.Drawing.Point(0, 0);
            this.pnlTopGridGroup.Name = "pnlTopGridGroup";
            this.pnlTopGridGroup.Size = new System.Drawing.Size(926, 330);
            this.pnlTopGridGroup.TabIndex = 0;
            // 
            // dgvOvertimeSummary
            // 
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvOvertimeSummary.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOvertimeSummary.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvOvertimeSummary.ColumnHeadersHeight = 36;
            this.dgvOvertimeSummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvOvertimeSummary.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgvOvertimeSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOvertimeSummary.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.dgvOvertimeSummary.Location = new System.Drawing.Point(0, 0);
            this.dgvOvertimeSummary.Name = "dgvOvertimeSummary";
            this.dgvOvertimeSummary.ReadOnly = true;
            this.dgvOvertimeSummary.RowHeadersVisible = false;
            this.dgvOvertimeSummary.RowHeadersWidth = 51;
            this.dgvOvertimeSummary.RowTemplate.Height = 34;
            this.dgvOvertimeSummary.Size = new System.Drawing.Size(926, 330);
            this.dgvOvertimeSummary.TabIndex = 0;
            this.dgvOvertimeSummary.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvOvertimeSummary.ThemeStyle.AlternatingRowsStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvOvertimeSummary.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.dgvOvertimeSummary.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.dgvOvertimeSummary.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvOvertimeSummary.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.dgvOvertimeSummary.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.dgvOvertimeSummary.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.dgvOvertimeSummary.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.dgvOvertimeSummary.ThemeStyle.HeaderStyle.Height = 36;
            this.dgvOvertimeSummary.ThemeStyle.ReadOnly = true;
            this.dgvOvertimeSummary.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvOvertimeSummary.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.dgvOvertimeSummary.ThemeStyle.RowsStyle.Height = 34;
            this.dgvOvertimeSummary.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.dgvOvertimeSummary.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            // 
            // pnlBottomGridGroup
            // 
            this.pnlBottomGridGroup.Controls.Add(this.dgvBreakHistory);
            this.pnlBottomGridGroup.Controls.Add(this.lblDetailHeader);
            this.pnlBottomGridGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBottomGridGroup.Location = new System.Drawing.Point(0, 0);
            this.pnlBottomGridGroup.Name = "pnlBottomGridGroup";
            this.pnlBottomGridGroup.Size = new System.Drawing.Size(926, 262);
            this.pnlBottomGridGroup.TabIndex = 0;
            // 
            // dgvBreakHistory
            // 
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvBreakHistory.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBreakHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            this.dgvBreakHistory.ColumnHeadersHeight = 36;
            this.dgvBreakHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBreakHistory.DefaultCellStyle = dataGridViewCellStyle12;
            this.dgvBreakHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBreakHistory.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.dgvBreakHistory.Location = new System.Drawing.Point(0, 26);
            this.dgvBreakHistory.Name = "dgvBreakHistory";
            this.dgvBreakHistory.ReadOnly = true;
            this.dgvBreakHistory.RowHeadersVisible = false;
            this.dgvBreakHistory.RowHeadersWidth = 51;
            this.dgvBreakHistory.RowTemplate.Height = 34;
            this.dgvBreakHistory.Size = new System.Drawing.Size(926, 236);
            this.dgvBreakHistory.TabIndex = 1;
            this.dgvBreakHistory.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvBreakHistory.ThemeStyle.AlternatingRowsStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvBreakHistory.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.dgvBreakHistory.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.dgvBreakHistory.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvBreakHistory.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.dgvBreakHistory.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.dgvBreakHistory.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.dgvBreakHistory.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.dgvBreakHistory.ThemeStyle.HeaderStyle.Height = 36;
            this.dgvBreakHistory.ThemeStyle.ReadOnly = true;
            this.dgvBreakHistory.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvBreakHistory.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.dgvBreakHistory.ThemeStyle.RowsStyle.Height = 34;
            this.dgvBreakHistory.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.dgvBreakHistory.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            // 
            // lblDetailHeader
            // 
            this.lblDetailHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDetailHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblDetailHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblDetailHeader.Location = new System.Drawing.Point(0, 0);
            this.lblDetailHeader.Name = "lblDetailHeader";
            this.lblDetailHeader.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.lblDetailHeader.Size = new System.Drawing.Size(926, 26);
            this.lblDetailHeader.TabIndex = 0;
            this.lblDetailHeader.Text = "📋 Seçilen Mesaiye Ait Mola Detayları";
            this.lblDetailHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpGridHeader
            // 
            this.flpGridHeader.AutoScroll = true;
            this.flpGridHeader.AutoSize = true;
            this.flpGridHeader.Controls.Add(this.dtpFilterDate);
            this.flpGridHeader.Controls.Add(this.btnFilterToday);
            this.flpGridHeader.Controls.Add(this.btnFilterWeek);
            this.flpGridHeader.Controls.Add(this.btnFilterMonth);
            this.flpGridHeader.Controls.Add(this.txtSearch);
            this.flpGridHeader.Controls.Add(this.cmbFilterBreakType);
            this.flpGridHeader.Controls.Add(this.cmbFilterStatus);
            this.flpGridHeader.Controls.Add(this.btnApplyFilter);
            this.flpGridHeader.Controls.Add(this.btnClearFilter);
            this.flpGridHeader.Controls.Add(this.btnExportExcel);
            this.flpGridHeader.Controls.Add(this.btnExportPdf);
            this.flpGridHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpGridHeader.Location = new System.Drawing.Point(12, 100);
            this.flpGridHeader.Margin = new System.Windows.Forms.Padding(0);
            this.flpGridHeader.Name = "flpGridHeader";
            this.flpGridHeader.Size = new System.Drawing.Size(926, 42);
            this.flpGridHeader.TabIndex = 1;
            // 
            // dtpFilterDate
            // 
            this.dtpFilterDate.BorderRadius = 6;
            this.dtpFilterDate.Checked = true;
            this.dtpFilterDate.FillColor = System.Drawing.Color.White;
            this.dtpFilterDate.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.dtpFilterDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFilterDate.Location = new System.Drawing.Point(0, 0);
            this.dtpFilterDate.Margin = new System.Windows.Forms.Padding(0, 0, 4, 4);
            this.dtpFilterDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpFilterDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpFilterDate.MinimumSize = new System.Drawing.Size(100, 38);
            this.dtpFilterDate.Name = "dtpFilterDate";
            this.dtpFilterDate.Size = new System.Drawing.Size(110, 38);
            this.dtpFilterDate.TabIndex = 0;
            this.dtpFilterDate.Value = new System.DateTime(2026, 9, 9, 0, 0, 0, 0);
            // 
            // btnFilterToday
            // 
            this.btnFilterToday.BorderRadius = 6;
            this.btnFilterToday.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnFilterToday.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F);
            this.btnFilterToday.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnFilterToday.Location = new System.Drawing.Point(114, 0);
            this.btnFilterToday.Margin = new System.Windows.Forms.Padding(0, 0, 4, 4);
            this.btnFilterToday.MinimumSize = new System.Drawing.Size(50, 38);
            this.btnFilterToday.Name = "btnFilterToday";
            this.btnFilterToday.Size = new System.Drawing.Size(60, 38);
            this.btnFilterToday.TabIndex = 1;
            this.btnFilterToday.Text = "Bugün";
            // 
            // btnFilterWeek
            // 
            this.btnFilterWeek.BorderRadius = 6;
            this.btnFilterWeek.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnFilterWeek.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F);
            this.btnFilterWeek.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnFilterWeek.Location = new System.Drawing.Point(178, 0);
            this.btnFilterWeek.Margin = new System.Windows.Forms.Padding(0, 0, 4, 4);
            this.btnFilterWeek.MinimumSize = new System.Drawing.Size(45, 38);
            this.btnFilterWeek.Name = "btnFilterWeek";
            this.btnFilterWeek.Size = new System.Drawing.Size(55, 38);
            this.btnFilterWeek.TabIndex = 2;
            this.btnFilterWeek.Text = "Hafta";
            // 
            // btnFilterMonth
            // 
            this.btnFilterMonth.BorderRadius = 6;
            this.btnFilterMonth.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnFilterMonth.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F);
            this.btnFilterMonth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnFilterMonth.Location = new System.Drawing.Point(237, 0);
            this.btnFilterMonth.Margin = new System.Windows.Forms.Padding(0, 0, 4, 4);
            this.btnFilterMonth.MinimumSize = new System.Drawing.Size(40, 38);
            this.btnFilterMonth.Name = "btnFilterMonth";
            this.btnFilterMonth.Size = new System.Drawing.Size(45, 38);
            this.btnFilterMonth.TabIndex = 3;
            this.btnFilterMonth.Text = "Ay";
            // 
            // txtSearch
            // 
            this.txtSearch.BorderRadius = 6;
            this.txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearch.DefaultText = "";
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.txtSearch.Location = new System.Drawing.Point(286, 0);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 0, 4, 4);
            this.txtSearch.MinimumSize = new System.Drawing.Size(80, 38);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "🔍 Ara...";
            this.txtSearch.SelectedText = "";
            this.txtSearch.Size = new System.Drawing.Size(100, 38);
            this.txtSearch.TabIndex = 4;
            // 
            // cmbFilterBreakType
            // 
            this.cmbFilterBreakType.BackColor = System.Drawing.Color.Transparent;
            this.cmbFilterBreakType.BorderRadius = 6;
            this.cmbFilterBreakType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbFilterBreakType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterBreakType.DropDownWidth = 140;
            this.cmbFilterBreakType.FocusedColor = System.Drawing.Color.Empty;
            this.cmbFilterBreakType.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cmbFilterBreakType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbFilterBreakType.ItemHeight = 30;
            this.cmbFilterBreakType.Items.AddRange(new object[] {
            "Tüm Türler",
            "Yemek Molası",
            "Çay Molası",
            "Kişisel Mola",
            "Serbest Mola"});
            this.cmbFilterBreakType.Location = new System.Drawing.Point(390, 0);
            this.cmbFilterBreakType.Margin = new System.Windows.Forms.Padding(0, 0, 4, 4);
            this.cmbFilterBreakType.MinimumSize = new System.Drawing.Size(90, 0);
            this.cmbFilterBreakType.Name = "cmbFilterBreakType";
            this.cmbFilterBreakType.Size = new System.Drawing.Size(124, 36);
            this.cmbFilterBreakType.StartIndex = 0;
            this.cmbFilterBreakType.TabIndex = 5;
            // 
            // cmbFilterStatus
            // 
            this.cmbFilterStatus.BackColor = System.Drawing.Color.Transparent;
            this.cmbFilterStatus.BorderRadius = 6;
            this.cmbFilterStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterStatus.DropDownWidth = 140;
            this.cmbFilterStatus.FocusedColor = System.Drawing.Color.Empty;
            this.cmbFilterStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cmbFilterStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbFilterStatus.ItemHeight = 30;
            this.cmbFilterStatus.Items.AddRange(new object[] {
            "Tüm Durumlar",
            "Mesaide",
            "Molada",
            "Tamamlandı",
            "Aşıldı",
            "Normal"});
            this.cmbFilterStatus.Location = new System.Drawing.Point(518, 0);
            this.cmbFilterStatus.Margin = new System.Windows.Forms.Padding(0, 0, 4, 4);
            this.cmbFilterStatus.MinimumSize = new System.Drawing.Size(90, 0);
            this.cmbFilterStatus.Name = "cmbFilterStatus";
            this.cmbFilterStatus.Size = new System.Drawing.Size(129, 36);
            this.cmbFilterStatus.StartIndex = 0;
            this.cmbFilterStatus.TabIndex = 6;
            // 
            // btnApplyFilter
            // 
            this.btnApplyFilter.BorderRadius = 6;
            this.btnApplyFilter.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnApplyFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnApplyFilter.ForeColor = System.Drawing.Color.White;
            this.btnApplyFilter.Location = new System.Drawing.Point(651, 0);
            this.btnApplyFilter.Margin = new System.Windows.Forms.Padding(0, 0, 4, 4);
            this.btnApplyFilter.MinimumSize = new System.Drawing.Size(55, 38);
            this.btnApplyFilter.Name = "btnApplyFilter";
            this.btnApplyFilter.Size = new System.Drawing.Size(65, 38);
            this.btnApplyFilter.TabIndex = 7;
            this.btnApplyFilter.Text = "Filtrele";
            // 
            // btnClearFilter
            // 
            this.btnClearFilter.BorderRadius = 6;
            this.btnClearFilter.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnClearFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnClearFilter.ForeColor = System.Drawing.Color.White;
            this.btnClearFilter.Location = new System.Drawing.Point(720, 0);
            this.btnClearFilter.Margin = new System.Windows.Forms.Padding(0, 0, 4, 4);
            this.btnClearFilter.MinimumSize = new System.Drawing.Size(55, 38);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(65, 38);
            this.btnClearFilter.TabIndex = 8;
            this.btnClearFilter.Text = "Temizle";
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.BorderRadius = 6;
            this.btnExportExcel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnExportExcel.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnExportExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportExcel.Location = new System.Drawing.Point(789, 0);
            this.btnExportExcel.Margin = new System.Windows.Forms.Padding(0, 0, 4, 4);
            this.btnExportExcel.MinimumSize = new System.Drawing.Size(50, 38);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(60, 38);
            this.btnExportExcel.TabIndex = 9;
            this.btnExportExcel.Text = "Excel";
            // 
            // btnExportPdf
            // 
            this.btnExportPdf.BorderRadius = 6;
            this.btnExportPdf.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnExportPdf.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnExportPdf.ForeColor = System.Drawing.Color.White;
            this.btnExportPdf.Location = new System.Drawing.Point(853, 0);
            this.btnExportPdf.Margin = new System.Windows.Forms.Padding(0, 0, 4, 4);
            this.btnExportPdf.MinimumSize = new System.Drawing.Size(45, 38);
            this.btnExportPdf.Name = "btnExportPdf";
            this.btnExportPdf.Size = new System.Drawing.Size(55, 38);
            this.btnExportPdf.TabIndex = 10;
            this.btnExportPdf.Text = "PDF";
            // 
            // tlpCards
            // 
            this.tlpCards.ColumnCount = 3;
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpCards.Controls.Add(this.cardTotalWork, 0, 0);
            this.tlpCards.Controls.Add(this.cardTotalBreak, 1, 0);
            this.tlpCards.Controls.Add(this.cardOverdueCount, 2, 0);
            this.tlpCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpCards.Location = new System.Drawing.Point(12, 12);
            this.tlpCards.Name = "tlpCards";
            this.tlpCards.RowCount = 1;
            this.tlpCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCards.Size = new System.Drawing.Size(926, 88);
            this.tlpCards.TabIndex = 0;
            // 
            // cardTotalWork
            // 
            this.cardTotalWork.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardTotalWork.BorderRadius = 10;
            this.cardTotalWork.BorderThickness = 1;
            this.cardTotalWork.Controls.Add(this.lblCardWorkVal);
            this.cardTotalWork.Controls.Add(this.lblCardWorkTitle);
            this.cardTotalWork.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardTotalWork.FillColor = System.Drawing.Color.White;
            this.cardTotalWork.Location = new System.Drawing.Point(0, 0);
            this.cardTotalWork.Margin = new System.Windows.Forms.Padding(0, 0, 6, 8);
            this.cardTotalWork.Name = "cardTotalWork";
            this.cardTotalWork.Padding = new System.Windows.Forms.Padding(8);
            this.cardTotalWork.Size = new System.Drawing.Size(302, 80);
            this.cardTotalWork.TabIndex = 0;
            // 
            // lblCardWorkVal
            // 
            this.lblCardWorkVal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCardWorkVal.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblCardWorkVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCardWorkVal.Location = new System.Drawing.Point(8, 26);
            this.lblCardWorkVal.Name = "lblCardWorkVal";
            this.lblCardWorkVal.Size = new System.Drawing.Size(286, 46);
            this.lblCardWorkVal.TabIndex = 1;
            this.lblCardWorkVal.Text = "0 Dk";
            this.lblCardWorkVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCardWorkTitle
            // 
            this.lblCardWorkTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardWorkTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 7F, System.Drawing.FontStyle.Bold);
            this.lblCardWorkTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCardWorkTitle.Location = new System.Drawing.Point(8, 8);
            this.lblCardWorkTitle.Name = "lblCardWorkTitle";
            this.lblCardWorkTitle.Size = new System.Drawing.Size(286, 18);
            this.lblCardWorkTitle.TabIndex = 0;
            this.lblCardWorkTitle.Text = "NET ÇALIŞMA SÜRESİ";
            // 
            // cardTotalBreak
            // 
            this.cardTotalBreak.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardTotalBreak.BorderRadius = 10;
            this.cardTotalBreak.BorderThickness = 1;
            this.cardTotalBreak.Controls.Add(this.lblCardBreakVal);
            this.cardTotalBreak.Controls.Add(this.lblCardBreakTitle);
            this.cardTotalBreak.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardTotalBreak.FillColor = System.Drawing.Color.White;
            this.cardTotalBreak.Location = new System.Drawing.Point(308, 0);
            this.cardTotalBreak.Margin = new System.Windows.Forms.Padding(0, 0, 6, 8);
            this.cardTotalBreak.Name = "cardTotalBreak";
            this.cardTotalBreak.Padding = new System.Windows.Forms.Padding(8);
            this.cardTotalBreak.Size = new System.Drawing.Size(302, 80);
            this.cardTotalBreak.TabIndex = 1;
            // 
            // lblCardBreakVal
            // 
            this.lblCardBreakVal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCardBreakVal.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblCardBreakVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCardBreakVal.Location = new System.Drawing.Point(8, 25);
            this.lblCardBreakVal.Name = "lblCardBreakVal";
            this.lblCardBreakVal.Size = new System.Drawing.Size(286, 47);
            this.lblCardBreakVal.TabIndex = 1;
            this.lblCardBreakVal.Text = "0 Dk";
            this.lblCardBreakVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCardBreakTitle
            // 
            this.lblCardBreakTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblCardBreakTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardBreakTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 7F, System.Drawing.FontStyle.Bold);
            this.lblCardBreakTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCardBreakTitle.Location = new System.Drawing.Point(8, 8);
            this.lblCardBreakTitle.Name = "lblCardBreakTitle";
            this.lblCardBreakTitle.Size = new System.Drawing.Size(286, 17);
            this.lblCardBreakTitle.TabIndex = 0;
            this.lblCardBreakTitle.Text = "TOPLAM MOLA SÜRESİ";
            // 
            // cardOverdueCount
            // 
            this.cardOverdueCount.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.cardOverdueCount.BorderRadius = 10;
            this.cardOverdueCount.BorderThickness = 1;
            this.cardOverdueCount.Controls.Add(this.lblCardOverdueVal);
            this.cardOverdueCount.Controls.Add(this.lblCardOverdueTitle);
            this.cardOverdueCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardOverdueCount.FillColor = System.Drawing.Color.White;
            this.cardOverdueCount.Location = new System.Drawing.Point(616, 0);
            this.cardOverdueCount.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.cardOverdueCount.Name = "cardOverdueCount";
            this.cardOverdueCount.Padding = new System.Windows.Forms.Padding(8);
            this.cardOverdueCount.Size = new System.Drawing.Size(310, 80);
            this.cardOverdueCount.TabIndex = 2;
            // 
            // lblCardOverdueVal
            // 
            this.lblCardOverdueVal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCardOverdueVal.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblCardOverdueVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.lblCardOverdueVal.Location = new System.Drawing.Point(8, 26);
            this.lblCardOverdueVal.Name = "lblCardOverdueVal";
            this.lblCardOverdueVal.Size = new System.Drawing.Size(294, 46);
            this.lblCardOverdueVal.TabIndex = 1;
            this.lblCardOverdueVal.Text = "0";
            this.lblCardOverdueVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCardOverdueTitle
            // 
            this.lblCardOverdueTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardOverdueTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 7F, System.Drawing.FontStyle.Bold);
            this.lblCardOverdueTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCardOverdueTitle.Location = new System.Drawing.Point(8, 8);
            this.lblCardOverdueTitle.Name = "lblCardOverdueTitle";
            this.lblCardOverdueTitle.Size = new System.Drawing.Size(294, 18);
            this.lblCardOverdueTitle.TabIndex = 0;
            this.lblCardOverdueTitle.Text = "MOLA İHLALİ / AŞIMI";
            // 
            // timerOvertime
            // 
            this.timerOvertime.Interval = 1000;
            // 
            // timerBreak
            // 
            this.timerBreak.Interval = 1000;
            // 
            // OvertimeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Controls.Add(this.pnlRightContainer);
            this.Controls.Add(this.pnlLeftContainer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MinimumSize = new System.Drawing.Size(650, 450);
            this.Name = "OvertimeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OvertimeForm";
            this.pnlLeftContainer.ResumeLayout(false);
            this.flpLeftControl.ResumeLayout(false);
            this.pnlTimerCard.ResumeLayout(false);
            this.pnlRightContainer.ResumeLayout(false);
            this.pnlRightContainer.PerformLayout();
            this.splMainContent.Panel1.ResumeLayout(false);
            this.splMainContent.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splMainContent)).EndInit();
            this.splMainContent.ResumeLayout(false);
            this.pnlTopGridGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOvertimeSummary)).EndInit();
            this.pnlBottomGridGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBreakHistory)).EndInit();
            this.flpGridHeader.ResumeLayout(false);
            this.tlpCards.ResumeLayout(false);
            this.cardTotalWork.ResumeLayout(false);
            this.cardTotalBreak.ResumeLayout(false);
            this.cardTotalBreak.PerformLayout();
            this.cardOverdueCount.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlLeftContainer;
        private System.Windows.Forms.FlowLayoutPanel flpLeftControl;
        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2Chip chipStatus;
        private Guna.UI2.WinForms.Guna2Panel pnlTimerCard;
        private System.Windows.Forms.Label lblWorkTimer;
        private System.Windows.Forms.Label lblBreakTimer;
        private Guna.UI2.WinForms.Guna2ComboBox cmbBreakType;
        private Guna.UI2.WinForms.Guna2TextBox txtNote;
        private Guna.UI2.WinForms.Guna2Button btnStartOvertime;
        private Guna.UI2.WinForms.Guna2Button btnStartBreak;
        private Guna.UI2.WinForms.Guna2Button btnEndBreak;
        private Guna.UI2.WinForms.Guna2Button btnEndOvertime;
        private System.Windows.Forms.Panel pnlRightContainer;
        private System.Windows.Forms.FlowLayoutPanel flpGridHeader;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpFilterDate;
        private Guna.UI2.WinForms.Guna2Button btnFilterToday;
        private Guna.UI2.WinForms.Guna2Button btnFilterWeek;
        private Guna.UI2.WinForms.Guna2Button btnFilterMonth;
        private Guna.UI2.WinForms.Guna2TextBox txtSearch;
        private Guna.UI2.WinForms.Guna2ComboBox cmbFilterBreakType;
        private Guna.UI2.WinForms.Guna2ComboBox cmbFilterStatus;
        private Guna.UI2.WinForms.Guna2Button btnApplyFilter;
        private Guna.UI2.WinForms.Guna2Button btnClearFilter;
        private Guna.UI2.WinForms.Guna2Button btnExportExcel;
        private Guna.UI2.WinForms.Guna2Button btnExportPdf;
        private System.Windows.Forms.TableLayoutPanel tlpCards;
        private Guna.UI2.WinForms.Guna2Panel cardTotalWork;
        private System.Windows.Forms.Label lblCardWorkTitle;
        private Guna.UI2.WinForms.Guna2Panel cardTotalBreak;
        private Guna.UI2.WinForms.Guna2Panel cardOverdueCount;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblCardBreakTitle;
        private System.Windows.Forms.Label lblCardBreakVal;
        private System.Windows.Forms.Label lblCardOverdueTitle;
        private System.Windows.Forms.Label lblCardOverdueVal;
        private System.Windows.Forms.Timer timerOvertime;
        private System.Windows.Forms.Timer timerBreak;
        private System.Windows.Forms.Label lblCardWorkVal;
        private System.Windows.Forms.SplitContainer splMainContent;
        private System.Windows.Forms.Panel pnlTopGridGroup;
        private Guna.UI2.WinForms.Guna2DataGridView dgvOvertimeSummary;
        private System.Windows.Forms.Panel pnlBottomGridGroup;
        private System.Windows.Forms.Label lblDetailHeader;
        private Guna.UI2.WinForms.Guna2DataGridView dgvBreakHistory;
    }
}