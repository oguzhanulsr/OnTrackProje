using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OnTrack.Helpers; // DbHelper ve UserSession için

namespace OnTrack
{
    public partial class NotesForm : Form
    {
        private string selectedImagePath = ""; // Seçilen görselin tam dosya yolu
        private int selectedNoteID = 0;        // DataGrid'den seçilen notun ID'si

        public NotesForm()
        {
            InitializeComponent();

            // EVENT BAĞLANTILARI GARANTİSİ
            if (dgvNotes != null)
            {
                dgvNotes.CellClick -= dgvNotes_CellClick;
                dgvNotes.CellClick += dgvNotes_CellClick;
            }

            if (txtSearch != null)
            {
                txtSearch.TextChanged -= txtSearch_TextChanged;
                txtSearch.TextChanged += txtSearch_TextChanged;
            }

            if (cmbFilterUser != null)
            {
                cmbFilterUser.SelectedIndexChanged -= cmbFilterUser_SelectedIndexChanged;
                cmbFilterUser.SelectedIndexChanged += cmbFilterUser_SelectedIndexChanged;
            }

            if (btnSave != null) btnSave.Click += btnSave_Click;
            if (btnUpdate != null) btnUpdate.Click += btnUpdate_Click;
            if (btnDelete != null) btnDelete.Click += btnDelete_Click;
            if (btnClear != null) btnClear.Click += btnClear_Click;
            if (btnSelectImage != null) btnSelectImage.Click += btnSelectImage_Click;

            // GÖRSELLERE TIKLAMA VE BÜYÜTME EVENT'LERİ
            if (pbNoteImage != null)
            {
                pbNoteImage.Click -= PictureBox_Click;
                pbNoteImage.Click += PictureBox_Click;
                pbNoteImage.Cursor = Cursors.Hand;
            }

            if (pbMiniPreview != null)
            {
                pbMiniPreview.Click -= PictureBox_Click;
                pbMiniPreview.Click += PictureBox_Click;
                pbMiniPreview.Cursor = Cursors.Hand;
            }

            // Form açılırken verileri doldur ve ekranı temiz başlat
            LoadStatusComboBox();
            LoadUsersToComboBox();
            LoadNotes();
            ClearDetailCard();
        }

        private void NotesForm_Load(object sender, EventArgs e)
        {
            // Ekran açılırken sağ tarafı tamamen boş yapıyoruz
            ClearDetailCard();
        }

        #region KARE POP-UP RESİM BÜYÜTME VE MOUSE WHEEL ZOOM METODLARI

        // Dinamik Görsel Tıklama Handler'ı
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
                imageViewer.Text = "Not Görseli Önizleme";
                imageViewer.Size = new Size(650, 650); // Pencere boyutu (iç alan ~600x600)
                imageViewer.StartPosition = FormStartPosition.CenterParent;
                imageViewer.FormBorderStyle = FormBorderStyle.FixedDialog;
                imageViewer.MaximizeBox = false;
                imageViewer.MinimizeBox = false;
                imageViewer.BackColor = Color.FromArgb(20, 20, 20);

                // Kaydırılabilir Dış Konteyner Panel
                Panel pnlContainer = new Panel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    BackColor = Color.FromArgb(20, 20, 20)
                };

                Image originalImage = pb.Image;

                // Resim Kutusu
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
                        // En küçük seviyede (1.0x) PictureBox en az 600x600 pencere alanını doldurur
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

        #region YARDIMCI DETAY KARTI TEMİZLEME METODU

        private void ClearDetailCard()
        {
            if (lblDetailTitle != null) lblDetailTitle.Text = "";
            if (lblDetailContent != null) lblDetailContent.Text = "";
            if (lblDetailStatus != null) lblDetailStatus.Text = "";
            if (lblDetailSender != null) lblDetailSender.Text = "";
            if (lblDetailReceiver != null) lblDetailReceiver.Text = "";
            if (lblDetailDate != null) lblDetailDate.Text = "";

            ClearSingleImagePreview(pbNoteImage);
        }

        #endregion

        #region 1. KULLANICI, DURUM VE NOT YÜKLEME

        private void LoadStatusComboBox()
        {
            if (cmbStatus != null)
            {
                cmbStatus.Items.Clear();
                cmbStatus.Items.Add("Yeni");
                cmbStatus.Items.Add("Beklemede");
                cmbStatus.Items.Add("Devam Ediyor");
                cmbStatus.Items.Add("Tamamlandı");

                if (cmbStatus.Items.Count > 0)
                {
                    cmbStatus.SelectedIndex = 0; // Varsayılan olarak "Yeni" seçilsin
                }
            }
        }

        private void LoadUsersToComboBox()
        {
            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    string query = "SELECT UserID, FullName FROM Users WHERE IsActive = 1";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Sol taraftaki "Alıcı Kullanıcı" (Form Alanı)
                    DataTable dtForm = dt.Copy();
                    DataRow rowForm = dtForm.NewRow();
                    rowForm["UserID"] = DBNull.Value;
                    rowForm["FullName"] = "🔒 Sadece Kendim (Kişisel Not)";
                    dtForm.Rows.InsertAt(rowForm, 0);

                    if (cmbReceiverUser != null)
                    {
                        cmbReceiverUser.DataSource = dtForm;
                        cmbReceiverUser.DisplayMember = "FullName";
                        cmbReceiverUser.ValueMember = "UserID";
                    }

                    // Sağ üstteki "Alıcı Kullanıcı Filtresi"
                    if (cmbFilterUser != null)
                    {
                        DataTable dtFilter = dt.Copy();
                        DataRow rowFilter = dtFilter.NewRow();
                        rowFilter["UserID"] = 0;
                        rowFilter["FullName"] = "Tüm Alıcılar";
                        dtFilter.Rows.InsertAt(rowFilter, 0);

                        cmbFilterUser.DataSource = dtFilter;
                        cmbFilterUser.DisplayMember = "FullName";
                        cmbFilterUser.ValueMember = "UserID";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcı listesi yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadNotes()
        {
            try
            {
                string searchKey = txtSearch != null ? txtSearch.Text.Trim() : "";
                int filterUserID = 0;

                if (cmbFilterUser != null && cmbFilterUser.SelectedValue != null && cmbFilterUser.SelectedValue != DBNull.Value)
                {
                    int.TryParse(cmbFilterUser.SelectedValue.ToString(), out filterUserID);
                }

                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    string query = @"SELECT 
                                        N.NoteID, 
                                        N.Title AS [Başlık], 
                                        N.Content AS [İçerik], 
                                        ISNULL(N.Status, 'Beklemede') AS [Durum],
                                        ISNULL(U1.FullName, 'Sistem') AS [Gönderen], 
                                        ISNULL(U2.FullName, 'Kişisel Not') AS [Alıcı], 
                                        N.CreatedDate AS [Tarih],
                                        N.ImagePath,
                                        N.ReceiverUserID
                                     FROM Notes N
                                     LEFT JOIN Users U1 ON N.SenderUserID = U1.UserID
                                     LEFT JOIN Users U2 ON N.ReceiverUserID = U2.UserID
                                     WHERE (N.ReceiverUserID = @currentUserID OR N.SenderUserID = @currentUserID)";

                    if (!string.IsNullOrEmpty(searchKey))
                    {
                        query += " AND (N.Title LIKE @search OR N.Content LIKE @search OR N.Status LIKE @search OR U1.FullName LIKE @search OR U2.FullName LIKE @search)";
                    }

                    if (filterUserID > 0)
                    {
                        query += " AND N.ReceiverUserID = @filterUserID";
                    }

                    query += " ORDER BY N.CreatedDate DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@currentUserID", UserSession.CurrentUserID);

                    if (!string.IsNullOrEmpty(searchKey))
                        cmd.Parameters.AddWithValue("@search", "%" + searchKey + "%");

                    if (filterUserID > 0)
                        cmd.Parameters.AddWithValue("@filterUserID", filterUserID);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dgvNotes != null)
                    {
                        dgvNotes.AutoGenerateColumns = true;
                        dgvNotes.DataSource = dt;

                        // Gizlenecek kolonlar
                        if (dgvNotes.Columns["NoteID"] != null) dgvNotes.Columns["NoteID"].Visible = false;
                        if (dgvNotes.Columns["ImagePath"] != null) dgvNotes.Columns["ImagePath"].Visible = false;
                        if (dgvNotes.Columns["ReceiverUserID"] != null) dgvNotes.Columns["ReceiverUserID"].Visible = false;

                        dgvNotes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        dgvNotes.BringToFront();
                        dgvNotes.Refresh();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Notlar çekilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region 2. ARAMA VE FİLTRE EVENT'LERİ (CANLI ARAMA)

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadNotes();
        }

        private void cmbFilterUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadNotes();
        }

        #endregion

        #region 3. DATAGRID SEÇİM İŞLEMİ

        private void dgvNotes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvNotes.Rows.Count)
            {
                DataGridViewRow row = dgvNotes.Rows[e.RowIndex];

                string GetValue(string colName, int index)
                {
                    if (row.DataGridView.Columns.Contains(colName) && row.Cells[colName].Value != null)
                        return row.Cells[colName].Value.ToString();

                    if (row.Cells.Count > index && row.Cells[index].Value != null)
                        return row.Cells[index].Value.ToString();

                    return "";
                }

                // 1. Seçili NoteID Değerini Yakala
                int.TryParse(GetValue("NoteID", 0), out selectedNoteID);

                // 2. Sağ Detay Kartındaki Bilgileri Doldurma (Canlı İkonlu Metinler)
                if (lblDetailTitle != null) lblDetailTitle.Text = "📌 Başlık: " + GetValue("Başlık", 1);
                if (lblDetailContent != null) lblDetailContent.Text = "📝 Açıklama: " + GetValue("İçerik", 2);
                if (lblDetailStatus != null) lblDetailStatus.Text = "🏷️ Durum: " + GetValue("Durum", 3);
                if (lblDetailSender != null) lblDetailSender.Text = "👤 Ekleyen: " + GetValue("Gönderen", 4);
                if (lblDetailReceiver != null) lblDetailReceiver.Text = "📥 Alıcı: " + GetValue("Alıcı", 5);

                string dateVal = GetValue("Tarih", 6);
                if (lblDetailDate != null)
                {
                    if (!string.IsNullOrEmpty(dateVal) && DateTime.TryParse(dateVal, out DateTime dt))
                        lblDetailDate.Text = "📅 Tarih: " + dt.ToString("dd.MM.yyyy HH:mm");
                    else
                        lblDetailDate.Text = "📅 Tarih: " + (dateVal != "" ? dateVal : "-");
                }

                // 3. Detay Kartındaki Resmi Yükleme
                string imagePath = GetValue("ImagePath", 7);
                if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                {
                    selectedImagePath = imagePath;
                    ShowImageInPictureBox(pbNoteImage, imagePath);
                }
                else
                {
                    ClearSingleImagePreview(pbNoteImage);
                }

                // 4. Sol Form Kutularını Doldurma
                if (txtTitle != null) txtTitle.Text = GetValue("Başlık", 1);
                if (txtContent != null) txtContent.Text = GetValue("İçerik", 2);

                string statusVal = GetValue("Durum", 3);
                if (cmbStatus != null && !string.IsNullOrEmpty(statusVal))
                {
                    cmbStatus.SelectedItem = statusVal;
                }

                string receiverIDVal = GetValue("ReceiverUserID", 8);
                if (cmbReceiverUser != null)
                {
                    if (!string.IsNullOrEmpty(receiverIDVal) && int.TryParse(receiverIDVal, out int recID))
                        cmbReceiverUser.SelectedValue = recID;
                    else
                        cmbReceiverUser.SelectedIndex = 0; // Kişisel Not
                }
            }
        }

        #endregion

        #region 4. BUTON İŞLEMLERİ (KAYDET, GÜNCELLE, SİL, TEMİZLE, GÖRSEL SEÇ)

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtTitle == null || string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Lütfen not başlığı giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    string query = @"INSERT INTO Notes (Title, Content, Status, SenderUserID, ReceiverUserID, ImagePath, CreatedDate) 
                                     VALUES (@title, @content, @status, @senderID, @receiverID, @imagePath, GETDATE())";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@title", txtTitle.Text.Trim());
                    cmd.Parameters.AddWithValue("@content", txtContent != null ? txtContent.Text.Trim() : "");

                    string status = (cmbStatus != null && cmbStatus.SelectedItem != null) ? cmbStatus.SelectedItem.ToString() : "Yeni";
                    cmd.Parameters.AddWithValue("@status", status);

                    cmd.Parameters.AddWithValue("@senderID", UserSession.CurrentUserID > 0 ? UserSession.CurrentUserID : (object)DBNull.Value);

                    if (cmbReceiverUser == null || cmbReceiverUser.SelectedValue == DBNull.Value || cmbReceiverUser.SelectedValue == null)
                        cmd.Parameters.AddWithValue("@receiverID", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@receiverID", cmbReceiverUser.SelectedValue);

                    cmd.Parameters.AddWithValue("@imagePath", string.IsNullOrEmpty(selectedImagePath) ? (object)DBNull.Value : selectedImagePath);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Not başarıyla veritabanına eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    btnClear_Click(null, null);
                    LoadNotes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kaydetme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedNoteID == 0)
            {
                MessageBox.Show("Lütfen tablodan güncellemek istediğiniz bir not seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    string query = @"UPDATE Notes 
                                     SET Title = @title, Content = @content, Status = @status, ReceiverUserID = @receiverID, ImagePath = @imagePath 
                                     WHERE NoteID = @noteID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@title", txtTitle != null ? txtTitle.Text.Trim() : "");
                    cmd.Parameters.AddWithValue("@content", txtContent != null ? txtContent.Text.Trim() : "");

                    string status = (cmbStatus != null && cmbStatus.SelectedItem != null) ? cmbStatus.SelectedItem.ToString() : "Yeni";
                    cmd.Parameters.AddWithValue("@status", status);

                    if (cmbReceiverUser == null || cmbReceiverUser.SelectedValue == DBNull.Value || cmbReceiverUser.SelectedValue == null)
                        cmd.Parameters.AddWithValue("@receiverID", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@receiverID", cmbReceiverUser.SelectedValue);

                    cmd.Parameters.AddWithValue("@imagePath", string.IsNullOrEmpty(selectedImagePath) ? (object)DBNull.Value : selectedImagePath);
                    cmd.Parameters.AddWithValue("@noteID", selectedNoteID);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Not başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    btnClear_Click(null, null);
                    LoadNotes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedNoteID == 0)
            {
                MessageBox.Show("Lütfen tablodan silmek istediğiniz bir not seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili notu silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = DbHelper.GetConnection())
                    {
                        if (conn.State == ConnectionState.Closed) conn.Open();

                        string query = "DELETE FROM Notes WHERE NoteID = @noteID";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@noteID", selectedNoteID);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Not veritabanından silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        btnClear_Click(null, null);
                        LoadNotes();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // 1. Sol Form Kutularını Sıfırla
            if (txtTitle != null) txtTitle.Clear();
            if (txtContent != null) txtContent.Clear();
            if (cmbReceiverUser != null && cmbReceiverUser.Items.Count > 0) cmbReceiverUser.SelectedIndex = 0;
            if (cmbStatus != null && cmbStatus.Items.Count > 0) cmbStatus.SelectedIndex = 0;

            selectedImagePath = "";
            selectedNoteID = 0;

            if (lblImagePath != null) lblImagePath.Text = "Dosya Seçilmedi";
            ClearImagePreview();

            // 2. Sağ Detay Kartını Tamamen Boşalt
            ClearDetailCard();
        }

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                ofd.Title = "Not İçin Görsel Seçin";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = ofd.FileName;
                    if (lblImagePath != null) lblImagePath.Text = Path.GetFileName(selectedImagePath);

                    ShowImageInPictureBox(pbMiniPreview, selectedImagePath);
                }
            }
        }

        #endregion

        #region 5. YARDIMCI GÖRSEL YÖNETİMİ

        private void ShowImageInPictureBox(PictureBox pb, string imagePath)
        {
            if (pb != null && File.Exists(imagePath))
            {
                ClearSingleImagePreview(pb);
                using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                {
                    pb.Image = Image.FromStream(fs);
                    pb.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private void ClearSingleImagePreview(PictureBox pb)
        {
            if (pb != null && pb.Image != null)
            {
                pb.Image.Dispose();
                pb.Image = null;
            }
        }

        private void ClearImagePreview()
        {
            ClearSingleImagePreview(pbMiniPreview);
            ClearSingleImagePreview(pbNoteImage);
        }

        #endregion

        private void pbMiniPreview_Click(object sender, EventArgs e) { }
        private void NotesForm_Load_1(object sender, EventArgs e) { }
        private void pnlNoteInput_Paint(object sender, PaintEventArgs e) { }
        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e) { }
        private void lblDetailTitle_Click(object sender, EventArgs e) { }

        private void dgvNotes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}