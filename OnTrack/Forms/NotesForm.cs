using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using OnTrack.Helpers;

namespace OnTrack
{
    public partial class NotesForm : Form
    {
        // WINAPI - Sol Galeri Gri Scrollbar'ını Gizleme Tanımlamaları
        [DllImport("user32.dll")]
        private static extern bool ShowScrollBar(IntPtr hWnd, int wBar, bool bShow);
        private const int SB_VERT = 1; // Dikey kaydırma çubuğu

        // Çoklu Görsel Yönetimi Değişkenleri
        private List<string> selectedImagePaths = new List<string>(); // Sol formda yüklenmeyi bekleyen/mevcut aktif görseller
        private List<Image> currentNoteImages = new List<Image>(); // Detay kartında gösterilen veritabanından çekilmiş görseller
        private int selectedNoteID = 0; // DataGrid'den seçilen notun ID'si

        public NotesForm()
        {
            InitializeComponent();
            this.Load += NotesForm_Load;
        }

        private void NotesForm_Load(object sender, EventArgs e)
        {
            // Event bağlantılarını bağla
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

            if (btnFilter != null) btnFilter.Click += btnFilter_Click;
            if (btnClearFilter != null) btnClearFilter.Click += btnClearFilter_Click;

            if (btnSave != null) btnSave.Click += btnSave_Click;
            if (btnUpdate != null) btnUpdate.Click += btnUpdate_Click;
            if (btnDelete != null) btnDelete.Click += btnDelete_Click;
            if (btnClear != null) btnClear.Click += btnClear_Click;
            if (btnSelectImage != null) btnSelectImage.Click += btnSelectImage_Click;

            if (pbDetailMainPreview != null)
            {
                pbDetailMainPreview.Click -= pbDetailMainPreview_Click;
                pbDetailMainPreview.Click += pbDetailMainPreview_Click;
                pbDetailMainPreview.Cursor = Cursors.Hand;
            }

            // Sol Görsel Önizleme Alanı Scrollbar Gizleme Dinleyicileri
            if (flpMiniPreviews != null)
            {
                flpMiniPreviews.ControlAdded += (s, ev) => HideLeftScrollbar();
                flpMiniPreviews.ControlRemoved += (s, ev) => HideLeftScrollbar();
                flpMiniPreviews.MouseEnter += (s, ev) => HideLeftScrollbar();
            }

            // Açılış Yüklemeleri
            LoadStatusComboBox();
            LoadUsersToComboBox();
            LoadFilterComboBoxes();
            LoadNotes();
            ClearDetailCard();
            UpdateSaveButtonState();
        }

        /// Sol paneldeki dikey gri kaydırma çubuğunu gizler (Tekerlekle kaydırma aktif kalır).
        private void HideLeftScrollbar()
        {
            if (flpMiniPreviews != null && flpMiniPreviews.IsHandleCreated)
            {
                ShowScrollBar(flpMiniPreviews.Handle, SB_VERT, false);
            }
        }

        /// Sol formun durumunu kontrol ederek Kaydet butonunu aktif/pasif yapar
        private void UpdateSaveButtonState()
        {
            if (btnSave == null) return;

            // Eğer DataGrid'den bir not seçildiyse VEYA sol form alanlarından birisi doluysa Kaydet butonunu pasif yap
            bool hasSelectedNote = selectedNoteID > 0;
            bool isFormFilled = (txtTitle != null && !string.IsNullOrWhiteSpace(txtTitle.Text)) ||
                                (txtContent != null && !string.IsNullOrWhiteSpace(txtContent.Text)) ||
                                (selectedImagePaths != null && selectedImagePaths.Count > 0);

            if (hasSelectedNote || isFormFilled)
            {
                btnSave.Enabled = false;
            }
            else
            {
                btnSave.Enabled = true;
            }
        }

        #region KARE POP-UP RESİM BÜYÜTME VE ZOOM METODLARI

        private void ShowMaximizedImage(Image originalImage)
        {
            if (originalImage == null) return;

            using (Form imageViewer = new Form())
            {
                imageViewer.Text = "Not Görseli Önizleme";
                imageViewer.Size = new Size(650, 650);
                imageViewer.StartPosition = FormStartPosition.CenterParent;
                imageViewer.FormBorderStyle = FormBorderStyle.FixedDialog;
                imageViewer.MaximizeBox = false;
                imageViewer.MinimizeBox = false;
                imageViewer.BackColor = Color.FromArgb(20, 20, 20);

                Panel pnlContainer = new Panel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    BackColor = Color.FromArgb(20, 20, 20)
                };

                PictureBox pbLarge = new PictureBox
                {
                    Image = originalImage,
                    Cursor = Cursors.Hand
                };

                float zoomFactor = 1.0f;
                bool isDragging = false;
                Point dragStartPoint = Point.Empty;

                Action updateLayout = () =>
                {
                    if (zoomFactor <= 1.0f)
                    {
                        pbLarge.Size = pnlContainer.ClientSize;
                        pbLarge.Location = new Point(0, 0);
                        pbLarge.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                    else
                    {
                        float ratioX = (float)pnlContainer.ClientSize.Width / originalImage.Width;
                        float ratioY = (float)pnlContainer.ClientSize.Height / originalImage.Height;
                        float baseRatio = Math.Min(ratioX, ratioY);

                        int baseWidth = (int)(originalImage.Width * baseRatio);
                        int baseHeight = (int)(originalImage.Height * baseRatio);

                        int newWidth = (int)(baseWidth * zoomFactor);
                        int newHeight = (int)(baseHeight * zoomFactor);

                        pbLarge.Size = new Size(newWidth, newHeight);

                        int locX = newWidth < pnlContainer.ClientSize.Width ? (pnlContainer.ClientSize.Width - newWidth) / 2 : 0;
                        int locY = newHeight < pnlContainer.ClientSize.Height ? (pnlContainer.ClientSize.Height - newHeight) / 2 : 0;

                        pbLarge.Location = new Point(locX, locY);
                        pbLarge.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                };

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

                pnlContainer.MouseWheel += (s, e) =>
                {
                    Point mousePos = pnlContainer.PointToClient(Cursor.Position);
                    float targetZoom = zoomFactor;

                    if (e.Delta > 0)
                    {
                        if (targetZoom < 5.0f) targetZoom += 0.25f;
                    }
                    else
                    {
                        if (targetZoom > 1.0f) targetZoom -= 0.25f;
                    }

                    if (targetZoom != zoomFactor)
                    {
                        applyZoom(targetZoom, mousePos);
                    }
                };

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

                pbLarge.DoubleClick += (s, e) => imageViewer.Close();

                pnlContainer.Controls.Add(pbLarge);
                imageViewer.Controls.Add(pnlContainer);

                imageViewer.Shown += (s, e) =>
                {
                    updateLayout();
                    pnlContainer.Focus();
                };

                imageViewer.ShowDialog(this);
            }
        }

        #endregion

        #region YARDIMCI METODLAR VE VERİTABANI GÖRSEL YÖNETİMİ

        /// Sol taraftaki önizleme alanına (flpMiniPreviews) sağ üst köşesinde ÇARPI (✕) butonu olan resim ekler.       
        private void AddImageToSolPreview(string filePath)
        {
            if (!File.Exists(filePath)) return;

            Panel itemPanel = new Panel
            {
                Size = new Size(64, 64),
                Margin = new Padding(3),
                Tag = filePath,
                BackColor = Color.FromArgb(40, 40, 40)
            };

            PictureBox pbMini = new PictureBox
            {
                Size = new Size(64, 64),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.None,
                Dock = DockStyle.Fill,
                Cursor = Cursors.Hand
            };

            try
            {
                using (MemoryStream ms = new MemoryStream(File.ReadAllBytes(filePath)))
                {
                    pbMini.Image = Image.FromStream(ms);
                }
            }
            catch { return; }

            Button btnRemove = new Button
            {
                Text = "✕",
                Size = new Size(18, 18),
                Location = new Point(44, 2),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Visible = false,
                Font = new Font("Segoe UI", 7, FontStyle.Bold)
            };
            btnRemove.FlatAppearance.BorderSize = 0;

            System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
            gp.AddEllipse(0, 0, btnRemove.Width, btnRemove.Height);
            btnRemove.Region = new Region(gp);

            void ShowRemoveButton(object s, EventArgs e) => btnRemove.Visible = true;
            void HideRemoveButton(object s, EventArgs e)
            {
                Point p = itemPanel.PointToClient(Cursor.Position);
                if (!itemPanel.ClientRectangle.Contains(p))
                {
                    btnRemove.Visible = false;
                }
            }

            itemPanel.MouseEnter += ShowRemoveButton;
            pbMini.MouseEnter += ShowRemoveButton;
            btnRemove.MouseEnter += ShowRemoveButton;

            itemPanel.MouseLeave += HideRemoveButton;
            pbMini.MouseLeave += HideRemoveButton;
            btnRemove.MouseLeave += HideRemoveButton;

            pbMini.Click += (s, e) =>
            {
                if (pbMini.Image != null) ShowMaximizedImage(pbMini.Image);
            };

            btnRemove.Click += (s, e) =>
            {
                selectedImagePaths.Remove(filePath);

                if (pbMini.Image != null)
                {
                    Image temp = pbMini.Image;
                    pbMini.Image = null;
                    temp.Dispose();
                }

                if (flpMiniPreviews != null)
                {
                    flpMiniPreviews.Controls.Remove(itemPanel);
                    itemPanel.Dispose();
                }

                if (lblImagePath != null)
                    lblImagePath.Text = $"Seçilen Görsel: {selectedImagePaths.Count} Adet";

                UpdateSaveButtonState();
            };

            itemPanel.Controls.Add(btnRemove);
            itemPanel.Controls.Add(pbMini);
            btnRemove.BringToFront();

            if (flpMiniPreviews != null)
            {
                flpMiniPreviews.Controls.Add(itemPanel);
                HideLeftScrollbar();
            }
        }

        private void ClearDetailCard()
        {
            if (txtDetailDescription != null) txtDetailDescription.Clear();

            if (pbDetailMainPreview != null && pbDetailMainPreview.Image != null)
            {
                Image oldImg = pbDetailMainPreview.Image;
                pbDetailMainPreview.Image = null;
                oldImg.Dispose();
            }

            foreach (var img in currentNoteImages)
            {
                img?.Dispose();
            }
            currentNoteImages.Clear();
            RenderGalleryImages();
        }

        // Veritabanından (Images Tablosu) NoteID'ye göre resimleri binary (byte[]) olarak çeker
        private void LoadNoteImagesFromDb(int noteId)
        {
            ClearSolFormPreviews();

            foreach (var img in currentNoteImages)
            {
                img?.Dispose();
            }
            currentNoteImages.Clear();

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    string query = "SELECT ImageData FROM Images WHERE NoteID = @noteID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@noteID", noteId);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            if (dr["ImageData"] != DBNull.Value)
                            {
                                byte[] imgBytes = (byte[])dr["ImageData"];
                                using (MemoryStream ms = new MemoryStream(imgBytes))
                                {
                                    Image img = Image.FromStream(ms);
                                    currentNoteImages.Add(new Bitmap(img));
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(UserSession.CurrentUserID, "Hata", "Not resimleri çekilemedi: " + ex.Message);
            }

            RenderGalleryImages();
        }

        // Dosya yolundan seçilen resimleri veritabanına Images tablosuna kaydeder
        private void SaveNoteImagesToDatabase(int noteId, List<string> imagePaths, SqlConnection conn, SqlTransaction trans = null)
        {
            foreach (string path in imagePaths)
            {
                if (File.Exists(path))
                {
                    byte[] imageBytes = File.ReadAllBytes(path);

                    string imgQuery = @"INSERT INTO Images (NoteID, ImagePath, ImageData, UploadedAt) 
                                        VALUES (@noteID, @imagePath, @imageData, GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(imgQuery, conn, trans))
                    {
                        cmd.Parameters.AddWithValue("@noteID", noteId);
                        cmd.Parameters.AddWithValue("@imagePath", path);
                        cmd.Parameters.AddWithValue("@imageData", imageBytes);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private void RenderGalleryImages()
        {
            if (pbDetailMainPreview != null && pbDetailMainPreview.Image != null)
            {
                Image oldImg = pbDetailMainPreview.Image;
                pbDetailMainPreview.Image = null;
                oldImg.Dispose();
            }

            if (pnlGallery != null)
            {
                for (int i = pnlGallery.Controls.Count - 1; i >= 0; i--)
                {
                    Control c = pnlGallery.Controls[i];
                    if (c is PictureBox pb)
                    {
                        if (pb.Image != null)
                        {
                            Image tempImg = pb.Image;
                            pb.Image = null;
                            tempImg.Dispose();
                        }
                    }
                    c.Dispose();
                }
                pnlGallery.Controls.Clear();
            }

            if (currentNoteImages == null || currentNoteImages.Count == 0) return;

            if (pbDetailMainPreview != null)
            {
                pbDetailMainPreview.Image = new Bitmap(currentNoteImages[0]);
            }

            foreach (Image img in currentNoteImages)
            {
                PictureBox pb = new PictureBox
                {
                    Size = new Size(55, 55),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BorderStyle = BorderStyle.FixedSingle,
                    Cursor = Cursors.Hand,
                    Margin = new Padding(3),
                    Image = new Bitmap(img)
                };

                pb.Click += (s, e) =>
                {
                    if (pb.Image != null)
                    {
                        if (pbDetailMainPreview != null && pbDetailMainPreview.Image != null)
                        {
                            Image oldImg = pbDetailMainPreview.Image;
                            pbDetailMainPreview.Image = null;
                            oldImg.Dispose();
                        }

                        if (pbDetailMainPreview != null)
                            pbDetailMainPreview.Image = new Bitmap(pb.Image);
                    }
                };

                pb.DoubleClick += (s, e) =>
                {
                    if (pb.Image != null)
                    {
                        ShowMaximizedImage(pb.Image);
                    }
                };

                if (pnlGallery != null)
                    pnlGallery.Controls.Add(pb);
            }
        }

        private void ClearSolFormPreviews()
        {
            selectedImagePaths.Clear();
            if (lblImagePath != null)
                lblImagePath.Text = "Seçilen Görsel: 0 Adet";

            if (flpMiniPreviews != null)
            {
                for (int i = flpMiniPreviews.Controls.Count - 1; i >= 0; i--)
                {
                    Control c = flpMiniPreviews.Controls[i];
                    c.Dispose();
                }
                flpMiniPreviews.Controls.Clear();
            }
        }

        #endregion

        #region KULLANICI, DURUM VE NOT YÜKLEME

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
                    cmbStatus.SelectedIndex = 0;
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

                    DataTable dtForm = dt.Copy();
                    DataRow rowForm = dtForm.NewRow();
                    rowForm["UserID"] = DBNull.Value;
                    rowForm["FullName"] = "Kişisel Not";
                    dtForm.Rows.InsertAt(rowForm, 0);

                    if (cmbReceiverUser != null)
                    {
                        cmbReceiverUser.DataSource = dtForm;
                        cmbReceiverUser.DisplayMember = "FullName";
                        cmbReceiverUser.ValueMember = "UserID";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcı listesi yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadFilterComboBoxes()
        {
            // Durum Filtre ComboBox Yükleme
            if (cmbFilterStatus != null)
            {
                cmbFilterStatus.Items.Clear();
                cmbFilterStatus.Items.Add("Tüm Durumlar");
                cmbFilterStatus.Items.Add("Yeni");
                cmbFilterStatus.Items.Add("Beklemede");
                cmbFilterStatus.Items.Add("Devam Ediyor");
                cmbFilterStatus.Items.Add("Tamamlandı");
                cmbFilterStatus.SelectedIndex = 0;
            }

            // Kullanıcı Filtre ComboBox Yükleme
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

                    DataRow allRow = dt.NewRow();
                    allRow["UserID"] = -1;
                    allRow["FullName"] = "Tüm Kullanıcılar";
                    dt.Rows.InsertAt(allRow, 0);

                    if (cmbFilterUser != null)
                    {
                        cmbFilterUser.DataSource = dt;
                        cmbFilterUser.DisplayMember = "FullName";
                        cmbFilterUser.ValueMember = "UserID";
                        cmbFilterUser.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(UserSession.CurrentUserID, "Hata", "Filtre kullanıcıları yüklenemedi: " + ex.Message);
            }
        }

        private void LoadNotes()
        {
            try
            {
                string searchKey = txtSearch != null ? txtSearch.Text.Trim() : "";
                string selectedStatusFilter = cmbFilterStatus != null && cmbFilterStatus.SelectedIndex > 0 ? cmbFilterStatus.SelectedItem.ToString() : null;
                int selectedUserFilter = cmbFilterUser != null && cmbFilterUser.SelectedValue != null && int.TryParse(cmbFilterUser.SelectedValue.ToString(), out int uId) ? uId : -1;

                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    string query = @"SELECT 
                                N.NoteID, 
                                N.Title AS [Başlık], 
                                N.Content AS [İçerik], 
                                ISNULL(N.Status, 'Beklemede') AS [Durum],
                                ISNULL(U1.FullName, 'Sistem') AS [Ekleyen], 
                                ISNULL(U2.FullName, 'Kişisel Not') AS [Alıcı], 
                                N.CreatedDate AS [Tarih],
                                N.ReceiverUserID
                             FROM Notes N
                             LEFT JOIN Users U1 ON N.SenderUserID = U1.UserID
                             LEFT JOIN Users U2 ON N.ReceiverUserID = U2.UserID
                             WHERE (N.ReceiverUserID = @currentUserID OR N.SenderUserID = @currentUserID)";

                    if (!string.IsNullOrEmpty(searchKey))
                    {
                        query += " AND (N.Title LIKE @search OR N.Content LIKE @search OR N.Status LIKE @search OR U1.FullName LIKE @search OR U2.FullName LIKE @search)";
                    }

                    if (!string.IsNullOrEmpty(selectedStatusFilter))
                    {
                        query += " AND N.Status = @statusFilter";
                    }

                    if (selectedUserFilter > -1)
                    {
                        query += " AND (N.SenderUserID = @userFilter OR N.ReceiverUserID = @userFilter)";
                    }

                    query += " ORDER BY N.CreatedDate DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@currentUserID", UserSession.CurrentUserID);

                    if (!string.IsNullOrEmpty(searchKey))
                        cmd.Parameters.AddWithValue("@search", "%" + searchKey + "%");

                    if (!string.IsNullOrEmpty(selectedStatusFilter))
                        cmd.Parameters.AddWithValue("@statusFilter", selectedStatusFilter);

                    if (selectedUserFilter > -1)
                        cmd.Parameters.AddWithValue("@userFilter", selectedUserFilter);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dgvNotes != null)
                    {
                        dgvNotes.DataSource = null;
                        dgvNotes.AutoGenerateColumns = true;
                        dgvNotes.DataSource = dt;

                        if (dgvNotes.Columns["NoteID"] != null) dgvNotes.Columns["NoteID"].Visible = false;
                        if (dgvNotes.Columns["ReceiverUserID"] != null) dgvNotes.Columns["ReceiverUserID"].Visible = false;

                        dgvNotes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Notlar çekilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region DATAGRID VE ARAMA EVENT'LERİ

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadNotes();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            LoadNotes();
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            if (txtSearch != null) txtSearch.Clear();
            if (cmbFilterStatus != null && cmbFilterStatus.Items.Count > 0) cmbFilterStatus.SelectedIndex = 0;
            if (cmbFilterUser != null && cmbFilterUser.Items.Count > 0) cmbFilterUser.SelectedIndex = 0;
            LoadNotes();
        }

        private void dgvNotes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvNotes.Rows.Count)
            {
                DataGridViewRow row = dgvNotes.Rows[e.RowIndex];

                string GetValue(string colName)
                {
                    if (row.DataGridView.Columns.Contains(colName) && row.Cells[colName].Value != null)
                        return row.Cells[colName].Value.ToString();
                    return "";
                }

                int.TryParse(GetValue("NoteID"), out selectedNoteID);

                string titleVal = GetValue("Başlık");
                string contentVal = GetValue("İçerik");
                string statusVal = GetValue("Durum");
                string senderVal = GetValue("Gönderen");
                string receiverVal = GetValue("Alıcı");
                string dateVal = GetValue("Tarih");

                if (txtTitle != null) txtTitle.Text = titleVal;
                if (txtContent != null) txtContent.Text = contentVal;

                if (cmbStatus != null && !string.IsNullOrEmpty(statusVal))
                    cmbStatus.SelectedItem = statusVal;

                string receiverIDVal = GetValue("ReceiverUserID");
                if (cmbReceiverUser != null)
                {
                    if (!string.IsNullOrEmpty(receiverIDVal) && int.TryParse(receiverIDVal, out int recID))
                        cmbReceiverUser.SelectedValue = recID;
                    else
                        cmbReceiverUser.SelectedIndex = 0;
                }

                if (txtDetailDescription != null)
                {
                    txtDetailDescription.Text = $"📌 Başlık: {titleVal}\r\n" +
                                                $"🔄 Durum: {statusVal}\r\n" +
                                                $"👤 Ekleyen: {senderVal}\r\n" +
                                                $"📥 Alıcı: {receiverVal}\r\n" +
                                                $"📅 Tarih: {dateVal}\r\n\r\n" +
                                                $"📝 Açıklama:\r\n{contentVal}";
                }

                // Veritabanından (Images tablosu) resimleri yükle
                if (selectedNoteID > 0)
                {
                    LoadNoteImagesFromDb(selectedNoteID);
                }

                UpdateSaveButtonState();
            }
        }
        #endregion

        #region BUTON İŞLEMLERİ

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

                    string query = @"INSERT INTO Notes (Title, Content, Status, SenderUserID, ReceiverUserID, CreatedDate) 
                                     VALUES (@title, @content, @status, @senderID, @receiverID, GETDATE());
                                     SELECT SCOPE_IDENTITY();";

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

                    int newNoteID = Convert.ToInt32(cmd.ExecuteScalar());

                    if (selectedImagePaths.Count > 0 && newNoteID > 0)
                    {
                        SaveNoteImagesToDatabase(newNoteID, selectedImagePaths, conn);
                    }

                    Logger.WriteLog(UserSession.CurrentUserID, "Not Ekleme", $"'{txtTitle.Text.Trim()}' başlıklı yeni bir not eklendi.");

                    MessageBox.Show("Not başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
                MessageBox.Show("Lütfen tablodan güncellemek istediğiniz notu seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    string query = @"UPDATE Notes 
                             SET Title = @title, Content = @content, Status = @status, ReceiverUserID = @receiverID 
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

                    cmd.Parameters.AddWithValue("@noteID", selectedNoteID);

                    cmd.ExecuteNonQuery();

                    // Sol taraftan yeni seçilen resimler varsa onları veritabanına ekle
                    if (selectedImagePaths.Count > 0)
                    {
                        SaveNoteImagesToDatabase(selectedNoteID, selectedImagePaths, conn);
                    }

                    string noteTitle = txtTitle != null ? txtTitle.Text.Trim() : "";
                    Logger.WriteLog(UserSession.CurrentUserID, "Not Güncelleme", $"'{noteTitle}' başlıklı not güncellendi. (ID: {selectedNoteID})");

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
                MessageBox.Show("Lütfen tablodan silmek istediğiniz notu seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili notu ve bağlı görselleri silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = DbHelper.GetConnection())
                    {
                        if (conn.State == ConnectionState.Closed) conn.Open();

                        string deletedNoteTitle = txtTitle != null ? txtTitle.Text.Trim() : "Bilinmeyen Not";

                        // Önce bağlı resimleri siliyoruz
                        string deleteImagesQuery = "DELETE FROM Images WHERE NoteID = @noteID";
                        SqlCommand cmdImages = new SqlCommand(deleteImagesQuery, conn);
                        cmdImages.Parameters.AddWithValue("@noteID", selectedNoteID);
                        cmdImages.ExecuteNonQuery();

                        // Sonra notun kendisini siliyoruz
                        string query = "DELETE FROM Notes WHERE NoteID = @noteID";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@noteID", selectedNoteID);
                        cmd.ExecuteNonQuery();

                        Logger.WriteLog(UserSession.CurrentUserID, "Not Silme", $"'{deletedNoteTitle}' başlıklı not silindi. (ID: {selectedNoteID})");

                        MessageBox.Show("Not silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
            if (txtTitle != null) txtTitle.Clear();
            if (txtContent != null) txtContent.Clear();
            if (cmbReceiverUser != null && cmbReceiverUser.Items.Count > 0) cmbReceiverUser.SelectedIndex = 0;
            if (cmbStatus != null && cmbStatus.Items.Count > 0) cmbStatus.SelectedIndex = 0;

            selectedNoteID = 0;
            ClearSolFormPreviews();
            ClearDetailCard();

            UpdateSaveButtonState();
        }

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                ofd.Title = "Not İçin Görsel(ler) Seçin";
                ofd.Multiselect = true;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    foreach (string fileName in ofd.FileNames)
                    {
                        if (!selectedImagePaths.Contains(fileName))
                        {
                            selectedImagePaths.Add(fileName);
                            AddImageToSolPreview(fileName);
                        }
                    }

                    if (lblImagePath != null)
                        lblImagePath.Text = $"Seçilen Görsel: {selectedImagePaths.Count} Adet";
                }
            }
        }

        private void pbDetailMainPreview_Click(object sender, EventArgs e)
        {
            if (pbDetailMainPreview != null && pbDetailMainPreview.Image != null)
            {
                ShowMaximizedImage(pbDetailMainPreview.Image);
            }
        }

        #endregion

        #region EXCEL VE PDF DIŞA AKTARMA İŞLEMLERİ

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvNotes == null || dgvNotes.Rows.Count == 0)
                {
                    MessageBox.Show("Dışa aktarılacak veri bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult dialog = MessageBox.Show(
                    "Excel Rapor Türünü Seçin:\n\n" +
                    "• EVET: Tüm notlar listesini toplu Excel tablosu olarak aktarır.\n" +
                    "• HAYIR: Sadece o an seçili olan notu Excel'e aktarır.",
                    "Excel Dışa Aktarma Seçeneği",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question
                );

                if (dialog == DialogResult.Cancel) return;

                if (dialog == DialogResult.Yes)
                {
                    ExportAllNotesToExcel();
                }
                else if (dialog == DialogResult.No)
                {
                    ExportSingleNoteToExcel();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Excel işlemi sırasında bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportAllNotesToExcel()
        {
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Çalışma Kitabı|*.xlsx", FileName = "Notlar_Tüm_Rapor.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var workbook = new ClosedXML.Excel.XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Tüm Notlar");

                        int colIndex = 1;
                        foreach (DataGridViewColumn col in dgvNotes.Columns)
                        {
                            if (col.Visible)
                            {
                                var cell = worksheet.Cell(1, colIndex);
                                cell.Value = col.HeaderText;
                                cell.Style.Font.Bold = true;
                                cell.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#2980B9");
                                cell.Style.Font.FontColor = ClosedXML.Excel.XLColor.White;
                                cell.Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
                                colIndex++;
                            }
                        }

                        int rowIndex = 2;
                        foreach (DataGridViewRow row in dgvNotes.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                colIndex = 1;
                                foreach (DataGridViewColumn col in dgvNotes.Columns)
                                {
                                    if (col.Visible)
                                    {
                                        string cellValue = row.Cells[col.Index].Value?.ToString() ?? "";
                                        worksheet.Cell(rowIndex, colIndex).Value = cellValue;
                                        colIndex++;
                                    }
                                }
                                rowIndex++;
                            }
                        }

                        worksheet.Columns().AdjustToContents();

                        if (rowIndex > 2 && colIndex > 1)
                        {
                            var range = worksheet.Range(1, 1, rowIndex - 1, colIndex - 1);
                            range.Style.Border.OutsideBorder = ClosedXML.Excel.XLBorderStyleValues.Thin;
                            range.Style.Border.InsideBorder = ClosedXML.Excel.XLBorderStyleValues.Thin;
                        }

                        workbook.SaveAs(sfd.FileName);
                    }

                    MessageBox.Show("Tüm notlar Excel olarak başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void ExportSingleNoteToExcel()
        {
            if (dgvNotes.CurrentRow == null || dgvNotes.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Lütfen önce tablodan bir not seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dgvNotes.CurrentRow;

            int noteId = 0;
            if (dgvNotes.Columns.Contains("NoteID") && row.Cells["NoteID"].Value != null)
            {
                int.TryParse(row.Cells["NoteID"].Value.ToString(), out noteId);
            }

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Çalışma Kitabı|*.xlsx", FileName = $"Not_{noteId}.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var workbook = new ClosedXML.Excel.XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Not Detay");

                        int colIndex = 1;
                        foreach (DataGridViewColumn col in dgvNotes.Columns)
                        {
                            if (col.Visible)
                            {
                                var cell = worksheet.Cell(1, colIndex);
                                cell.Value = col.HeaderText;
                                cell.Style.Font.Bold = true;
                                cell.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#27AE60");
                                cell.Style.Font.FontColor = ClosedXML.Excel.XLColor.White;
                                cell.Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
                                colIndex++;
                            }
                        }

                        colIndex = 1;
                        foreach (DataGridViewColumn col in dgvNotes.Columns)
                        {
                            if (col.Visible)
                            {
                                string cellValue = row.Cells[col.Index].Value?.ToString() ?? "";
                                worksheet.Cell(2, colIndex).Value = cellValue;
                                colIndex++;
                            }
                        }

                        worksheet.Columns().AdjustToContents();

                        if (colIndex > 1)
                        {
                            var range = worksheet.Range(1, 1, 2, colIndex - 1);
                            range.Style.Border.OutsideBorder = ClosedXML.Excel.XLBorderStyleValues.Thin;
                            range.Style.Border.InsideBorder = ClosedXML.Excel.XLBorderStyleValues.Thin;
                        }

                        workbook.SaveAs(sfd.FileName);
                    }

                    MessageBox.Show("Seçili not Excel olarak başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnExportPdf_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvNotes == null || dgvNotes.Rows.Count == 0)
                {
                    MessageBox.Show("Dışa aktarılacak veri bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult dialog = MessageBox.Show(
                    "PDF Rapor Türünü Seçin:\n\n" +
                    "• EVET: Tüm notlar listesini toplu tablo olarak aktarır.\n" +
                    "• HAYIR: Seçili olan notun detaylı raporunu aktarır.",
                    "PDF Dışa Aktarma Seçeneği",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question
                );

                if (dialog == DialogResult.Cancel) return;

                if (dialog == DialogResult.Yes)
                {
                    ExportAllNotesToPdf();
                }
                else if (dialog == DialogResult.No)
                {
                    ExportSingleNoteToPdf();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("PDF işlemi sırasında bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportAllNotesToPdf()
        {
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "PDF Dosyası|*.pdf", FileName = "Notlar_Tüm_Rapor.pdf" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                    iTextSharp.text.pdf.BaseFont bf = iTextSharp.text.pdf.BaseFont.CreateFont(fontPath, iTextSharp.text.pdf.BaseFont.IDENTITY_H, iTextSharp.text.pdf.BaseFont.EMBEDDED);

                    iTextSharp.text.Font titleFont = new iTextSharp.text.Font(bf, 16, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.BLACK);
                    iTextSharp.text.Font headerFont = new iTextSharp.text.Font(bf, 10, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.WHITE);
                    iTextSharp.text.Font cellFont = new iTextSharp.text.Font(bf, 9, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);
                    iTextSharp.text.Font smallNoteFont = new iTextSharp.text.Font(bf, 7, iTextSharp.text.Font.ITALIC, iTextSharp.text.BaseColor.GRAY);

                    iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4.Rotate(), 15f, 15f, 20f, 20f);

                    using (FileStream stream = new FileStream(sfd.FileName, FileMode.Create))
                    {
                        iTextSharp.text.pdf.PdfWriter.GetInstance(pdfDoc, stream);
                        pdfDoc.Open();

                        iTextSharp.text.Paragraph title = new iTextSharp.text.Paragraph("Tüm Notlar Raporu\n\n", titleFont);
                        title.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                        pdfDoc.Add(title);

                        int visibleColumnCount = 0;
                        foreach (DataGridViewColumn col in dgvNotes.Columns)
                        {
                            if (col.Visible) visibleColumnCount++;
                        }

                        iTextSharp.text.pdf.PdfPTable pdfTable = new iTextSharp.text.pdf.PdfPTable(visibleColumnCount + 1);
                        pdfTable.WidthPercentage = 100;

                        foreach (DataGridViewColumn col in dgvNotes.Columns)
                        {
                            if (col.Visible)
                            {
                                iTextSharp.text.pdf.PdfPCell cell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(col.HeaderText, headerFont));
                                cell.BackgroundColor = new iTextSharp.text.BaseColor(41, 128, 185);
                                cell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                                cell.Padding = 6;
                                pdfTable.AddCell(cell);
                            }
                        }

                        iTextSharp.text.pdf.PdfPCell imgHeaderCell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase("Görseller", headerFont));
                        imgHeaderCell.BackgroundColor = new iTextSharp.text.BaseColor(41, 128, 185);
                        imgHeaderCell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                        imgHeaderCell.Padding = 6;
                        pdfTable.AddCell(imgHeaderCell);

                        using (SqlConnection conn = DbHelper.GetConnection())
                        {
                            if (conn.State == ConnectionState.Closed) conn.Open();

                            foreach (DataGridViewRow row in dgvNotes.Rows)
                            {
                                if (!row.IsNewRow)
                                {
                                    foreach (DataGridViewColumn col in dgvNotes.Columns)
                                    {
                                        if (col.Visible)
                                        {
                                            string cellValue = row.Cells[col.Index].Value != null ? row.Cells[col.Index].Value.ToString() : "";
                                            iTextSharp.text.pdf.PdfPCell cell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(cellValue, cellFont));
                                            cell.Padding = 5;
                                            cell.VerticalAlignment = iTextSharp.text.Element.ALIGN_MIDDLE;
                                            pdfTable.AddCell(cell);
                                        }
                                    }

                                    int rowNoteId = 0;
                                    if (dgvNotes.Columns.Contains("NoteID") && row.Cells["NoteID"].Value != null)
                                        int.TryParse(row.Cells["NoteID"].Value.ToString(), out rowNoteId);

                                    List<byte[]> rowImgBytesList = new List<byte[]>();
                                    if (rowNoteId > 0)
                                    {
                                        string imgSql = "SELECT ImageData FROM Images WHERE NoteID = @nId";
                                        using (SqlCommand cmdImg = new SqlCommand(imgSql, conn))
                                        {
                                            cmdImg.Parameters.AddWithValue("@nId", rowNoteId);
                                            using (SqlDataReader drImg = cmdImg.ExecuteReader())
                                            {
                                                while (drImg.Read())
                                                {
                                                    if (drImg["ImageData"] != DBNull.Value)
                                                        rowImgBytesList.Add((byte[])drImg["ImageData"]);
                                                }
                                            }
                                        }
                                    }

                                    if (rowImgBytesList.Count > 0)
                                    {
                                        int maxAllowed = 6;
                                        int totalCount = rowImgBytesList.Count;

                                        iTextSharp.text.pdf.PdfPTable imgSubTable = new iTextSharp.text.pdf.PdfPTable(3);
                                        imgSubTable.WidthPercentage = 100;

                                        for (int i = 0; i < Math.Min(totalCount, maxAllowed); i++)
                                        {
                                            try
                                            {
                                                iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(rowImgBytesList[i]);
                                                img.ScaleToFit(30f, 30f);

                                                iTextSharp.text.pdf.PdfPCell singleImgCell = new iTextSharp.text.pdf.PdfPCell(img);
                                                singleImgCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                                                singleImgCell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                                                singleImgCell.Padding = 1;

                                                imgSubTable.AddCell(singleImgCell);
                                            }
                                            catch { }
                                        }

                                        int addedInGrid = Math.Min(totalCount, maxAllowed);
                                        int remainder = addedInGrid % 3;
                                        if (remainder != 0)
                                        {
                                            for (int r = 0; r < (3 - remainder); r++)
                                            {
                                                iTextSharp.text.pdf.PdfPCell emptySubCell = new iTextSharp.text.pdf.PdfPCell();
                                                emptySubCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                                                imgSubTable.AddCell(emptySubCell);
                                            }
                                        }

                                        iTextSharp.text.pdf.PdfPCell containerCell = new iTextSharp.text.pdf.PdfPCell();
                                        containerCell.Padding = 3;
                                        containerCell.VerticalAlignment = iTextSharp.text.Element.ALIGN_MIDDLE;
                                        containerCell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                                        containerCell.AddElement(imgSubTable);

                                        if (totalCount > maxAllowed)
                                        {
                                            iTextSharp.text.Paragraph moreText = new iTextSharp.text.Paragraph($"(+{totalCount - maxAllowed} görsel daha)", smallNoteFont);
                                            moreText.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                                            containerCell.AddElement(moreText);
                                        }

                                        pdfTable.AddCell(containerCell);
                                    }
                                    else
                                    {
                                        iTextSharp.text.pdf.PdfPCell emptyCell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase("Görsel Yok", cellFont));
                                        emptyCell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                                        emptyCell.VerticalAlignment = iTextSharp.text.Element.ALIGN_MIDDLE;
                                        pdfTable.AddCell(emptyCell);
                                    }
                                }
                            }
                        }

                        pdfDoc.Add(pdfTable);
                        pdfDoc.Close();
                        stream.Close();
                    }

                    MessageBox.Show("Tüm notların raporu PDF olarak başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void ExportSingleNoteToPdf()
        {
            if (dgvNotes.CurrentRow == null || dgvNotes.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Lütfen önce tablodan bir not seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dgvNotes.CurrentRow;

            string GetCellValue(string columnName)
            {
                if (dgvNotes.Columns.Contains(columnName) && row.Cells[columnName].Value != null)
                    return row.Cells[columnName].Value.ToString();

                return "-";
            }

            int noteId = 0;
            int.TryParse(GetCellValue("NoteID"), out noteId);

            string baslik = GetCellValue("Başlık");
            string icerik = GetCellValue("İçerik");
            string durum = GetCellValue("Durum");
            string gonderen = GetCellValue("Gönderen");
            string alici = GetCellValue("Alıcı");
            string tarih = GetCellValue("Tarih");

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "PDF Dosyası|*.pdf", FileName = $"Not_{noteId}.pdf" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                    iTextSharp.text.pdf.BaseFont bf = iTextSharp.text.pdf.BaseFont.CreateFont(fontPath, iTextSharp.text.pdf.BaseFont.IDENTITY_H, iTextSharp.text.pdf.BaseFont.EMBEDDED);

                    iTextSharp.text.BaseColor primaryColor = new iTextSharp.text.BaseColor(34, 49, 63);
                    iTextSharp.text.BaseColor accentColor = new iTextSharp.text.BaseColor(52, 152, 219);
                    iTextSharp.text.BaseColor bgColor = new iTextSharp.text.BaseColor(248, 249, 250);
                    iTextSharp.text.BaseColor borderColor = new iTextSharp.text.BaseColor(226, 232, 240);

                    iTextSharp.text.Font titleFont = new iTextSharp.text.Font(bf, 18, iTextSharp.text.Font.BOLD, primaryColor);
                    iTextSharp.text.Font subTitleFont = new iTextSharp.text.Font(bf, 9, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.GRAY);
                    iTextSharp.text.Font sectionFont = new iTextSharp.text.Font(bf, 11, iTextSharp.text.Font.BOLD, primaryColor);
                    iTextSharp.text.Font labelFont = new iTextSharp.text.Font(bf, 9, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(100, 110, 120));
                    iTextSharp.text.Font valueFont = new iTextSharp.text.Font(bf, 10, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);

                    iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 36f, 36f, 36f, 36f);

                    using (FileStream stream = new FileStream(sfd.FileName, FileMode.Create))
                    {
                        iTextSharp.text.pdf.PdfWriter.GetInstance(pdfDoc, stream);
                        pdfDoc.Open();

                        iTextSharp.text.pdf.PdfPTable headerTable = new iTextSharp.text.pdf.PdfPTable(1);
                        headerTable.WidthPercentage = 100;

                        iTextSharp.text.pdf.PdfPCell headerCell = new iTextSharp.text.pdf.PdfPCell();
                        headerCell.Border = iTextSharp.text.Rectangle.BOTTOM_BORDER;
                        headerCell.BorderWidthBottom = 2f;
                        headerCell.BorderColorBottom = accentColor;
                        headerCell.PaddingBottom = 10f;

                        headerCell.AddElement(new iTextSharp.text.Paragraph("NOT DETAY RAPORU", titleFont));
                        headerCell.AddElement(new iTextSharp.text.Paragraph($"Rapor Oluşturulma Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}", subTitleFont));

                        headerTable.AddCell(headerCell);
                        pdfDoc.Add(headerTable);

                        pdfDoc.Add(new iTextSharp.text.Paragraph("\n"));

                        iTextSharp.text.pdf.PdfPTable infoTable = new iTextSharp.text.pdf.PdfPTable(4);
                        infoTable.WidthPercentage = 100;
                        infoTable.SetWidths(new float[] { 20f, 30f, 20f, 30f });

                        void AddInfoField(string label, string val)
                        {
                            iTextSharp.text.pdf.PdfPCell cLabel = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(label, labelFont));
                            cLabel.BackgroundColor = bgColor;
                            cLabel.Border = iTextSharp.text.Rectangle.BOX;
                            cLabel.BorderColor = borderColor;
                            cLabel.Padding = 6;

                            iTextSharp.text.pdf.PdfPCell cVal = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(val, valueFont));
                            cVal.Border = iTextSharp.text.Rectangle.BOX;
                            cVal.BorderColor = borderColor;
                            cVal.Padding = 6;

                            infoTable.AddCell(cLabel);
                            infoTable.AddCell(cVal);
                        }

                        AddInfoField("Not No:", $"#{noteId}");
                        AddInfoField("Tarih:", tarih);
                        AddInfoField("Gönderen:", gonderen);
                        AddInfoField("Alıcı:", alici);
                        AddInfoField("Durum:", durum);
                        AddInfoField("Başlık:", baslik);

                        pdfDoc.Add(infoTable);
                        pdfDoc.Add(new iTextSharp.text.Paragraph("\n"));

                        pdfDoc.Add(new iTextSharp.text.Paragraph("NOT İÇERİĞİ & DETAYLAR", sectionFont));
                        pdfDoc.Add(new iTextSharp.text.Paragraph(" "));

                        iTextSharp.text.pdf.PdfPTable descTable = new iTextSharp.text.pdf.PdfPTable(1);
                        descTable.WidthPercentage = 100;

                        iTextSharp.text.pdf.PdfPCell descCell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(string.IsNullOrWhiteSpace(icerik) ? "İçerik belirtilmemiş." : icerik, valueFont));
                        descCell.Padding = 12;
                        descCell.BackgroundColor = bgColor;
                        descCell.Border = iTextSharp.text.Rectangle.BOX;
                        descCell.BorderColor = borderColor;

                        descTable.AddCell(descCell);
                        pdfDoc.Add(descTable);
                        pdfDoc.Add(new iTextSharp.text.Paragraph("\n"));

                        List<byte[]> noteImgBytesList = new List<byte[]>();
                        if (noteId > 0)
                        {
                            using (SqlConnection conn = DbHelper.GetConnection())
                            {
                                if (conn.State == ConnectionState.Closed) conn.Open();

                                string imgSql = "SELECT ImageData FROM Images WHERE NoteID = @nId";
                                using (SqlCommand cmdImg = new SqlCommand(imgSql, conn))
                                {
                                    cmdImg.Parameters.AddWithValue("@nId", noteId);
                                    using (SqlDataReader drImg = cmdImg.ExecuteReader())
                                    {
                                        while (drImg.Read())
                                        {
                                            if (drImg["ImageData"] != DBNull.Value)
                                                noteImgBytesList.Add((byte[])drImg["ImageData"]);
                                        }
                                    }
                                }
                            }
                        }

                        if (noteImgBytesList.Count > 0)
                        {
                            pdfDoc.Add(new iTextSharp.text.Paragraph($"EKLENEN GÖRSELLER ({noteImgBytesList.Count} Adet)", sectionFont));
                            pdfDoc.Add(new iTextSharp.text.Paragraph(" "));

                            iTextSharp.text.pdf.PdfPTable imgGrid = new iTextSharp.text.pdf.PdfPTable(2);
                            imgGrid.WidthPercentage = 100;

                            foreach (byte[] imgBytes in noteImgBytesList)
                            {
                                try
                                {
                                    iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(imgBytes);
                                    img.ScaleToFit(240f, 160f);
                                    img.Alignment = iTextSharp.text.Element.ALIGN_CENTER;

                                    iTextSharp.text.pdf.PdfPCell singleCell = new iTextSharp.text.pdf.PdfPCell();
                                    singleCell.AddElement(img);
                                    singleCell.Border = iTextSharp.text.Rectangle.BOX;
                                    singleCell.BorderColor = borderColor;
                                    singleCell.BackgroundColor = bgColor;
                                    singleCell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                                    singleCell.VerticalAlignment = iTextSharp.text.Element.ALIGN_MIDDLE;
                                    singleCell.Padding = 8;

                                    imgGrid.AddCell(singleCell);
                                }
                                catch { }
                            }

                            if (noteImgBytesList.Count % 2 != 0)
                            {
                                iTextSharp.text.pdf.PdfPCell emptyCell = new iTextSharp.text.pdf.PdfPCell();
                                emptyCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                                imgGrid.AddCell(emptyCell);
                            }

                            pdfDoc.Add(imgGrid);
                        }
                        pdfDoc.Close();
                        stream.Close();
                    }

                    MessageBox.Show("Seçili notun raporu PDF olarak kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        #endregion

        private void label1_Click(object sender, EventArgs e) { }
        private void guna2Panel1_Paint(object sender, PaintEventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
    }
}