using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using OnTrack.Helpers;

namespace OnTrack.Forms
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            // Modern tablo stilini uygula
            InitTableStyle();

            dgvRecentTasks.CellFormatting += DgvRecentTasks_CellFormatting;
            LoadDashboardData();
        }

        /// <summary>
        /// DataGridView modern görsel stilini tanımlar
        /// </summary>
        private void InitTableStyle()
        {
            if (dgvRecentTasks == null) return;

            // Tablonun genel arka planı ve çizgi renkleri
            dgvRecentTasks.BackgroundColor = Color.White;
            dgvRecentTasks.BorderStyle = BorderStyle.None;
            dgvRecentTasks.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRecentTasks.GridColor = Color.FromArgb(240, 242, 245);

            // Header (Başlık) Tasarımı - Koyu Modern Lacivert
            dgvRecentTasks.EnableHeadersVisualStyles = false;
            dgvRecentTasks.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(21, 25, 39);
            dgvRecentTasks.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRecentTasks.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvRecentTasks.ColumnHeadersHeight = 40;

            // Satır Renkleri ve Seçim Stilleri
            dgvRecentTasks.DefaultCellStyle.BackColor = Color.White;
            dgvRecentTasks.DefaultCellStyle.ForeColor = Color.FromArgb(45, 55, 72);
            dgvRecentTasks.DefaultCellStyle.SelectionBackColor = Color.FromArgb(237, 242, 247);
            dgvRecentTasks.DefaultCellStyle.SelectionForeColor = Color.FromArgb(45, 55, 72);
            dgvRecentTasks.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            dgvRecentTasks.RowTemplate.Height = 35;
        }

        private void LoadDashboardData()
        {
            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    // 1. ÜST KART SAYAÇLARI
                    SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Feedbacks", conn);
                    int totalFeedbacks = Convert.ToInt32(cmd1.ExecuteScalar() ?? 0);
                    if (lblTotalFeedbackCount != null) lblTotalFeedbackCount.Text = totalFeedbacks.ToString();

                    SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Feedbacks WHERE Type = 'Geliştirme'", conn);
                    int devCount = Convert.ToInt32(cmd2.ExecuteScalar() ?? 0);
                    if (lblDevRequestsCount != null) lblDevRequestsCount.Text = devCount.ToString();

                    SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Feedbacks WHERE Type IN ('Bug', 'Hata')", conn);
                    int bugCount = Convert.ToInt32(cmd3.ExecuteScalar() ?? 0);
                    if (lblBugReportCount != null) lblBugReportCount.Text = bugCount.ToString();

                    int currentUserId = UserSession.CurrentUserID;
                    SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM Notes WHERE ReceiverUserId = @userId", conn);
                    cmd4.Parameters.AddWithValue("@userId", currentUserId);
                    if (lblMyNotesCount != null) lblMyNotesCount.Text = (cmd4.ExecuteScalar() ?? 0).ToString();

                    // 2. GELİŞTİRME İLERLEMESİ (% Barı)
                    string totalQuery = "SELECT (SELECT COUNT(*) FROM Feedbacks) + (SELECT COUNT(*) FROM Notes)";
                    SqlCommand cmdTotalAll = new SqlCommand(totalQuery, conn);
                    int totalTasks = Convert.ToInt32(cmdTotalAll.ExecuteScalar() ?? 0);

                    string completedQuery = @"
                        SELECT 
                            (SELECT COUNT(*) FROM Feedbacks WHERE Status = 'Tamamlandı') + 
                            (SELECT COUNT(*) FROM Notes WHERE Status = 'Tamamlandı')";

                    SqlCommand cmdCompletedAll = new SqlCommand(completedQuery, conn);
                    int completedTasks = Convert.ToInt32(cmdCompletedAll.ExecuteScalar() ?? 0);

                    int percentage = totalTasks > 0 ? (completedTasks * 100) / totalTasks : 0;

                    if (cpbTaskProgress != null) cpbTaskProgress.Value = percentage;
                    if (lblProgressPercent != null) lblProgressPercent.Text = $"%{percentage}";

                    // 3. KATEGORİ DAĞILIMI (Dinamik Yüzdeler)
                    if (totalFeedbacks > 0)
                    {
                        if (pbStat1 != null) pbStat1.Value = (devCount * 100) / totalFeedbacks;
                        if (pbStat2 != null) pbStat2.Value = (bugCount * 100) / totalFeedbacks;
                    }

                    // 4. SAĞ ALT: Aktif Kullanıcı Sayısı / Sistem Bilgisi
                    SqlCommand cmdUsers = new SqlCommand("SELECT COUNT(*) FROM Users", conn);
                    int totalUsers = Convert.ToInt32(cmdUsers.ExecuteScalar() ?? 0);
                    if (lblUserCount != null) lblUserCount.Text = $"{totalUsers} Kayıtlı Kullanıcı";

                    // 5. DATAGRID
                    string query = @"
                        SELECT TOP 15
                            'Geri Bildirim' AS [Kaynak],
                            Title AS [Görev Adı], 
                            Type AS [Öncelik / Tür], 
                            ISNULL(CreatedBy, 'Sistem') AS [Atanan / İleten], 
                            ISNULL(Status, 'Yeni') AS [Durum]
                        FROM Feedbacks

                        UNION ALL

                        SELECT TOP 15
                            'Not' AS [Kaynak],
                            Title AS [Görev Adı], 
                            'Kişisel / Ekip' AS [Öncelik / Tür], 
                            ISNULL(u.FullName, CAST(n.SenderUserId AS NVARCHAR(50))) AS [Atanan / İleten], 
                            ISNULL(n.Status, 'Beklemede') AS [Durum]
                        FROM Notes n
                        LEFT JOIN Users u ON n.SenderUserId = u.UserID";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dgvRecentTasks != null)
                    {
                        dgvRecentTasks.DataSource = dt;
                        dgvRecentTasks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }

                    // 6. SAĞ PANEL DOLDURULUYOR (Değişken adları seninkiyle eşleştirildi: lblUpcomingList & lblActivityList)
                    LoadPriorityTasks(conn);
                    LoadRecentActivities(conn);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dashboard verileri yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Sağ Panel: Henüz tamamlanmamış acil / öncelikli görevleri çeker
        /// </summary>
        private void LoadPriorityTasks(SqlConnection conn)
        {
            if (lblUpcomingList == null) return;

            string priorityQuery = @"
                SELECT TOP 4 Title, Type 
                FROM Feedbacks 
                WHERE ISNULL(Status, '') != 'Tamamlandı'
                ORDER BY FeedbackID DESC";

            string resultText = "";
            using (SqlCommand cmd = new SqlCommand(priorityQuery, conn))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    string title = reader["Title"].ToString();
                    string type = reader["Type"].ToString();
                    resultText += $"• [{type}] {title}\n";
                }
            }

            lblUpcomingList.Text = string.IsNullOrEmpty(resultText) ? "Öncelikli görev bulunmuyor." : resultText.TrimEnd();
        }

        /// <summary>
        /// Sağ Panel: Sistemdeki son hareketleri çeker
        /// </summary>
        private void LoadRecentActivities(SqlConnection conn)
        {
            if (lblActivityList == null) return;

            string activityQuery = @"
                SELECT TOP 4 Title, CreatedBy, ISNULL(Status, 'Yeni') AS Status 
                FROM Feedbacks 
                ORDER BY FeedbackID DESC";

            string resultText = "";
            using (SqlCommand cmd = new SqlCommand(activityQuery, conn))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    string title = reader["Title"].ToString();
                    string user = reader["CreatedBy"].ToString();
                    if (string.IsNullOrEmpty(user)) user = "Sistem";

                    resultText += $"⚡ {user}: {title}\n";
                }
            }

            lblActivityList.Text = string.IsNullOrEmpty(resultText) ? "Son aktivite yok." : resultText.TrimEnd();
        }

        private void DgvRecentTasks_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvRecentTasks.Columns[e.ColumnIndex].Name == "Durum" && e.Value != null)
            {
                string status = e.Value.ToString();
                e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                switch (status)
                {
                    case "Tamamlandı":
                        e.CellStyle.BackColor = Color.FromArgb(220, 252, 231);
                        e.CellStyle.ForeColor = Color.FromArgb(21, 128, 61);
                        break;
                    case "Devam Ediyor":
                        e.CellStyle.BackColor = Color.FromArgb(254, 243, 199);
                        e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9);
                        break;
                    case "Yeni":
                        e.CellStyle.BackColor = Color.FromArgb(224, 242, 254);
                        e.CellStyle.ForeColor = Color.FromArgb(14, 116, 144);
                        break;
                    case "Beklemede":
                        e.CellStyle.BackColor = Color.FromArgb(241, 245, 249);
                        e.CellStyle.ForeColor = Color.FromArgb(71, 85, 105);
                        break;
                }
            }

            if (dgvRecentTasks.Columns[e.ColumnIndex].Name == "Kaynak" && e.Value != null)
            {
                e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                if (e.Value.ToString() == "Not")
                    e.CellStyle.ForeColor = Color.FromArgb(142, 68, 173);
                else
                    e.CellStyle.ForeColor = Color.FromArgb(52, 152, 219);
            }
        }
    }
}