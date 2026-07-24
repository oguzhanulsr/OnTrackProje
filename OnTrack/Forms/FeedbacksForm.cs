using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OnTrack;
namespace OnTrackDB // Projenin Namespace Adı
{
    public partial class FeedbacksForm : Form
    {
        // 🔗 Veritabanı Bağlantı Cümlesi
        private string connectionString = @"Server=DESKTOP-4E1PEIC\SQLEXPRESS;Database=OnTrackDB;Trusted_Connection=True;";

        // Seçilen resim yolunu hafızada tutacak değişken
        private string selectedImagePath = "";

        // Seçili kaydın ID'sini tutacak değişken (Mevcut kaydı güncellemek/silmek için KRİTİKTİR)
        private int selectedFeedbackID = 0;

        public FeedbacksForm()
        {
            InitializeComponent();
        }

        // 🚀 Form Yüklendiğinde
        private void FeedbacksForm_Load(object sender, EventArgs e)
        {
            // Tıklama olayını koda garanti şekilde bağlıyoruz
            dgvFeedbacks.CellClick += dgvFeedbacks_CellClick;

            ListFeedbacks(); // Listeyi doldur
            ClearForm();     // Formu varsayılan duruma getir
        }

        // 📊 1. GERİ BİLDİRİMLERİ LİSTELEME
        private void ListFeedbacks(string searchKey = "")
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT FeedbackID, Title AS [Başlık], Type AS [Tür], 
                                            Description AS [Açıklama], ImagePath AS [Resim Yolu], 
                                            CreatedBy AS [Ekleyen], CreatedAt AS [Tarih] 
                                     FROM Feedbacks";

                    if (!string.IsNullOrEmpty(searchKey))
                    {
                        query += " WHERE Title LIKE @search OR Type LIKE @search OR CreatedBy LIKE @search OR Description LIKE @search";
                    }

                    query += " ORDER BY CreatedAt DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    if (!string.IsNullOrEmpty(searchKey))
                    {
                        cmd.Parameters.AddWithValue("@search", "%" + searchKey + "%");
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvFeedbacks.DataSource = dt;

                    // FeedbackID ve Resim Yolu tablonun arka planında durur, kullanıcıya görünmez
                    if (dgvFeedbacks.Columns["FeedbackID"] != null) dgvFeedbacks.Columns["FeedbackID"].Visible = false;
                    if (dgvFeedbacks.Columns["Resim Yolu"] != null) dgvFeedbacks.Columns["Resim Yolu"].Visible = false;

                    if (dgvFeedbacks.Columns["Açıklama"] != null) dgvFeedbacks.Columns["Açıklama"].Visible = true;

                    dgvFeedbacks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    pbPreview.SizeMode = PictureBoxSizeMode.Zoom;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        // 💾 2. KAYDET BUTONU 
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || cmbType.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen Başlık ve Tür alanlarını doldurunuz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"INSERT INTO Feedbacks (Title, Type, Description, ImagePath, CreatedBy) 
                             VALUES (@Title, @Type, @Description, @ImagePath, @CreatedBy)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Title", txtTitle.Text.Trim());
                    cmd.Parameters.AddWithValue("@Type", cmbType.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@ImagePath", string.IsNullOrEmpty(selectedImagePath) ? (object)DBNull.Value : selectedImagePath);

                    // Eğer txtCreatedBy kutusu doluysa onu al, boşsa oturum açan kullanıcının adını koy.
                    string createdByText = !string.IsNullOrWhiteSpace(txtCreatedBy.Text)
                        ? txtCreatedBy.Text.Trim()
                        : (!string.IsNullOrEmpty(UserSession.CurrentUsername) ? UserSession.CurrentUsername : "Anonim");

                    cmd.Parameters.AddWithValue("@CreatedBy", createdByText);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Yeni geri bildirim başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ListFeedbacks();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kaydetme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 🔄 3. GÜNCELLE BUTONU 
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedFeedbackID == 0)
            {
                MessageBox.Show("Lütfen tablodan güncellemek istediğiniz kaydı seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    // WHERE FeedbackID = @ID koşulu sayesinde veritabanında SADECE seçilen satır güncellenir!
                    string query = @"UPDATE Feedbacks 
                                     SET Title = @Title, 
                                         Type = @Type, 
                                         Description = @Description, 
                                         ImagePath = @ImagePath, 
                                         CreatedBy = @CreatedBy 
                                     WHERE FeedbackID = @ID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Title", txtTitle.Text.Trim());
                    cmd.Parameters.AddWithValue("@Type", cmbType.SelectedItem != null ? cmbType.SelectedItem.ToString() : "");
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@ImagePath", string.IsNullOrEmpty(selectedImagePath) ? (object)DBNull.Value : selectedImagePath);
                    cmd.Parameters.AddWithValue("@CreatedBy", txtCreatedBy.Text.Trim());
                    cmd.Parameters.AddWithValue("@ID", selectedFeedbackID); // Seçili satırın ID'si

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Seçili kayıt veritabanında başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ListFeedbacks();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 🗑️ 4. SİL BUTONU
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedFeedbackID == 0)
            {
                MessageBox.Show("Lütfen tablodan silmek istediğiniz kaydı seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bu geri bildirimi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = "DELETE FROM Feedbacks WHERE FeedbackID = @ID";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@ID", selectedFeedbackID);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Kayıt veritabanından silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ListFeedbacks();
                        ClearForm();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Silme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // 🧹 5. TEMİZLE / YENİ KAYIT BUTONU
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // 📁 6. GÖRSEL SEÇ BUTONU
        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
                ofd.Title = "Ekran Görüntüsü Seçiniz";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = ofd.FileName;
                    lblImagePath.Text = Path.GetFileName(selectedImagePath);

                    // 📸 Sol taraftaki küçük önizleme kutusuna resmi yükleme
                    if (pbMiniPreview.Image != null) pbMiniPreview.Image.Dispose();
                    using (FileStream fs = new FileStream(selectedImagePath, FileMode.Open, FileAccess.Read))
                    {
                        pbMiniPreview.Image = Image.FromStream(fs);
                    }
                    pbMiniPreview.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        // 📌 7. TABLODAN SATIR SEÇİLDİĞİNDE ID DÂHİL BÜTÜN BİLGİLERİ HAFIZAYA VE FORMA ALMA
        private void dgvFeedbacks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvFeedbacks.Rows[e.RowIndex];

                // 1. Seçilen satırın benzersiz veritabanı ID'sini hafızaya yazıyoruz
                selectedFeedbackID = Convert.ToInt32(row.Cells["FeedbackID"].Value);

                // 2. Sol taraftaki kutulara verileri dolduruyoruz
                txtTitle.Text = row.Cells["Başlık"].Value != null ? row.Cells["Başlık"].Value.ToString() : "";
                cmbType.SelectedItem = row.Cells["Tür"].Value != null ? row.Cells["Tür"].Value.ToString() : null;
                txtDescription.Text = row.Cells["Açıklama"].Value != null ? row.Cells["Açıklama"].Value.ToString() : "";
                txtCreatedBy.Text = row.Cells["Ekleyen"].Value != null ? row.Cells["Ekleyen"].Value.ToString() : "";

                // 3. Sağ alt önizleme metnini hazırlıyoruz
                string detailText = $"📌 Başlık: {txtTitle.Text}\r\n" +
                                   $"🏷️ Tür: {cmbType.SelectedItem}\r\n" +
                                   $"👤 Ekleyen: {txtCreatedBy.Text}\r\n" +
                                   $"📅 Tarih: {row.Cells["Tarih"].Value}\r\n\r\n" +
                                   $"📝 Açıklama:\r\n{txtDescription.Text}";

                txtDetailDescription.Text = detailText;

                // 4. Görsel Yükleme Kontrolü (Hem Sağ Hem Sol Kutuya Yükler)
                string imgPath = row.Cells["Resim Yolu"].Value?.ToString();
                selectedImagePath = imgPath;

                if (!string.IsNullOrEmpty(imgPath) && File.Exists(imgPath))
                {
                    lblImagePath.Text = Path.GetFileName(imgPath);

                    // Eski resim kilitlerini serbest bırak
                    if (pbPreview.Image != null) pbPreview.Image.Dispose();
                    if (pbMiniPreview.Image != null) pbMiniPreview.Image.Dispose();

                    using (FileStream fs = new FileStream(imgPath, FileMode.Open, FileAccess.Read))
                    {
                        Image loadedImg = Image.FromStream(fs);
                        pbPreview.Image = loadedImg;

                        // 📸 Sol taraftaki mini önizleme kutusuna da atıyoruz
                        pbMiniPreview.Image = (Image)loadedImg.Clone();
                    }

                    pbPreview.SizeMode = PictureBoxSizeMode.Zoom;
                    pbMiniPreview.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    lblImagePath.Text = "Görsel Yok";

                    if (pbPreview.Image != null) pbPreview.Image.Dispose();
                    if (pbMiniPreview.Image != null) pbMiniPreview.Image.Dispose();

                    pbPreview.Image = null;
                    pbMiniPreview.Image = null;
                }
            }
        }

        // 🔍 8. ANLIK ARAMA YAPMA
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ListFeedbacks(txtSearch.Text.Trim());
        }
        // 🧽 FORMU SIFIRLAMA YARDIMCI METODU
        private void ClearForm()
        {
            selectedFeedbackID = 0; // ID sıfırlanır
            txtTitle.Clear();
            cmbType.SelectedIndex = -1;
            txtDescription.Clear();

            // Form temizlendiğinde "Ekleyen" kutusuna otomatik olarak oturum açan kullanıcı yazılır
            txtCreatedBy.Text = !string.IsNullOrEmpty(UserSession.CurrentUsername) ? UserSession.CurrentUsername : "";

            selectedImagePath = "";
            lblImagePath.Text = "Dosya Seçilmedi";

            // 📸 Her iki PictureBox bellek kilidini serbest bırakıp temizliyoruz
            if (pbPreview.Image != null) pbPreview.Image.Dispose();
            if (pbMiniPreview.Image != null) pbMiniPreview.Image.Dispose();

            pbPreview.Image = null;
            pbMiniPreview.Image = null;

            txtDetailDescription.Clear();
        }
        private void dgvFeedbacks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtCreatedBy_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}