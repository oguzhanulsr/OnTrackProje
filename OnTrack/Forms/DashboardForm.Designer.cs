namespace OnTrack.Forms
{
    partial class DashboardForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();

            this.pnlTopCardsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.guna2GroupBox1 = new Guna.UI2.WinForms.Guna2GroupBox();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.lblTotalFeedbackCount = new System.Windows.Forms.Label();
            this.guna2GroupBox2 = new Guna.UI2.WinForms.Guna2GroupBox();
            this.lblDevRequestsCount = new System.Windows.Forms.Label();
            this.guna2PictureBox3 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2GroupBox3 = new Guna.UI2.WinForms.Guna2GroupBox();
            this.lblBugReportCount = new System.Windows.Forms.Label();
            this.guna2PictureBox4 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2GroupBox4 = new Guna.UI2.WinForms.Guna2GroupBox();
            this.lblMyNotesCount = new System.Windows.Forms.Label();
            this.guna2PictureBox2 = new Guna.UI2.WinForms.Guna2PictureBox();

            this.dgvRecentTasks = new Guna.UI2.WinForms.Guna2DataGridView();

            this.pnlRightSidebar = new Guna.UI2.WinForms.Guna2Panel();
            this.tblRightLayout = new System.Windows.Forms.TableLayoutPanel();

            this.pnlProgressContainer = new System.Windows.Forms.Panel();
            this.lblProgressTitle = new DevExpress.XtraEditors.LabelControl();
            this.cpbTaskProgress = new Guna.UI2.WinForms.Guna2CircleProgressBar();
            this.lblProgressPercent = new DevExpress.XtraEditors.LabelControl();

            this.pnlStatsContainer = new System.Windows.Forms.Panel();
            this.lblStatTitle = new System.Windows.Forms.Label();
            this.lblStat1 = new System.Windows.Forms.Label();
            this.pbStat1 = new Guna.UI2.WinForms.Guna2ProgressBar();
            this.lblStat2 = new System.Windows.Forms.Label();
            this.pbStat2 = new Guna.UI2.WinForms.Guna2ProgressBar();

            this.pnlUpcomingDeadlines = new Guna.UI2.WinForms.Guna2Panel();
            this.lblUpcomingTitle = new System.Windows.Forms.Label();
            this.lblUpcomingList = new System.Windows.Forms.Label();

            this.pnlRecentActivity = new Guna.UI2.WinForms.Guna2Panel();
            this.lblActivityTitle = new System.Windows.Forms.Label();
            this.lblActivityList = new System.Windows.Forms.Label();

            this.pnlSystemStatus = new Guna.UI2.WinForms.Guna2Panel();
            this.lblSystemTitle = new System.Windows.Forms.Label();
            this.lblUserCount = new System.Windows.Forms.Label();

            this.pnlTopCardsLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentTasks)).BeginInit();
            this.pnlRightSidebar.SuspendLayout();
            this.tblRightLayout.SuspendLayout();
            this.pnlProgressContainer.SuspendLayout();
            this.cpbTaskProgress.SuspendLayout();
            this.pnlStatsContainer.SuspendLayout();
            this.pnlUpcomingDeadlines.SuspendLayout();
            this.pnlRecentActivity.SuspendLayout();
            this.pnlSystemStatus.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlTopCardsLayout (ÜST ESNEK KARTLAR)
            // 
            this.pnlTopCardsLayout.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTopCardsLayout.ColumnCount = 4;
            this.pnlTopCardsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlTopCardsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlTopCardsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlTopCardsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlTopCardsLayout.Controls.Add(this.guna2GroupBox1, 0, 0);
            this.pnlTopCardsLayout.Controls.Add(this.guna2GroupBox2, 1, 0);
            this.pnlTopCardsLayout.Controls.Add(this.guna2GroupBox3, 2, 0);
            this.pnlTopCardsLayout.Controls.Add(this.guna2GroupBox4, 3, 0);
            this.pnlTopCardsLayout.Location = new System.Drawing.Point(15, 15);
            this.pnlTopCardsLayout.Name = "pnlTopCardsLayout";
            this.pnlTopCardsLayout.RowCount = 1;
            this.pnlTopCardsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlTopCardsLayout.Size = new System.Drawing.Size(925, 120);
            this.pnlTopCardsLayout.TabIndex = 0;

            // Kart 1
            this.guna2GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2GroupBox1.BackColor = System.Drawing.Color.Transparent;
            this.guna2GroupBox1.BorderRadius = 12;
            this.guna2GroupBox1.Controls.Add(this.guna2PictureBox1);
            this.guna2GroupBox1.Controls.Add(this.lblTotalFeedbackCount);
            this.guna2GroupBox1.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.guna2GroupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.guna2GroupBox1.Margin = new System.Windows.Forms.Padding(5);
            this.guna2GroupBox1.Name = "guna2GroupBox1";
            this.guna2GroupBox1.Text = "      Toplam Geri Bildirim";

            this.guna2PictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox1.Image")));
            this.guna2PictureBox1.Location = new System.Drawing.Point(12, 8);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(22, 22);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.lblTotalFeedbackCount.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTotalFeedbackCount.BackColor = System.Drawing.Color.White;
            this.lblTotalFeedbackCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTotalFeedbackCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(54)))));
            this.lblTotalFeedbackCount.Location = new System.Drawing.Point(0, 40);
            this.lblTotalFeedbackCount.Name = "lblTotalFeedbackCount";
            this.lblTotalFeedbackCount.Size = new System.Drawing.Size(210, 70);
            this.lblTotalFeedbackCount.Text = "0";
            this.lblTotalFeedbackCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // Kart 2
            this.guna2GroupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2GroupBox2.BackColor = System.Drawing.Color.Transparent;
            this.guna2GroupBox2.BorderRadius = 12;
            this.guna2GroupBox2.Controls.Add(this.lblDevRequestsCount);
            this.guna2GroupBox2.Controls.Add(this.guna2PictureBox3);
            this.guna2GroupBox2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.guna2GroupBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(159)))), ((int)(((byte)(67)))));
            this.guna2GroupBox2.Margin = new System.Windows.Forms.Padding(5);
            this.guna2GroupBox2.Name = "guna2GroupBox2";
            this.guna2GroupBox2.Text = "      Geliştirme Talepleri";

            this.lblDevRequestsCount.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblDevRequestsCount.BackColor = System.Drawing.Color.White;
            this.lblDevRequestsCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblDevRequestsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(54)))));
            this.lblDevRequestsCount.Location = new System.Drawing.Point(0, 40);
            this.lblDevRequestsCount.Name = "lblDevRequestsCount";
            this.lblDevRequestsCount.Size = new System.Drawing.Size(210, 70);
            this.lblDevRequestsCount.Text = "0";
            this.lblDevRequestsCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.guna2PictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox3.Image")));
            this.guna2PictureBox3.Location = new System.Drawing.Point(12, 8);
            this.guna2PictureBox3.Name = "guna2PictureBox3";
            this.guna2PictureBox3.Size = new System.Drawing.Size(22, 22);
            this.guna2PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            // Kart 3
            this.guna2GroupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2GroupBox3.BackColor = System.Drawing.Color.Transparent;
            this.guna2GroupBox3.BorderRadius = 12;
            this.guna2GroupBox3.Controls.Add(this.lblBugReportCount);
            this.guna2GroupBox3.Controls.Add(this.guna2PictureBox4);
            this.guna2GroupBox3.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.guna2GroupBox3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.guna2GroupBox3.Margin = new System.Windows.Forms.Padding(5);
            this.guna2GroupBox3.Name = "guna2GroupBox3";
            this.guna2GroupBox3.Text = "      Bug / Hata Bildirimi";

            this.lblBugReportCount.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblBugReportCount.BackColor = System.Drawing.Color.White;
            this.lblBugReportCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblBugReportCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(54)))));
            this.lblBugReportCount.Location = new System.Drawing.Point(0, 40);
            this.lblBugReportCount.Name = "lblBugReportCount";
            this.lblBugReportCount.Size = new System.Drawing.Size(210, 70);
            this.lblBugReportCount.Text = "0";
            this.lblBugReportCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.guna2PictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox4.Image")));
            this.guna2PictureBox4.Location = new System.Drawing.Point(12, 8);
            this.guna2PictureBox4.Name = "guna2PictureBox4";
            this.guna2PictureBox4.Size = new System.Drawing.Size(22, 22);
            this.guna2PictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            // Kart 4
            this.guna2GroupBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2GroupBox4.BackColor = System.Drawing.Color.Transparent;
            this.guna2GroupBox4.BorderRadius = 12;
            this.guna2GroupBox4.Controls.Add(this.lblMyNotesCount);
            this.guna2GroupBox4.Controls.Add(this.guna2PictureBox2);
            this.guna2GroupBox4.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.guna2GroupBox4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(77)))), ((int)(((byte)(75)))));
            this.guna2GroupBox4.Margin = new System.Windows.Forms.Padding(5);
            this.guna2GroupBox4.Name = "guna2GroupBox4";
            this.guna2GroupBox4.Text = "      Gelen Notlarım";

            this.lblMyNotesCount.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblMyNotesCount.BackColor = System.Drawing.Color.White;
            this.lblMyNotesCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblMyNotesCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(54)))));
            this.lblMyNotesCount.Location = new System.Drawing.Point(0, 40);
            this.lblMyNotesCount.Name = "lblMyNotesCount";
            this.lblMyNotesCount.Size = new System.Drawing.Size(210, 70);
            this.lblMyNotesCount.Text = "0";
            this.lblMyNotesCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.guna2PictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox2.Image")));
            this.guna2PictureBox2.Location = new System.Drawing.Point(12, 8);
            this.guna2PictureBox2.Name = "guna2PictureBox2";
            this.guna2PictureBox2.Size = new System.Drawing.Size(22, 22);
            this.guna2PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            // 
            // dgvRecentTasks (VERİTABANINDAN DOLACAK TABLO)
            // 
            this.dgvRecentTasks.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRecentTasks.AllowUserToResizeRows = false;
            this.dgvRecentTasks.AllowUserToResizeColumns = false;
            this.dgvRecentTasks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvRecentTasks.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRecentTasks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRecentTasks.ColumnHeadersHeight = 40;
            this.dgvRecentTasks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRecentTasks.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvRecentTasks.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.dgvRecentTasks.Location = new System.Drawing.Point(20, 145);
            this.dgvRecentTasks.Name = "dgvRecentTasks";
            this.dgvRecentTasks.RowHeadersVisible = false;
            this.dgvRecentTasks.RowHeadersWidth = 51;
            this.dgvRecentTasks.RowTemplate.Height = 38;
            this.dgvRecentTasks.Size = new System.Drawing.Size(920, 595);
            this.dgvRecentTasks.TabIndex = 4;

            // 
            // pnlRightSidebar (SAĞ PANEL KAPSAYICI - EN ALTA KADAR UZANIR)
            // 
            this.pnlRightSidebar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRightSidebar.BackColor = System.Drawing.Color.White;
            this.pnlRightSidebar.BorderRadius = 12;
            this.pnlRightSidebar.Controls.Add(this.tblRightLayout);
            this.pnlRightSidebar.Location = new System.Drawing.Point(955, 15);
            this.pnlRightSidebar.Name = "pnlRightSidebar";
            this.pnlRightSidebar.Padding = new System.Windows.Forms.Padding(10);
            this.pnlRightSidebar.Size = new System.Drawing.Size(305, 725);
            this.pnlRightSidebar.TabIndex = 5;

            // 
            // tblRightLayout (HİZALAMAYI SAĞLAYAN ESNEK TABLELAYOUTPANEL)
            // 
            this.tblRightLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblRightLayout.ColumnCount = 1;
            this.tblRightLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblRightLayout.RowCount = 5;
            this.tblRightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tblRightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tblRightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tblRightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblRightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));

            this.tblRightLayout.Controls.Add(this.pnlProgressContainer, 0, 0);
            this.tblRightLayout.Controls.Add(this.pnlStatsContainer, 0, 1);
            this.tblRightLayout.Controls.Add(this.pnlUpcomingDeadlines, 0, 2);
            this.tblRightLayout.Controls.Add(this.pnlRecentActivity, 0, 3);
            this.tblRightLayout.Controls.Add(this.pnlSystemStatus, 0, 4);
            this.tblRightLayout.Location = new System.Drawing.Point(10, 10);
            this.tblRightLayout.Name = "tblRightLayout";
            this.tblRightLayout.Size = new System.Drawing.Size(285, 705);

            // 1. İlerleme Halka Konteyneri
            this.pnlProgressContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProgressContainer.Controls.Add(this.lblProgressTitle);
            this.pnlProgressContainer.Controls.Add(this.cpbTaskProgress);

            this.lblProgressTitle.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblProgressTitle.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(54)))));
            this.lblProgressTitle.Location = new System.Drawing.Point(60, 5);
            this.lblProgressTitle.Name = "lblProgressTitle";
            this.lblProgressTitle.Text = "Genel Tamamlanma";

            this.cpbTaskProgress.Controls.Add(this.lblProgressPercent);
            this.cpbTaskProgress.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(242)))));
            this.cpbTaskProgress.FillThickness = 12;
            this.cpbTaskProgress.Location = new System.Drawing.Point(65, 33);
            this.cpbTaskProgress.Name = "cpbTaskProgress";
            this.cpbTaskProgress.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.cpbTaskProgress.ProgressThickness = 12;
            this.cpbTaskProgress.Size = new System.Drawing.Size(140, 140);
            this.cpbTaskProgress.Value = 0;

            this.lblProgressPercent.Appearance.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblProgressPercent.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(54)))));
            this.lblProgressPercent.Location = new System.Drawing.Point(40, 50);
            this.lblProgressPercent.Name = "lblProgressPercent";
            this.lblProgressPercent.Text = "%0";

            // 2. Kategori Dağılım Paneli
            this.pnlStatsContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStatsContainer.Controls.Add(this.lblStatTitle);
            this.pnlStatsContainer.Controls.Add(this.lblStat1);
            this.pnlStatsContainer.Controls.Add(this.pbStat1);
            this.pnlStatsContainer.Controls.Add(this.lblStat2);
            this.pnlStatsContainer.Controls.Add(this.pbStat2);

            this.lblStatTitle.AutoSize = true;
            this.lblStatTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(54)))));
            this.lblStatTitle.Location = new System.Drawing.Point(5, 5);
            this.lblStatTitle.Text = "Kategori Dağılımı";

            this.lblStat1.AutoSize = true;
            this.lblStat1.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblStat1.ForeColor = System.Drawing.Color.Gray;
            this.lblStat1.Location = new System.Drawing.Point(5, 27);
            this.lblStat1.Text = "Geliştirme Oranı";

            this.pbStat1.BorderRadius = 4;
            this.pbStat1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.pbStat1.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(159)))), ((int)(((byte)(67)))));
            this.pbStat1.Location = new System.Drawing.Point(5, 45);
            this.pbStat1.Size = new System.Drawing.Size(265, 8);
            this.pbStat1.Value = 0;

            this.lblStat2.AutoSize = true;
            this.lblStat2.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblStat2.ForeColor = System.Drawing.Color.Gray;
            this.lblStat2.Location = new System.Drawing.Point(5, 60);
            this.lblStat2.Text = "Bug / Hata Oranı";

            this.pbStat2.BorderRadius = 4;
            this.pbStat2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.pbStat2.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(77)))), ((int)(((byte)(75)))));
            this.pbStat2.Location = new System.Drawing.Point(5, 78);
            this.pbStat2.Size = new System.Drawing.Size(265, 8);
            this.pbStat2.Value = 0;

            // 3. Öncelikli Görevler
            this.pnlUpcomingDeadlines.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlUpcomingDeadlines.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlUpcomingDeadlines.BorderRadius = 10;
            this.pnlUpcomingDeadlines.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.pnlUpcomingDeadlines.Controls.Add(this.lblUpcomingTitle);
            this.pnlUpcomingDeadlines.Controls.Add(this.lblUpcomingList);

            this.lblUpcomingTitle.AutoSize = true;
            this.lblUpcomingTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUpcomingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(54)))));
            this.lblUpcomingTitle.Location = new System.Drawing.Point(10, 8);
            this.lblUpcomingTitle.Text = "🎯 Öncelikli Görevler";

            this.lblUpcomingList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUpcomingList.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblUpcomingList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.lblUpcomingList.Location = new System.Drawing.Point(10, 32);
            this.lblUpcomingList.Size = new System.Drawing.Size(260, 80);
            this.lblUpcomingList.Text = "";

            // 4. Son Aktiviteler
            this.pnlRecentActivity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRecentActivity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlRecentActivity.BorderRadius = 10;
            this.pnlRecentActivity.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.pnlRecentActivity.Controls.Add(this.lblActivityTitle);
            this.pnlRecentActivity.Controls.Add(this.lblActivityList);

            this.lblActivityTitle.AutoSize = true;
            this.lblActivityTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblActivityTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(54)))));
            this.lblActivityTitle.Location = new System.Drawing.Point(10, 8);
            this.lblActivityTitle.Text = "⚡ Son Aktiviteler";

            this.lblActivityList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblActivityList.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblActivityList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.lblActivityList.Location = new System.Drawing.Point(10, 32);
            this.lblActivityList.Size = new System.Drawing.Size(260, 205);
            this.lblActivityList.Text = "";

            // 5. Sistem Durumu
            this.pnlSystemStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSystemStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlSystemStatus.BorderRadius = 10;
            this.pnlSystemStatus.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.pnlSystemStatus.Controls.Add(this.lblSystemTitle);
            this.pnlSystemStatus.Controls.Add(this.lblUserCount);

            this.lblSystemTitle.AutoSize = true;
            this.lblSystemTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSystemTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(54)))));
            this.lblSystemTitle.Location = new System.Drawing.Point(8, 12);
            this.lblSystemTitle.Text = "⚙️ Sistem Durumu:";

            this.lblUserCount.AutoSize = true;
            this.lblUserCount.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblUserCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.lblUserCount.Location = new System.Drawing.Point(135, 12);
            this.lblUserCount.Text = "0 Kayıtlı Kullanıcı";

            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1280, 760);

            // KONTROLLER
            this.Controls.Add(this.pnlRightSidebar);
            this.Controls.Add(this.dgvRecentTasks);
            this.Controls.Add(this.pnlTopCardsLayout);

            this.Name = "DashboardForm";
            this.Text = "DashboardForm";
            this.Load += new System.EventHandler(this.DashboardForm_Load);

            this.pnlTopCardsLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentTasks)).EndInit();
            this.pnlRightSidebar.ResumeLayout(false);
            this.tblRightLayout.ResumeLayout(false);
            this.pnlProgressContainer.ResumeLayout(false);
            this.pnlProgressContainer.PerformLayout();
            this.cpbTaskProgress.ResumeLayout(false);
            this.cpbTaskProgress.PerformLayout();
            this.pnlStatsContainer.ResumeLayout(false);
            this.pnlStatsContainer.PerformLayout();
            this.pnlUpcomingDeadlines.ResumeLayout(false);
            this.pnlUpcomingDeadlines.PerformLayout();
            this.pnlRecentActivity.ResumeLayout(false);
            this.pnlRecentActivity.PerformLayout();
            this.pnlSystemStatus.ResumeLayout(false);
            this.pnlSystemStatus.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        // Üst Taraf Elemanları
        private System.Windows.Forms.TableLayoutPanel pnlTopCardsLayout;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox1;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private System.Windows.Forms.Label lblTotalFeedbackCount;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox2;
        private System.Windows.Forms.Label lblDevRequestsCount;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox3;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox3;
        private System.Windows.Forms.Label lblBugReportCount;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox4;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox4;
        private System.Windows.Forms.Label lblMyNotesCount;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox2;

        // DataGridView
        private Guna.UI2.WinForms.Guna2DataGridView dgvRecentTasks;

        // Sağ Taraf Elemanları
        private Guna.UI2.WinForms.Guna2Panel pnlRightSidebar;
        private System.Windows.Forms.TableLayoutPanel tblRightLayout;
        private System.Windows.Forms.Panel pnlProgressContainer;
        private System.Windows.Forms.Panel pnlStatsContainer;
        private Guna.UI2.WinForms.Guna2CircleProgressBar cpbTaskProgress;
        private DevExpress.XtraEditors.LabelControl lblProgressPercent;
        private DevExpress.XtraEditors.LabelControl lblProgressTitle;
        private System.Windows.Forms.Label lblStatTitle;
        private System.Windows.Forms.Label lblStat1;
        private Guna.UI2.WinForms.Guna2ProgressBar pbStat1;
        private System.Windows.Forms.Label lblStat2;
        private Guna.UI2.WinForms.Guna2ProgressBar pbStat2;

        private Guna.UI2.WinForms.Guna2Panel pnlUpcomingDeadlines;
        private System.Windows.Forms.Label lblUpcomingTitle;
        private System.Windows.Forms.Label lblUpcomingList;

        private Guna.UI2.WinForms.Guna2Panel pnlRecentActivity;
        private System.Windows.Forms.Label lblActivityTitle;
        private System.Windows.Forms.Label lblActivityList;

        private Guna.UI2.WinForms.Guna2Panel pnlSystemStatus;
        private System.Windows.Forms.Label lblSystemTitle;
        private System.Windows.Forms.Label lblUserCount;
    }
}