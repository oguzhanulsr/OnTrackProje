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

            // Form açılırken verileri doldur
            LoadStatusComboBox();
            LoadUsersToComboBox();
            LoadNotes();
        }

        private void NotesForm_Load(object sender, EventArgs e)
        {
            // Yükleme işlemleri Constructor içinden de çağrılıyor
        }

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

        // ARAMA VE FİLTRE DESTEKLİ NOT YÜKLEME METODU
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
            if (e.RowIndex >= 0 && dgvNotes != null && dgvNotes.Rows.Count > e.RowIndex)
            {
                DataGridViewRow row = dgvNotes.Rows[e.RowIndex];

                if (row.Cells["NoteID"].Value != DBNull.Value && row.Cells["NoteID"].Value != null)
                {
                    selectedNoteID = Convert.ToInt32(row.Cells["NoteID"].Value);
                }

                if (txtTitle != null) txtTitle.Text = row.Cells["Başlık"].Value?.ToString();
                if (txtContent != null) txtContent.Text = row.Cells["İçerik"].Value?.ToString();

                // Durum Seçimi
                if (cmbStatus != null && row.Cells["Durum"].Value != null)
                {
                    string statusValue = row.Cells["Durum"].Value.ToString();
                    if (cmbStatus.Items.Contains(statusValue))
                    {
                        cmbStatus.SelectedItem = statusValue;
                    }
                    else
                    {
                        cmbStatus.SelectedIndex = 0;
                    }
                }

                // Alıcı Seçimi
                if (cmbReceiverUser != null)
                {
                    object receiverValue = row.Cells["ReceiverUserID"].Value;
                    if (receiverValue == DBNull.Value || receiverValue == null)
                        cmbReceiverUser.SelectedIndex = 0;
                    else
                        cmbReceiverUser.SelectedValue = Convert.ToInt32(receiverValue);
                }

                // Görsel Yolu Kontrolü
                string imagePath = row.Cells["ImagePath"].Value?.ToString();
                if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                {
                    selectedImagePath = imagePath;
                    if (lblImagePath != null) lblImagePath.Text = Path.GetFileName(imagePath);

                    ShowImageInPictureBox(pbNoteImage, imagePath);
                    ClearSingleImagePreview(pbMiniPreview);
                }
                else
                {
                    selectedImagePath = "";
                    if (lblImagePath != null) lblImagePath.Text = "Dosya Seçilmedi";
                    ClearImagePreview();
                }
            }
        }

        #endregion

        #region 4. BUTON İŞLEMLERİ (KAYDET, GÜNCELLE, SİL, TEMİZLE, GÖRSEL SEÇ)

        // KAYDET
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

        // GÜNCELLE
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

        // SİL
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

        // TEMİZLE
        private void btnClear_Click(object sender, EventArgs e)
        {
            if (txtTitle != null) txtTitle.Clear();
            if (txtContent != null) txtContent.Clear();
            if (cmbReceiverUser != null && cmbReceiverUser.Items.Count > 0) cmbReceiverUser.SelectedIndex = 0;
            if (cmbStatus != null && cmbStatus.Items.Count > 0) cmbStatus.SelectedIndex = 0;

            selectedImagePath = "";
            selectedNoteID = 0;

            if (lblImagePath != null) lblImagePath.Text = "Dosya Seçilmedi";
            ClearImagePreview();
        }

        // GÖRSEL SEÇ BUTONU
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

        private void pnlNoteInput_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}