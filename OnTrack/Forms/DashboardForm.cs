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

                    // 1. KART SAYAÇLARI
                    // Toplam Geri Bildirim
                    SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Feedbacks", conn);
                    int totalFeedbacks = Convert.ToInt32(cmd1.ExecuteScalar() ?? 0);
                    label1.Text = totalFeedbacks.ToString();

                    // Geliştirme Talepleri
                    SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Feedbacks WHERE Type = 'Geliştirme'", conn);
                    label2.Text = (cmd2.ExecuteScalar() ?? 0).ToString();

                    // Bug / Hata Bildirimi
                    SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Feedbacks WHERE Type IN ('Bug', 'Hata')", conn);
                    label3.Text = (cmd3.ExecuteScalar() ?? 0).ToString();

                    // Gelen Notlarım (Aktif kullanıcıya göre)
                    // UserSession.UserId veya UserSession.CurrentUserId varsayılmıştır
                    int currentUserId = UserSession.Curr    entUserID;
                    SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM Notes WHERE ReceiverUserId = @userId", conn);
                    cmd4.Parameters.AddWithValue("@userId", currentUserId);
                    label4.Text = (cmd4.ExecuteScalar() ?? 0).ToString();

                    // 2. GELİŞTİRME İLERLEMESİ (% Barı)
                    SqlCommand cmdCompleted = new SqlCommand("SELECT COUNT(*) FROM Feedbacks WHERE Status = 'Tamamlandı'", conn);
                    int completedFeedbacks = Convert.ToInt32(cmdCompleted.ExecuteScalar() ?? 0);

                    int percentage = totalFeedbacks > 0 ? (completedFeedbacks * 100) / totalFeedbacks : 0;
                    cpbTaskProgress.Value = percentage;
                    labelControl1.Text = $"%{percentage}";

                    // 3. DATAGRID: Geri Bildirim ve Notlardan Oluşan Gerçek Görev Listesi
                    string query = @"
                        SELECT TOP 15
                            '💬 Geri Bildirim' AS [Kaynak],
                            Title AS [Görev Adı], 
                            Type AS [Öncelik / Tür], 
                            CreatedBy AS [Atanan / İleten], 
                            ISNULL(Status, 'Devam Ediyor') AS [Durum],
                            CONVERT(VARCHAR(16), CreatedAt, 104) AS [Son Tarih]
                        FROM Feedbacks

                        UNION ALL

                        SELECT TOP 15
                            '📝 Not' AS [Kaynak],
                            Title AS [Görev Adı], 
                            'Kişisel / Ekip' AS [Öncelik / Tür], 
                            CAST(SenderUserId AS VARCHAR) AS [Atanan / İleten], 
                            'Beklemede' AS [Durum],
                            CONVERT(VARCHAR(16), CreatedAt, 104) AS [Son Tarih]
                        FROM Notes

                        ORDER BY [Son Tarih] DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvRecentTasks.DataSource = dt;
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