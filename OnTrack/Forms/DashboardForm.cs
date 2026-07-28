using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using OnTrack.Helpers; // DbHelper ve UserSession sınıfının bulunduğu klasör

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
            // Form açıldığında verileri veritabanından çekiyoruz
            LoadDashboardData();
        }

        /// <summary>
        /// İstatistik kartlarını, ilerleme çubuğunu ve birleşik Görev Listesini (Geri Bildirim + Notlar) günceller.
        /// </summary>
        private void LoadDashboardData()
        {
            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    // -------------------------------------------------------------
                    // 1. KART SAYAÇLARI
                    // -------------------------------------------------------------

                    // Toplam Geri Bildirim
                    SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Feedbacks", conn);
                    int totalFeedbacks = Convert.ToInt32(cmd1.ExecuteScalar() ?? 0);
                    if (label1 != null) label1.Text = totalFeedbacks.ToString();

                    // Geliştirme Talepleri
                    SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Feedbacks WHERE Type = 'Geliştirme'", conn);
                    if (label2 != null) label2.Text = (cmd2.ExecuteScalar() ?? 0).ToString();

                    // Bug / Hata Bildirimi
                    SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Feedbacks WHERE Type IN ('Bug', 'Hata')", conn);
                    if (label3 != null) label3.Text = (cmd3.ExecuteScalar() ?? 0).ToString();

                    // Gelen Notlarım (Aktif kullanıcıya göre)
                    int currentUserId = UserSession.CurrentUserID;
                    SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM Notes WHERE ReceiverUserId = @userId", conn);
                    cmd4.Parameters.AddWithValue("@userId", currentUserId);
                    if (label4 != null) label4.Text = (cmd4.ExecuteScalar() ?? 0).ToString();

                    // -------------------------------------------------------------
                    // 2. GELİŞTİRME İLERLEMESİ (% Barı - Feedbacks + Notes Dahil)
                    // -------------------------------------------------------------

                    // Toplam İş Sayısı (Feedbacks + Notes)
                    string totalQuery = "SELECT (SELECT COUNT(*) FROM Feedbacks) + (SELECT COUNT(*) FROM Notes)";
                    SqlCommand cmdTotalAll = new SqlCommand(totalQuery, conn);
                    int totalTasks = Convert.ToInt32(cmdTotalAll.ExecuteScalar() ?? 0);

                    // Tamamlanan İş Sayısı (Feedbacks + Notes içinde 'Tamamlandı' olanlar)
                    string completedQuery = @"
                SELECT 
                    (SELECT COUNT(*) FROM Feedbacks WHERE Status = 'Tamamlandı') + 
                    (SELECT COUNT(*) FROM Notes WHERE Status = 'Tamamlandı')";

                    SqlCommand cmdCompletedAll = new SqlCommand(completedQuery, conn);
                    int completedTasks = Convert.ToInt32(cmdCompletedAll.ExecuteScalar() ?? 0);

                    // Tamamlanan / Toplam Oranı Hesaplama
                    int percentage = totalTasks > 0 ? (completedTasks * 100) / totalTasks : 0;

                    if (cpbTaskProgress != null) cpbTaskProgress.Value = percentage;
                    if (labelControl1 != null) labelControl1.Text = $"%{percentage}";

                    // -------------------------------------------------------------
                    // 3. DATAGRID: Gerçek Durum Bilgisiyle Birlikte Görev Listesi
                    // -------------------------------------------------------------

                    string query = @"
                SELECT TOP 15
                    'Geri Bildirim' AS [Kaynak],
                    Title AS [Görev Adı], 
                    Type AS [Öncelik / Tür], 
                    CAST(CreatedBy AS NVARCHAR(100)) AS [Atanan / İleten], 
                    ISNULL(Status, 'Yeni') AS [Durum]
                FROM Feedbacks

                UNION ALL

                SELECT TOP 15
                    'Not' AS [Kaynak],
                    Title AS [Görev Adı], 
                    'Kişisel / Ekip' AS [Öncelik / Tür], 
                    CAST(SenderUserId AS NVARCHAR(100)) AS [Atanan / İleten], 
                    ISNULL(Status, 'Beklemede') AS [Durum]
                FROM Notes";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dgvRecentTasks != null)
                    {
                        dgvRecentTasks.DataSource = dt;
                        dgvRecentTasks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dashboard verileri yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tasarımcı (Designer) olayları
        private void cpbTaskProgress_ValueChanged(object sender, EventArgs e) { }
        private void labelControl2_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}