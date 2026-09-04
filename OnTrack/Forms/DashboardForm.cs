using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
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
            InitTableStyle();

            if (dgvRecentTasks != null)
                dgvRecentTasks.CellFormatting += DgvRecentTasks_CellFormatting;

            LoadDashboardData();

            LoadMonthlyTrendChart();
            LoadWorkloadChart();
            LoadCategoryPieChart();
        }

        private void InitTableStyle()
        {
            if (dgvRecentTasks == null) return;

            dgvRecentTasks.BackgroundColor = Color.White;
            dgvRecentTasks.BorderStyle = BorderStyle.None;
            dgvRecentTasks.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRecentTasks.GridColor = Color.FromArgb(240, 242, 245);

            dgvRecentTasks.EnableHeadersVisualStyles = false;
            dgvRecentTasks.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(21, 25, 39);
            dgvRecentTasks.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRecentTasks.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvRecentTasks.ColumnHeadersHeight = 40;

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

                    int currentUserId = UserSession.CurrentUserID;
                    string currentUserName = UserSession.CurrentFullName ?? UserSession.CurrentUsername;

                    // --- ADMIN KONTROLÜ ---
                    // UserSession üzerinden RoleID (1=Admin) veya RoleName kontrol edilir
                    bool isAdmin = (UserSession.CurrentRoleID == 1) ||
                                   string.Equals(UserSession.CurrentRoleName, "Admin", StringComparison.OrdinalIgnoreCase);

                    // 1. GERİ BİLDİRİM FİLTRESİ:
                    // Admin ise (1=1) yani HEPSİNİ görsün.
                    // Normal kullanıcı ise kendi açtıklarını, kendisine atananları veya atanmamışları görsün.
                    string fbUserFilter = isAdmin
                        ? "(1 = 1)"
                        : @"(
                            f.CreatedBy = @userName 
                            OR f.AssignedToUserId = @userId 
                            OR f.AssignedToUserId IS NULL
                          )";

                    // 2. NOTLAR FİLTRESİ (Gizlilik Korunuyor):
                    // Admin olsa dahi sadece kendisine ait veya ona gönderilen notları görebilir.
                    string noteUserFilter = @"(
                        n.SenderUserId = @userId 
                        OR n.ReceiverUserId = @userId 
                        OR (n.ReceiverUserId IS NULL AND n.SenderUserId = @userId)
                    )";

                    // --- 1. ÜST KART SAYAÇLARI ---
                    SqlCommand cmd1 = new SqlCommand($"SELECT COUNT(*) FROM Feedbacks f WHERE {fbUserFilter}", conn);
                    cmd1.Parameters.AddWithValue("@userName", currentUserName ?? "");
                    cmd1.Parameters.AddWithValue("@userId", currentUserId);
                    int totalFeedbacks = Convert.ToInt32(cmd1.ExecuteScalar() ?? 0);
                    if (lblTotalFeedbackCount != null) lblTotalFeedbackCount.Text = totalFeedbacks.ToString();

                    SqlCommand cmd2 = new SqlCommand($"SELECT COUNT(*) FROM Feedbacks f WHERE f.Type = 'Geliştirme' AND {fbUserFilter}", conn);
                    cmd2.Parameters.AddWithValue("@userName", currentUserName ?? "");
                    cmd2.Parameters.AddWithValue("@userId", currentUserId);
                    int devCount = Convert.ToInt32(cmd2.ExecuteScalar() ?? 0);
                    if (lblDevRequestsCount != null) lblDevRequestsCount.Text = devCount.ToString();

                    SqlCommand cmd3 = new SqlCommand($"SELECT COUNT(*) FROM Feedbacks f WHERE f.Type IN ('Bug', 'Hata') AND {fbUserFilter}", conn);
                    cmd3.Parameters.AddWithValue("@userName", currentUserName ?? "");
                    cmd3.Parameters.AddWithValue("@userId", currentUserId);
                    int bugCount = Convert.ToInt32(cmd3.ExecuteScalar() ?? 0);
                    if (lblBugReportCount != null) lblBugReportCount.Text = bugCount.ToString();

                    SqlCommand cmd4 = new SqlCommand($"SELECT COUNT(*) FROM Notes n WHERE {noteUserFilter}", conn);
                    cmd4.Parameters.AddWithValue("@userId", currentUserId);
                    int notesCount = Convert.ToInt32(cmd4.ExecuteScalar() ?? 0);
                    if (lblMyNotesCount != null) lblMyNotesCount.Text = notesCount.ToString();

                    // --- 2. TOPLAM GÖREV SAYISI ---
                    string totalQuery = $@"
                        SELECT 
                            (SELECT COUNT(*) FROM Feedbacks f WHERE {fbUserFilter}) + 
                            (SELECT COUNT(*) FROM Notes n WHERE {noteUserFilter})";

                    SqlCommand cmdTotalAll = new SqlCommand(totalQuery, conn);
                    cmdTotalAll.Parameters.AddWithValue("@userId", currentUserId);
                    cmdTotalAll.Parameters.AddWithValue("@userName", currentUserName ?? "");
                    int totalTasks = Convert.ToInt32(cmdTotalAll.ExecuteScalar() ?? 0);

                    // --- 3. DURUMLARA GÖRE SAYAÇLAR ---
                    string completedQuery = $@"
                        SELECT 
                            (SELECT COUNT(*) FROM Feedbacks f WHERE f.Status = 'Tamamlandı' AND {fbUserFilter}) + 
                            (SELECT COUNT(*) FROM Notes n WHERE n.Status = 'Tamamlandı' AND {noteUserFilter})";
                    SqlCommand cmdCompleted = new SqlCommand(completedQuery, conn);
                    cmdCompleted.Parameters.AddWithValue("@userId", currentUserId);
                    cmdCompleted.Parameters.AddWithValue("@userName", currentUserName ?? "");
                    int completedTasks = Convert.ToInt32(cmdCompleted.ExecuteScalar() ?? 0);

                    string inProgressQuery = $@"
                        SELECT 
                            (SELECT COUNT(*) FROM Feedbacks f WHERE f.Status = 'Devam Ediyor' AND {fbUserFilter}) + 
                            (SELECT COUNT(*) FROM Notes n WHERE n.Status = 'Devam Ediyor' AND {noteUserFilter})";
                    SqlCommand cmdInProgress = new SqlCommand(inProgressQuery, conn);
                    cmdInProgress.Parameters.AddWithValue("@userId", currentUserId);
                    cmdInProgress.Parameters.AddWithValue("@userName", currentUserName ?? "");
                    int inProgressTasks = Convert.ToInt32(cmdInProgress.ExecuteScalar() ?? 0);

                    string pendingQuery = $@"
                        SELECT 
                            (SELECT COUNT(*) FROM Feedbacks f WHERE (f.Status IN ('Yeni', 'Beklemede') OR f.Status IS NULL) AND {fbUserFilter}) + 
                            (SELECT COUNT(*) FROM Notes n WHERE (n.Status IN ('Yeni', 'Beklemede') OR n.Status IS NULL) AND {noteUserFilter})";
                    SqlCommand cmdPending = new SqlCommand(pendingQuery, conn);
                    cmdPending.Parameters.AddWithValue("@userId", currentUserId);
                    cmdPending.Parameters.AddWithValue("@userName", currentUserName ?? "");
                    int pendingTasks = Convert.ToInt32(cmdPending.ExecuteScalar() ?? 0);

                    // --- 4. DAİRESEL GENEL İLERLEME BAR ---
                    int percentage = totalTasks > 0 ? (completedTasks * 100) / totalTasks : 0;
                    if (cpbTaskProgress != null) cpbTaskProgress.Value = percentage;
                    if (lblProgressPercent != null) lblProgressPercent.Text = $"%{percentage}";

                    // --- 5. DURUM DAĞILIMI PROGRESS BARLARI ---
                    if (totalTasks > 0)
                    {
                        int compPct = (completedTasks * 100) / totalTasks;
                        if (pbStat1 != null) pbStat1.Value = compPct;
                        if (lblStat1Val != null) lblStat1Val.Text = $"%{compPct} ({completedTasks}/{totalTasks})";

                        int progPct = (inProgressTasks * 100) / totalTasks;
                        if (pbStat2 != null) pbStat2.Value = progPct;
                        if (lblStat2Val != null) lblStat2Val.Text = $"%{progPct} ({inProgressTasks}/{totalTasks})";

                        int pendPct = 100 - (compPct + progPct);
                        if (pbStat3 != null) pbStat3.Value = Math.Max(0, pendPct);
                        if (lblStat3Val != null) lblStat3Val.Text = $"%{pendPct} ({pendingTasks}/{totalTasks})";
                    }

                    // --- 6. KULLANICI SAYISI ---
                    SqlCommand cmdUsers = new SqlCommand("SELECT COUNT(*) FROM Users", conn);
                    int totalUsers = Convert.ToInt32(cmdUsers.ExecuteScalar() ?? 0);
                    if (lblUserCount != null) lblUserCount.Text = $"{totalUsers} Kayıtlı Kullanıcı";

                    // --- 7. DATAGRIDVIEW BİRLEŞİK SORGUSU ---
                    string query = $@"
                    SELECT TOP 15 * FROM (
                        SELECT 
                            'Geri Bildirim' AS [Kaynak],
                            f.Title AS [Görev Adı], 
                            f.Type AS [Öncelik / Tür], 
                            ISNULL(f.CreatedBy, 'Sistem') AS [Ekleyen / Gönderen],
                            ISNULL(uAssigned.FullName, 'Atanmadı') AS [Alıcı / Atanan],
                            ISNULL(f.Status, 'Yeni') AS [Durum],
                            f.FeedbackID AS ID
                        FROM Feedbacks f
                        LEFT JOIN Users uAssigned ON f.AssignedToUserId = uAssigned.UserID
                        WHERE {fbUserFilter}

                        UNION ALL

                        SELECT 
                            'Not' AS [Kaynak],
                            n.Title AS [Görev Adı], 
                            'Kişisel / Ekip' AS [Öncelik / Tür], 
                            ISNULL(uSender.FullName, 'Sistem') AS [Ekleyen / Gönderen],
                            ISNULL(uRec.FullName, 'Kişisel Not') AS [Alıcı / Atanan],
                            ISNULL(n.Status, 'Beklemede') AS [Durum],
                            n.NoteID AS ID
                        FROM Notes n
                        LEFT JOIN Users uSender ON n.SenderUserId = uSender.UserID
                        LEFT JOIN Users uRec ON n.ReceiverUserId = uRec.UserID
                        WHERE {noteUserFilter}
                    ) CombinedTasks
                    ORDER BY ID DESC";

                    SqlCommand cmdGrid = new SqlCommand(query, conn);
                    cmdGrid.Parameters.AddWithValue("@userId", currentUserId);
                    cmdGrid.Parameters.AddWithValue("@userName", currentUserName ?? "");

                    SqlDataAdapter da = new SqlDataAdapter(cmdGrid);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dgvRecentTasks != null)
                    {
                        dgvRecentTasks.DataSource = dt;
                        if (dgvRecentTasks.Columns["ID"] != null)
                            dgvRecentTasks.Columns["ID"].Visible = false;

                        dgvRecentTasks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }

                    LoadPriorityTasks(conn, currentUserName, currentUserId, fbUserFilter);
                    LoadRecentActivities(conn, currentUserName, currentUserId, fbUserFilter);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dashboard verileri yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMonthlyTrendChart()
        {
            try
            {
                string query = @"SELECT 
                            ISNULL(CONVERT(VARCHAR(10), CreatedAt, 104), 'Tarihsiz') AS Tarih, 
                            COUNT(*) AS ToplamKayit
                         FROM Feedbacks 
                         GROUP BY ISNULL(CONVERT(VARCHAR(10), CreatedAt, 104), 'Tarihsiz')
                         ORDER BY MIN(CreatedAt) ASC";

                DataTable dt = DbHelper.ExecuteQuery(query);

                if (chartTrend != null)
                {
                    chartTrend.BringToFront();
                    chartTrend.Series.Clear();
                    chartTrend.Titles.Clear();
                    chartTrend.Legends.Clear();

                    Title title = chartTrend.Titles.Add("Günlük Bildirim Akışı (Trend)");
                    title.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    title.ForeColor = Color.FromArgb(45, 55, 72);

                    if (chartTrend.ChartAreas.Count > 0)
                    {
                        var area = chartTrend.ChartAreas[0];
                        area.AxisX.MajorGrid.LineColor = Color.FromArgb(240, 242, 245);
                        area.AxisY.MajorGrid.LineColor = Color.FromArgb(240, 242, 245);
                        area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8F);
                        area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8F);
                        area.AxisY.Interval = 1;
                        area.AxisY.LabelStyle.Format = "0";
                        area.AxisX.Interval = 1;
                    }

                    Series series = new Series("BildirimTrendi")
                    {
                        ChartType = SeriesChartType.SplineArea,
                        Color = Color.FromArgb(128, 46, 204, 113),
                        BorderColor = Color.FromArgb(39, 174, 96),
                        BorderWidth = 3,
                        IsValueShownAsLabel = true,
                        Font = new Font("Segoe UI", 8F, FontStyle.Bold)
                    };

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            string rawTarih = row["Tarih"]?.ToString() ?? "Tarihsiz";

                            string tarih = rawTarih;
                            if (DateTime.TryParse(rawTarih, out DateTime parsedDate))
                            {
                                tarih = parsedDate.ToString("dd.MM");
                            }
                            else if (rawTarih.Length >= 5 && rawTarih != "Tarihsiz")
                            {
                                tarih = rawTarih.Substring(0, 5);
                            }

                            int sayi = row["ToplamKayit"] != DBNull.Value ? Convert.ToInt32(row["ToplamKayit"]) : 0;
                            series.Points.AddXY(tarih, sayi);
                        }
                    }
                    else
                    {
                        series.Points.AddXY("Veri Yok", 0);
                    }

                    chartTrend.Series.Add(series);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("chartTrend yüklenirken hata: " + ex.Message);
            }
        }

        private void LoadWorkloadChart()
        {
            try
            {
                string query = @"SELECT 
                                    ISNULL(u.FullName, 'Kişisel Not') AS Kullanici, 
                                    COUNT(*) AS Sayi 
                                 FROM Notes n
                                 LEFT JOIN Users u ON n.ReceiverUserId = u.UserID
                                 GROUP BY u.FullName";

                DataTable dt = DbHelper.ExecuteQuery(query);

                Chart chartWorkload = this.chartWorkload ?? (this.Controls.Find("chartWorkload", true).Length > 0 ? this.Controls.Find("chartWorkload", true)[0] as Chart : null);

                if (chartWorkload != null)
                {
                    chartWorkload.Series.Clear();
                    chartWorkload.Titles.Clear();
                    chartWorkload.Legends.Clear();

                    Title title = chartWorkload.Titles.Add("Ekip İş Yükü Dağılımı (Notlar)");
                    title.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    title.ForeColor = Color.FromArgb(45, 55, 72);

                    if (chartWorkload.ChartAreas.Count > 0)
                    {
                        var area = chartWorkload.ChartAreas[0];
                        area.AxisX.MajorGrid.LineColor = Color.FromArgb(240, 242, 245);
                        area.AxisY.MajorGrid.LineColor = Color.FromArgb(240, 242, 245);
                        area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8F);
                        area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8F);
                        area.AxisX.Interval = 1;
                        area.AxisY.Interval = 1;
                        area.AxisX.LabelStyle.Format = "0";
                        area.AxisY.LabelStyle.Format = "0";
                    }

                    Series series = new Series("İş Yükü")
                    {
                        ChartType = SeriesChartType.Bar,
                        Color = Color.FromArgb(52, 152, 219),
                        IsValueShownAsLabel = true,
                        Font = new Font("Segoe UI", 8F, FontStyle.Bold)
                    };

                    foreach (DataRow row in dt.Rows)
                    {
                        string user = row["Kullanici"]?.ToString() ?? "Kişisel Not";
                        int sayi = row["Sayi"] != DBNull.Value ? Convert.ToInt32(row["Sayi"]) : 0;
                        series.Points.AddXY(user, sayi);
                    }

                    chartWorkload.Series.Add(series);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("chartWorkload yüklenirken hata: " + ex.Message);
            }
        }

        private void LoadCategoryPieChart()
        {
            try
            {
                string query = @"SELECT Type AS Tur, COUNT(*) AS Sayi 
                                FROM Feedbacks 
                                GROUP BY Type";

                DataTable dt = DbHelper.ExecuteQuery(query);

                Chart chartCategory = this.chartCategory ?? (this.Controls.Find("chartCategory", true).Length > 0 ? this.Controls.Find("chartCategory", true)[0] as Chart : null);

                if (chartCategory != null)
                {
                    chartCategory.Series.Clear();
                    chartCategory.Titles.Clear();

                    Title title = chartCategory.Titles.Add("Geri Bildirim Tür Dağılımı");
                    title.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    title.ForeColor = Color.FromArgb(45, 55, 72);

                    Series series = new Series("Kategoriler")
                    {
                        ChartType = SeriesChartType.Doughnut,
                        IsValueShownAsLabel = true,
                        Label = "#VALX (#VAL)",
                        Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
                    };

                    series["DoughnutRadius"] = "60";

                    foreach (DataRow row in dt.Rows)
                    {
                        string tur = row["Tur"]?.ToString() ?? "Diğer";
                        int sayi = row["Sayi"] != DBNull.Value ? Convert.ToInt32(row["Sayi"]) : 0;
                        series.Points.AddXY(tur, sayi);
                    }

                    chartCategory.Palette = ChartColorPalette.BrightPastel;
                    chartCategory.Series.Add(series);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("chartCategory yüklenirken hata: " + ex.Message);
            }
        }

        private void LoadPriorityTasks(SqlConnection conn, string userName, int userId, string fbUserFilter)
        {
            if (lblUpcomingList == null) return;

            string priorityQuery = $@"
                SELECT TOP 4 f.Title, f.Type 
                FROM Feedbacks f 
                WHERE ISNULL(f.Status, '') != 'Tamamlandı' 
                  AND {fbUserFilter}
                ORDER BY f.FeedbackID DESC";

            string resultText = "";
            using (SqlCommand cmd = new SqlCommand(priorityQuery, conn))
            {
                cmd.Parameters.AddWithValue("@userName", userName ?? "");
                cmd.Parameters.AddWithValue("@userId", userId);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string title = reader["Title"].ToString();
                        string type = reader["Type"].ToString();
                        resultText += $"• [{type}] {title}\n";
                    }
                }
            }

            lblUpcomingList.Text = string.IsNullOrEmpty(resultText) ? "Öncelikli görev bulunmuyor." : resultText.TrimEnd();
        }

        private void LoadRecentActivities(SqlConnection conn, string userName, int userId, string fbUserFilter)
        {
            if (lblActivityList == null) return;

            string activityQuery = $@"
                SELECT TOP 4 f.Title, f.CreatedBy, ISNULL(f.Status, 'Yeni') AS Status 
                FROM Feedbacks f 
                WHERE {fbUserFilter}
                ORDER BY f.FeedbackID DESC";

            string resultText = "";
            using (SqlCommand cmd = new SqlCommand(activityQuery, conn))
            {
                cmd.Parameters.AddWithValue("@userName", userName ?? "");
                cmd.Parameters.AddWithValue("@userId", userId);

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