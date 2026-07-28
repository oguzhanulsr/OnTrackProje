using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OnTrack;

namespace OnTrackDB
{
    public partial class FeedbacksForm : Form
    {
        // Veritabanı Bağlantı Cümlesi
        private string connectionString = @"Server=DESKTOP-4E1PEIC\SQLEXPRESS;Database=OnTrackDB;Trusted_Connection=True;";

        // Seçilen resim yolunu hafızada tutacak değişken
        private string selectedImagePath = "";

        // Seçili kaydın ID'sini tutacak değişken
        private int selectedFeedbackID = 0;

        public FeedbacksForm()
        {
            InitializeComponent();
        }

        // Form Yüklendiğinde
        private void FeedbacksForm_Load(object sender, EventArgs e)
        {
            // Tıklama olayını koda garanti şekilde bağlıyoruz
            dgvFeedbacks.CellClick -= dgvFeedbacks_CellClick;
            dgvFeedbacks.CellClick += dgvFeedbacks_CellClick;

            SetCurrentUserInfo(); // Oturum açan kullanıcının Ad Soyad bilgisini getir
            ListFeedbacks();      // Listeyi doldur
            ClearForm();          // Formu varsayılan duruma getir
        }

        // Giriş yapan kullanıcının Kullanıcı Adı üzerinden Ad Soyad bilgisini veritabanından çeker
        private void SetCurrentUserInfo()
        {
            if (txtCreatedBy == null) return;

            string username = UserSession.CurrentUsername;

            if (!string.IsNullOrEmpty(username))
            {
                // Veritabanından kullanıcının Ad Soyad (FullName) bilgisini sorguluyoruz
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = "SELECT FullName FROM Users WHERE Username = @Username";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@Username", username);

                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value && !string.IsNullOrWhiteSpace(result.ToString()))
                        {
                            txtCreatedBy.Text = result.ToString(); // Örneğin: "Ezo Aydın"
                        }
                        else
                        {
                            txtCreatedBy.Text = username; // Bulunamazsa varsayılan kullanıcı adı
                        }
                    }
                    catch
                    {
                        txtCreatedBy.Text = username; // Veritabanı hatası durumunda çökmemesi için
                    }
                }
            }
            else
            {
                txtCreatedBy.Text = "Anonim";
            }

            txtCreatedBy.ReadOnly = true; // Elle değiştirilmesini engelle
        }

        // 1. GERİ BİLDİRİMLERİ LİSTELEME (Status Eklendi)
        private void ListFeedbacks(string searchKey = "")
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Query'ye ISNULL(F.Status, 'Yeni') AS [Durum] eklendi
                    string query = @"SELECT 
                                        F.FeedbackID, 
                                        F.Title AS [Başlık], 
                                        F.Type AS [Tür], 
                                        ISNULL(F.Status, 'Yeni') AS [Durum],
                                        F.Description AS [Açıklama], 
                                        F.ImagePath AS [Resim Yolu], 
                                        ISNULL(NULLIF(U.FullName, ''), F.CreatedBy) AS [Ekleyen], 
                                        F.CreatedAt AS [Tarih] 
                                     FROM Feedbacks F
                                     LEFT JOIN Users U ON F.CreatedBy = U.Username OR F.CreatedBy = U.FullName";

                    if (!string.IsNullOrEmpty(searchKey))
                    {
                        query += " WHERE F.Title LIKE @search OR F.Type LIKE @search OR F.Status LIKE @search OR F.CreatedBy LIKE @search OR F.Description LIKE @search OR U.FullName LIKE @search";
                    }

                    query += " ORDER BY F.CreatedAt DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    if (!string.IsNullOrEmpty(searchKey))
                    {
                        cmd.Parameters.AddWithValue("@search", "%" + searchKey + "%");
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvFeedbacks.DataSource = dt;

                    // Arka planda kalacak kolonlar
                    if (dgvFeedbacks.Columns["FeedbackID"] != null) dgvFeedbacks.Columns["FeedbackID"].Visible = false;
                    if (dgvFeedbacks.Columns["Resim Yolu"] != null) dgvFeedbacks.Columns["Resim Yolu"].Visible = false;

                    if (dgvFeedbacks.Columns["Açıklama"] != null) dgvFeedbacks.Columns["Açıklama"].Visible = true;

                    dgvFeedbacks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    if (pbPreview != null) pbPreview.SizeMode = PictureBoxSizeMode.Zoom;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 2. KAYDET BUTONU (Status Eklendi)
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
                    string query = @"INSERT INTO Feedbacks (Title, Type, Status, Description, ImagePath, CreatedBy) 
                                     VALUES (@Title, @Type, @Status, @Description, @ImagePath, @CreatedBy)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Title", txtTitle.Text.Trim());
                    cmd.Parameters.AddWithValue("@Type", cmbType.SelectedItem != null ? cmbType.SelectedItem.ToString() : "");

                    // Durum parametresi
                    string selectedStatus = (cmbStatus != null && cmbStatus.SelectedItem != null) ? cmbStatus.SelectedItem.ToString() : "Yeni";
                    cmd.Parameters.AddWithValue("@Status", selectedStatus);

                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@ImagePath", string.IsNullOrEmpty(selectedImagePath) ? (object)DBNull.Value : selectedImagePath);

                    string createdByText = !string.IsNullOrWhiteSpace(txtCreatedBy.Text) ? txtCreatedBy.Text.Trim() : "Anonim";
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

        // 3. GÜNCELLE BUTONU (Status Eklendi)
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
                    string query = @"UPDATE Feedbacks 
                                     SET Title = @Title, 
                                         Type = @Type, 
                                         Status = @Status,
                                         Description = @Description, 
                                         ImagePath = @ImagePath 
                                     WHERE FeedbackID = @ID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Title", txtTitle.Text.Trim());
                    cmd.Parameters.AddWithValue("@Type", cmbType.SelectedItem != null ? cmbType.SelectedItem.ToString() : "");

                    // Durum güncelleme parametresi
                    string selectedStatus = (cmbStatus != null && cmbStatus.SelectedItem != null) ? cmbStatus.SelectedItem.ToString() : "Devam Ediyor";
                    cmd.Parameters.AddWithValue("@Status", selectedStatus);

                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@ImagePath", string.IsNullOrEmpty(selectedImagePath) ? (object)DBNull.Value : selectedImagePath);
                    cmd.Parameters.AddWithValue("@ID", selectedFeedbackID);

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

        // 4. SİL BUTONU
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

        // 5. TEMİZLE / YENİ KAYIT BUTONU
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // 6. GÖRSEL SEÇ BUTONU
        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
                ofd.Title = "Ekran Görüntüsü Seçiniz";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = ofd.FileName;
                    if (lblImagePath != null) lblImagePath.Text = Path.GetFileName(selectedImagePath);

                    if (pbMiniPreview != null && pbMiniPreview.Image != null) pbMiniPreview.Image.Dispose();

                    using (FileStream fs = new FileStream(selectedImagePath, FileMode.Open, FileAccess.Read))
                    {
                        if (pbMiniPreview != null)
                        {
                            pbMiniPreview.Image = Image.FromStream(fs);
                            pbMiniPreview.SizeMode = PictureBoxSizeMode.Zoom;
                        }
                    }
                }
            }
        }

        // 7. TABLODAN SATIR SEÇİLDİĞİNDE BİLGİLERİ FORMA ALMA (Status Aktarımı Yapılıyor)
        private void dgvFeedbacks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvFeedbacks.Rows.Count > e.RowIndex)
            {
                DataGridViewRow row = dgvFeedbacks.Rows[e.RowIndex];

                if (row.Cells["FeedbackID"].Value != DBNull.Value)
                    selectedFeedbackID = Convert.ToInt32(row.Cells["FeedbackID"].Value);

                txtTitle.Text = row.Cells["Başlık"].Value != null ? row.Cells["Başlık"].Value.ToString() : "";
                cmbType.SelectedItem = row.Cells["Tür"].Value != null ? row.Cells["Tür"].Value.ToString() : null;

                // Durum ComboBox'ını seçilen satıra göre dolduruyoruz
                if (cmbStatus != null)
                {
                    string currentStatus = row.Cells["Durum"].Value != null ? row.Cells["Durum"].Value.ToString() : "Yeni";
                    cmbStatus.SelectedItem = currentStatus;
                }

                txtDescription.Text = row.Cells["Açıklama"].Value != null ? row.Cells["Açıklama"].Value.ToString() : "";

                // Seçilen satırı ekleyen kişinin ismi Ad Soyad olarak kutuya yansır
                txtCreatedBy.Text = row.Cells["Ekleyen"].Value != null ? row.Cells["Ekleyen"].Value.ToString() : "";

                string detailText = $"📌 Başlık: {txtTitle.Text}\r\n" +
                                   $"🏷️ Tür: {cmbType.SelectedItem}\r\n" +
                                   $"🔄 Durum: {(cmbStatus != null ? cmbStatus.SelectedItem : "Yeni")}\r\n" +
                                   $"👤 Ekleyen: {txtCreatedBy.Text}\r\n" +
                                   $"📅 Tarih: {row.Cells["Tarih"].Value}\r\n\r\n" +
                                   $"📝 Açıklama:\r\n{txtDescription.Text}";

                if (txtDetailDescription != null) txtDetailDescription.Text = detailText;

                string imgPath = row.Cells["Resim Yolu"].Value?.ToString();
                selectedImagePath = imgPath;

                if (!string.IsNullOrEmpty(imgPath) && File.Exists(imgPath))
                {
                    if (lblImagePath != null) lblImagePath.Text = Path.GetFileName(imgPath);

                    ClearImagePreviews();

                    using (FileStream fs = new FileStream(imgPath, FileMode.Open, FileAccess.Read))
                    {
                        Image loadedImg = Image.FromStream(fs);
                        if (pbPreview != null) pbPreview.Image = loadedImg;
                        if (pbMiniPreview != null) pbMiniPreview.Image = (Image)loadedImg.Clone();
                    }

                    if (pbPreview != null) pbPreview.SizeMode = PictureBoxSizeMode.Zoom;
                    if (pbMiniPreview != null) pbMiniPreview.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    if (lblImagePath != null) lblImagePath.Text = "Görsel Yok";
                    ClearImagePreviews();
                }
            }
        }

        // 8. ANLIK ARAMA YAPMA
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ListFeedbacks(txtSearch.Text.Trim());
        }

        // FORMU SIFIRLAMA YARDIMCI METODU
        private void ClearForm()
        {
            selectedFeedbackID = 0;
            if (txtTitle != null) txtTitle.Clear();
            if (cmbType != null) cmbType.SelectedIndex = -1;
            if (cmbStatus != null) cmbStatus.SelectedIndex = 0; // Varsayılan olarak ilk seçeneği ("Yeni") seç
            if (txtDescription != null) txtDescription.Clear();

            // Ekleyen alanını aktif kullanıcının Ad Soyad bilgisine sıfırla
            SetCurrentUserInfo();

            selectedImagePath = "";
            if (lblImagePath != null) lblImagePath.Text = "Dosya Seçilmedi";

            ClearImagePreviews();

            if (txtDetailDescription != null) txtDetailDescription.Clear();
        }

        private void ClearImagePreviews()
        {
            if (pbPreview != null && pbPreview.Image != null)
            {
                pbPreview.Image.Dispose();
                pbPreview.Image = null;
            }
            if (pbMiniPreview != null && pbMiniPreview.Image != null)
            {
                pbMiniPreview.Image.Dispose();
                pbMiniPreview.Image = null;
            }
        }

        private void dgvFeedbacks_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void txtCreatedBy_TextChanged(object sender, EventArgs e) { }
        private void guna2Panel2_Paint(object sender, PaintEventArgs e) { }
    }
}