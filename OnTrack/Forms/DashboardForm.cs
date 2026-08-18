using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting; 
using DevExpress.XtraEditors;
using OnTrack.Helpers;

namespace OnTrack.Forms
{
    public partial class DashboardForm : Form
    {
        // Dashboard formunun bileşenlerini ilklendirir.
        public DashboardForm()
        {
            InitializeComponent();
        }

        // Form yüklendiğinde tablo stillerini uygular, sayaçları doldurur ve grafiklerin yüklenmesini tetikler.
        private void DashboardForm_Load(object sender, EventArgs e)
        {
            // Modern tablo stilini uygula
            InitTableStyle();

            if (dgvRecentTasks != null)
                dgvRecentTasks.CellFormatting += DgvRecentTasks_CellFormatting;

            // Dashboard Sayaçlarını ve Tabloyu Yükle
            LoadDashboardData();

           
            LoadMonthlyTrendChart();  // Sol Grafik (Günlük/Aylık Trend)
            LoadWorkloadChart();      // Orta Grafik (İş Yükü Dağılımı)
            LoadCategoryPieChart();   // Sağ Grafik (Kategori/Tür Dağılımı)
        }

        // DataGridView tablosunun font, renk ve başlık gibi modern görsel stillerini tanımlar.
        private void InitTableStyle()
        {
            if (dgvRecentTasks == null) return;

            // Tablonun genel arka planı ve çizgi renkleri
            dgvRecentTasks.BackgroundColor = Color.White;
            dgvRecentTasks.BorderStyle = BorderStyle.None;
            dgvRecentTasks.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRecentTasks.GridColor = Color.FromArgb(240, 242, 245);

            // Header Tasarımı - Koyu Modern Lacivert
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

        // Veritabanından bildirim, not ve kullanıcı sayılarını çeker; kart sayaçlarını, ilerleme barlarını ve son görevler tablosunu doldurur.
        // Veritabanından bildirim, not ve kullanıcı sayılarını çeker; kart sayaçlarını, ilerleme barlarını ve son görevler tablosunu doldurur.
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

                    // --- GELEN NOTLARIM DÜZELTMESİ ---
                    // Diğer kartlar gibi sistemdeki TÜM notları saymak isterseniz bu sorguyu kullanın:
                    SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM Notes", conn);

                    // EĞER sadece aktif kullanıcıya gelen/oluşturulan notlar sayılacaksa üstteki satırı yorum satırı yapıp altındakileri kullanabilirsiniz:
                    // int currentUserId = UserSession.CurrentUserID;
                    // SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM Notes WHERE ReceiverUserId = @userId OR SenderUserId = @userId OR ReceiverUserId IS NULL", conn);
                    // cmd4.Parameters.AddWithValue("@userId", currentUserId);

                    int notesCount = Convert.ToInt32(cmd4.ExecuteScalar() ?? 0);
                    if (lblMyNotesCount != null) lblMyNotesCount.Text = notesCount.ToString();

                    // 2. TOPLAM GÖREV SAYISI (Feedbacks + Notes)
                    string totalQuery = "SELECT (SELECT COUNT(*) FROM Feedbacks) + (SELECT COUNT(*) FROM Notes)";
                    SqlCommand cmdTotalAll = new SqlCommand(totalQuery, conn);
                    int totalTasks = Convert.ToInt32(cmdTotalAll.ExecuteScalar() ?? 0);

                    // 3. DURUMLARA GÖRE TOPLAM SAYILAR (Feedbacks + Notes)
                    string completedQuery = @"
                SELECT 
                    (SELECT COUNT(*) FROM Feedbacks WHERE Status = 'Tamamlandı') + 
                    (SELECT COUNT(*) FROM Notes WHERE Status = 'Tamamlandı')";
                    SqlCommand cmdCompleted = new SqlCommand(completedQuery, conn);
                    int completedTasks = Convert.ToInt32(cmdCompleted.ExecuteScalar() ?? 0);

                    string inProgressQuery = @"
                SELECT 
                    (SELECT COUNT(*) FROM Feedbacks WHERE Status = 'Devam Ediyor') + 
                    (SELECT COUNT(*) FROM Notes WHERE Status = 'Devam Ediyor')";
                    SqlCommand cmdInProgress = new SqlCommand(inProgressQuery, conn);
                    int inProgressTasks = Convert.ToInt32(cmdInProgress.ExecuteScalar() ?? 0);

                    string pendingQuery = @"
                SELECT 
                    (SELECT COUNT(*) FROM Feedbacks WHERE Status IN ('Yeni', 'Beklemede') OR Status IS NULL) + 
                    (SELECT COUNT(*) FROM Notes WHERE Status IN ('Yeni', 'Beklemede') OR Status IS NULL)";
                    SqlCommand cmdPending = new SqlCommand(pendingQuery, conn);
                    int pendingTasks = Convert.ToInt32(cmdPending.ExecuteScalar() ?? 0);

                    // 4. DAİRESEL GENEL İLERLEME BAR (% Tamamlanan Oranı)
                    int percentage = totalTasks > 0 ? (completedTasks * 100) / totalTasks : 0;
                    if (cpbTaskProgress != null) cpbTaskProgress.Value = percentage;
                    if (lblProgressPercent != null) lblProgressPercent.Text = $"%{percentage}";

                    // 5. DURUM DAĞILIMI PROGRESS BARLARI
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
                    else
                    {
                        if (pbStat1 != null) pbStat1.Value = 0;
                        if (lblStat1Val != null) lblStat1Val.Text = "%0 (0/0)";

                        if (pbStat2 != null) pbStat2.Value = 0;
                        if (lblStat2Val != null) lblStat2Val.Text = "%0 (0/0)";

                        if (pbStat3 != null) pbStat3.Value = 0;
                        if (lblStat3Val != null) lblStat3Val.Text = "%0 (0/0)";
                    }

                    // 6. SAĞ ALT: Aktif Kullanıcı Sayısı
                    SqlCommand cmdUsers = new SqlCommand("SELECT COUNT(*) FROM Users", conn);
                    int totalUsers = Convert.ToInt32(cmdUsers.ExecuteScalar() ?? 0);
                    if (lblUserCount != null) lblUserCount.Text = $"{totalUsers} Kayıtlı Kullanıcı";

                    // 7. DATAGRID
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

                    // 8. SAĞ PANEL DOLDURULUYOR
                    LoadPriorityTasks(conn);
                    LoadRecentActivities(conn);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dashboard verileri yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Gün bazlı geri bildirim sayılarını veritabanından çekerek sol taraftaki kıvrımlı alan (SplineArea) trend grafiğini oluşturur.
        // Gün bazlı geri bildirim sayılarını veritabanından çekerek sol taraftaki kıvrımlı alan (SplineArea) trend grafiğini oluşturur.
        private void LoadMonthlyTrendChart()
        {
            try
            {
                // 1. Gerçek CreatedAt kolonunu gün bazında gruplayıp sıralıyoruz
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

                    // Grafik Başlığı
                    Title title = chartTrend.Titles.Add("Günlük Bildirim Akışı (Trend)");
                    title.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    title.ForeColor = Color.FromArgb(45, 55, 72);

                    // Eksen Ayarları
                    if (chartTrend.ChartAreas.Count > 0)
                    {
                        var area = chartTrend.ChartAreas[0];
                        area.AxisX.MajorGrid.LineColor = Color.FromArgb(240, 242, 245);
                        area.AxisY.MajorGrid.LineColor = Color.FromArgb(240, 242, 245);
                        area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8F);
                        area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8F);

                        // Y Ekseninde Küsüratları Kilitle (1, 2, 3...)
                        area.AxisY.Interval = 1;
                        area.AxisY.LabelStyle.Format = "0";

                        // X Eksenindeki her tarihin gösterilmesini sağla
                        area.AxisX.Interval = 1;
                    }

                    // Çizgi / Yumuşak Alan Grafiği Serisi
                    Series series = new Series("BildirimTrendi")
                    {
                        ChartType = SeriesChartType.SplineArea, // Zaman trendi için kıvrımlı alan grafiği
                        Color = Color.FromArgb(128, 46, 204, 113), // Yarı saydam tatlı bir yeşil
                        BorderColor = Color.FromArgb(39, 174, 96), // Koyu yeşil çerçeve çizgisi
                        BorderWidth = 3,
                        IsValueShownAsLabel = true,
                        Font = new Font("Segoe UI", 8F, FontStyle.Bold)
                    };

                    // Verileri doldurma
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            string rawTarih = row["Tarih"]?.ToString() ?? "Tarihsiz";

                            // Tarihten yıl kısmını temizleyip sadece Gün.Ay (dd.MM) formatını alıyoruz
                            string tarih = rawTarih;
                            if (DateTime.TryParse(rawTarih, out DateTime parsedDate))
                            {
                                tarih = parsedDate.ToString("dd.MM");
                            }
                            else if (rawTarih.Length >= 5 && rawTarih != "Tarihsiz")
                            {
                                tarih = rawTarih.Substring(0, 5); // Fallback: "23.07.2026" -> "23.07"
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
                MessageBox.Show("Sol Grafik Yüklenirken Hata Oluştu:\n" + ex.Message, "Grafik Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Kullanıcılara atanan not/görev sayılarını çekerek ortadaki yatay çubuk (Bar Chart) grafiğini doldurur.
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

                        // --- KÜSÜRAT KİLİTLEYİCİ AYARLAR ---
                        area.AxisX.Interval = 1;
                        area.AxisY.Interval = 1;
                        area.AxisX.LabelStyle.Format = "0";
                        area.AxisY.LabelStyle.Format = "0";
                    }

                    Series series = new Series("İş Yükü")
                    {
                        ChartType = SeriesChartType.Bar, // Yatay Bar Grafiği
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

        // Geri bildirim türlerini (Bug, Geliştirme vb.) gruplayarak sağ taraftaki halka (Doughnut Chart) grafiğini render eder.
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

        // Sağ panelde yer alan, henüz tamamlanmamış en son 4 acil/öncelikli görevi liste halinde ekrana basar.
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

        // Sağ panelde yer alan, sistemde gerçekleştirilen son 4 aktiviteyi ve ileten kişileri çekerek listeler.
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

        // DataGridView hücreleri çizilirken 'Durum' ve 'Kaynak' sütunlarındaki değerlere göre özel arka plan ve metin renkleri atar.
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