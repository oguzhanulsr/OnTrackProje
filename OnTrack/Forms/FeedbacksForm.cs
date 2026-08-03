using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OnTrack;
using Org.BouncyCastle.Asn1.Cmp;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using MySql.Data;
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
            // Tıklama olaylarını garantiye alıyoruz
            dgvFeedbacks.CellClick -= dgvFeedbacks_CellClick;
            dgvFeedbacks.CellClick += dgvFeedbacks_CellClick;

            // Görsellere Tıklama Olayları (Resmi Büyütmek İçin)
            if (pbPreview != null)
            {
                pbPreview.Click -= PictureBox_Click;
                pbPreview.Click += PictureBox_Click;
                pbPreview.Cursor = Cursors.Hand;
            }

            if (pbMiniPreview != null)
            {
                pbMiniPreview.Click -= PictureBox_Click;
                pbMiniPreview.Click += PictureBox_Click;
                pbMiniPreview.Cursor = Cursors.Hand;
            }

            SetCurrentUserInfo(); // Oturum açan kullanıcının Ad Soyad bilgisini getir
            ListFeedbacks();      // Listeyi doldur
            ClearForm();          // Formu varsayılan duruma getir
        }

        #region KARE POP-UP RESİM BÜYÜTME VE MOUSE WHEEL ZOOM METODLARI

        // Görsele tıklandığında büyüten dinamik olay handler
        private void PictureBox_Click(object sender, EventArgs e)
        {
            if (sender is PictureBox pb)
            {
                ShowMaximizedImage(pb);
            }
        }

        // Görseli Kare Pop-Up Şeklinde Açan Metod (600x600 Tabanlı Zoom & Pan)
        private void ShowMaximizedImage(PictureBox pb)
        {
            if (pb == null || pb.Image == null) return;

            using (Form imageViewer = new Form())
            {
                imageViewer.Text = "Ekran Görüntüsü"; // Başlık sadeleştirildi
                imageViewer.Size = new Size(650, 650); // Kare Boyut (~600x600 iç alan)
                imageViewer.StartPosition = FormStartPosition.CenterParent;
                imageViewer.FormBorderStyle = FormBorderStyle.FixedDialog;
                imageViewer.MaximizeBox = false;
                imageViewer.MinimizeBox = false;
                imageViewer.BackColor = Color.FromArgb(20, 20, 20); // Şık koyu arka plan

                // Kaydırılabilir Dış Konteyner Panel
                Panel pnlContainer = new Panel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    BackColor = Color.FromArgb(20, 20, 20)
                };

                Image originalImage = pb.Image;

                // Büyük Resim Kutusu
                PictureBox pbLarge = new PictureBox
                {
                    Image = originalImage,
                    Cursor = Cursors.Hand
                };

                float zoomFactor = 1.0f;

                // Sürükleme (Pan) Değişkenleri
                bool isDragging = false;
                Point dragStartPoint = Point.Empty;

                // Boyutlandırma ve Yerleşim Hesaplayıcı
                Action updateLayout = () =>
                {
                    if (zoomFactor <= 1.0f)
                    {
                        // En küçük seviyede (1.0x) PictureBox alanı tam doldurur
                        pbLarge.Size = pnlContainer.ClientSize;
                        pbLarge.Location = new Point(0, 0);
                        pbLarge.SizeMode = PictureBoxSizeMode.Zoom; // En-boy oranı bozulmadan sığar
                    }
                    else
                    {
                        // Büyütüldüğünde resmi orantılı (aspekt oranını bozmadan) büyüt
                        float ratioX = (float)pnlContainer.ClientSize.Width / originalImage.Width;
                        float ratioY = (float)pnlContainer.ClientSize.Height / originalImage.Height;
                        float baseRatio = Math.Min(ratioX, ratioY);

                        int baseWidth = (int)(originalImage.Width * baseRatio);
                        int baseHeight = (int)(originalImage.Height * baseRatio);

                        int newWidth = (int)(baseWidth * zoomFactor);
                        int newHeight = (int)(baseHeight * zoomFactor);

                        pbLarge.Size = new Size(newWidth, newHeight);

                        // Resim genişliği/yüksekliği pencereden küçükse merkezde tut
                        int locX = newWidth < pnlContainer.ClientSize.Width ? (pnlContainer.ClientSize.Width - newWidth) / 2 : 0;
                        int locY = newHeight < pnlContainer.ClientSize.Height ? (pnlContainer.ClientSize.Height - newHeight) / 2 : 0;

                        pbLarge.Location = new Point(locX, locY);
                        pbLarge.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                };

                // Zoom Güncelleme Metodu
                Action<float, Point> applyZoom = (newZoom, mousePos) =>
                {
                    zoomFactor = newZoom;

                    Point scrollPos = pnlContainer.AutoScrollPosition;
                    float mouseRelX = (mousePos.X - scrollPos.X) / (float)pbLarge.Width;
                    float mouseRelY = (mousePos.Y - scrollPos.Y) / (float)pbLarge.Height;

                    updateLayout();

                    if (zoomFactor > 1.0f)
                    {
                        int newScrollX = (int)(mouseRelX * pbLarge.Width - mousePos.X);
                        int newScrollY = (int)(mouseRelY * pbLarge.Height - mousePos.Y);
                        pnlContainer.AutoScrollPosition = new Point(newScrollX, newScrollY);
                    }
                };

                // Mouse Tekerleği İle Zoom
                pnlContainer.MouseWheel += (s, e) =>
                {
                    Point mousePos = pnlContainer.PointToClient(Cursor.Position);
                    float targetZoom = zoomFactor;

                    if (e.Delta > 0)
                    {
                        if (targetZoom < 5.0f) targetZoom += 0.25f; // Maksimum 5x Zoom
                    }
                    else
                    {
                        if (targetZoom > 1.0f) targetZoom -= 0.25f; // Minimum 1.0x (Pencere altına düşmez)
                    }

                    if (targetZoom != zoomFactor)
                    {
                        applyZoom(targetZoom, mousePos);
                    }
                };

                // Fare ile Kaydırma (Pan)
                pbLarge.MouseDown += (s, e) =>
                {
                    if (e.Button == MouseButtons.Left && zoomFactor > 1.0f)
                    {
                        isDragging = true;
                        dragStartPoint = e.Location;
                        pbLarge.Cursor = Cursors.SizeAll;
                    }
                };

                pbLarge.MouseMove += (s, e) =>
                {
                    if (isDragging)
                    {
                        Point change = new Point(e.X - dragStartPoint.X, e.Y - dragStartPoint.Y);
                        pnlContainer.AutoScrollPosition = new Point(
                            -pnlContainer.AutoScrollPosition.X - change.X,
                            -pnlContainer.AutoScrollPosition.Y - change.Y
                        );
                    }
                };

                pbLarge.MouseUp += (s, e) =>
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        isDragging = false;
                        pbLarge.Cursor = Cursors.Hand;
                    }
                };

                // Çift Tıklayınca Pencereyi Kapat
                pbLarge.DoubleClick += (s, e) => imageViewer.Close();

                pnlContainer.Controls.Add(pbLarge);
                imageViewer.Controls.Add(pnlContainer);

                // Form Ekranda Gösterildiğinde Düzenle
                imageViewer.Shown += (s, e) =>
                {
                    updateLayout();
                    pnlContainer.Focus();
                };

                imageViewer.ShowDialog(this);
            }
        }

        #endregion

        // Giriş yapan kullanıcının Kullanıcı Adı üzerinden Ad Soyad bilgisini veritabanından çeker
        private void SetCurrentUserInfo()
        {
            if (txtCreatedBy == null) return;

            string username = UserSession.CurrentUsername;

            if (!string.IsNullOrEmpty(username))
            {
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
                            txtCreatedBy.Text = result.ToString();
                        }
                        else
                        {
                            txtCreatedBy.Text = username;
                        }
                    }
                    catch
                    {
                        txtCreatedBy.Text = username;
                    }
                }
            }
            else
            {
                txtCreatedBy.Text = "Anonim";
            }

            txtCreatedBy.ReadOnly = true;
        }

        // 1. GERİ BİLDİRİMLERİ LİSTELEME
        private void ListFeedbacks(string searchKey = "")
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = @"SELECT 
                                        F.FeedbackID, 
                                        ISNULL(F.Title, '') AS [Başlık], 
                                        ISNULL(F.Type, '') AS [Tür], 
                                        ISNULL(F.Status, 'Yeni') AS [Durum],
                                        ISNULL(F.Description, '') AS [Açıklama], 
                                        F.ImagePath AS [Resim Yolu], 
                                        ISNULL(F.CreatedBy, 'Anonim') AS [Ekleyen], 
                                        F.CreatedAt AS [Tarih] 
                                     FROM Feedbacks F";

                    if (!string.IsNullOrEmpty(searchKey))
                    {
                        query += " WHERE F.Title LIKE @search OR F.Type LIKE @search OR F.Status LIKE @search OR F.CreatedBy LIKE @search OR F.Description LIKE @search";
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

                    dgvFeedbacks.DataSource = null;
                    dgvFeedbacks.AutoGenerateColumns = true;
                    dgvFeedbacks.DataSource = dt;

                    // Gizlenecek Kolonlar
                    if (dgvFeedbacks.Columns["FeedbackID"] != null) dgvFeedbacks.Columns["FeedbackID"].Visible = false;
                    if (dgvFeedbacks.Columns["Resim Yolu"] != null) dgvFeedbacks.Columns["Resim Yolu"].Visible = false;

                    // Görünecek Kolon Ayarları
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

        // 2. KAYDET BUTONU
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

        // 3. GÜNCELLE BUTONU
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

        // 7. TABLODAN SATIR SEÇİLDİĞİNDE BİLGİLERİ FORMA ALMA
        private void dgvFeedbacks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvFeedbacks.Rows.Count)
            {
                DataGridViewRow row = dgvFeedbacks.Rows[e.RowIndex];

                string GetValue(string colName, int index)
                {
                    if (row.DataGridView.Columns.Contains(colName) && row.Cells[colName].Value != null)
                        return row.Cells[colName].Value.ToString();

                    if (row.Cells.Count > index && row.Cells[index].Value != null)
                        return row.Cells[index].Value.ToString();

                    return "";
                }

                // 1. Seçilen ID'yi kaydetme
                string idVal = GetValue("FeedbackID", 0);
                if (!string.IsNullOrEmpty(idVal))
                {
                    selectedFeedbackID = Convert.ToInt32(idVal);
                }

                // 2. Sol taraftaki düzenleme kutularını doldurma
                txtTitle.Text = GetValue("Başlık", 1);
                txtDescription.Text = GetValue("Açıklama", 6);
                txtCreatedBy.Text = GetValue("Ekleyen", 4);

                // --- TÜR (COMBOBOX) DÜZELTMESİ ---
                string typeVal = GetValue("Tür", 2).Trim();
                if (!string.IsNullOrEmpty(typeVal) && cmbType != null)
                {
                    int index = cmbType.FindStringExact(typeVal);
                    if (index != -1)
                    {
                        cmbType.SelectedIndex = index;
                    }
                    else
                    {
                        cmbType.Text = typeVal;
                    }
                }
                else if (cmbType != null)
                {
                    cmbType.SelectedIndex = -1;
                }

                // --- DURUM (COMBOBOX) DÜZELTMESİ ---
                string statusVal = GetValue("Durum", 3).Trim();
                if (!string.IsNullOrEmpty(statusVal) && cmbStatus != null)
                {
                    int statusIndex = cmbStatus.FindStringExact(statusVal);
                    if (statusIndex != -1)
                    {
                        cmbStatus.SelectedIndex = statusIndex;
                    }
                    else
                    {
                        cmbStatus.Text = statusVal;
                    }
                }
                else if (cmbStatus != null)
                {
                    cmbStatus.SelectedIndex = -1;
                }

                // 3. Sağ taraftaki Detay Metin Kutusu İçeriğini Doldurma
                string titleVal = GetValue("Başlık", 1);
                string senderVal = GetValue("Ekleyen", 4);
                string dateVal = GetValue("Tarih", 5);
                string contentVal = GetValue("Açıklama", 6);

                if (txtDetailDescription != null)
                {
                    txtDetailDescription.ForeColor = Color.FromArgb(30, 30, 30);

                    txtDetailDescription.Text = $"📌 Başlık: {titleVal}\r\n" +
                                                $"🏷️ Tür: {typeVal}\r\n" +
                                                $"🔄 Durum: {statusVal}\r\n" +
                                                $"👤 Ekleyen: {senderVal}\r\n" +
                                                $"📅 Tarih: {dateVal}\r\n\r\n" +
                                                $"📝 Açıklama:\r\n{contentVal}";
                }

                // 4. Görsel / Resim Önizleme İşlemleri
                string imgPath = GetValue("Resim Yolu", 7);
                selectedImagePath = imgPath;

                if (!string.IsNullOrEmpty(imgPath) && File.Exists(imgPath))
                {
                    if (lblImagePath != null) lblImagePath.Text = Path.GetFileName(imgPath);
                    ClearImagePreviews();

                    using (FileStream fs = new FileStream(imgPath, FileMode.Open, FileAccess.Read))
                    {
                        Image loadedImg = Image.FromStream(fs);
                        if (pbPreview != null)
                        {
                            pbPreview.Image = loadedImg;
                            pbPreview.SizeMode = PictureBoxSizeMode.Zoom;
                        }
                        if (pbMiniPreview != null)
                        {
                            pbMiniPreview.Image = (Image)loadedImg.Clone();
                            pbMiniPreview.SizeMode = PictureBoxSizeMode.Zoom;
                        }
                    }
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
            if (cmbStatus != null) cmbStatus.SelectedIndex = 0;
            if (txtDescription != null) txtDescription.Clear();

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
        private void label6_Click(object sender, EventArgs e) { }
        private void pnlLeft_Paint(object sender, PaintEventArgs e) { }

        private void pnlLeft_Paint_1(object sender, PaintEventArgs e)
        {

        }
    }
}