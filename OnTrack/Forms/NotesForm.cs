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
        private List<string> currentNoteImagePaths = new List<string>(); // Detay kartında gösterilen aktif görseller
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
            LoadNotes();
            ClearDetailCard();
        }

        /// Sol paneldeki dikey gri kaydırma çubuğunu gizler (Tekerlekle kaydırma aktif kalır).
        private void HideLeftScrollbar()
        {
            if (flpMiniPreviews != null && flpMiniPreviews.IsHandleCreated)
            {
                ShowScrollBar(flpMiniPreviews.Handle, SB_VERT, false);
            }
        }

        #region VERİTABANI GÖRSEL İŞLEMLERİ (BYTE ARRAY / IMAGES TABLOSU)

        /// Seçilen görselleri Images tablosuna byte[] (ImageData) ve dosya yolu olarak kaydeder.
        private void SaveNoteImagesToDatabase(int noteID, List<string> imagePaths, SqlConnection conn)
        {
            foreach (string path in imagePaths)
            {
                if (string.IsNullOrEmpty(path) || !File.Exists(path)) continue;

                byte[] imageBytes = File.ReadAllBytes(path);

                string query = "INSERT INTO Images (NoteID, ImageData, ImagePath) VALUES (@NoteID, @ImageData, @ImagePath)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@NoteID", noteID);
                    cmd.Parameters.AddWithValue("@ImageData", imageBytes);
                    cmd.Parameters.AddWithValue("@ImagePath", path);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// Seçilen nota ait görselleri veritabanından yükler.
        private void LoadNoteImagesFromDb(int noteID)
        {
            ClearSolFormPreviews();
            currentNoteImagePaths.Clear();

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                try
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    string query = "SELECT ImageData, ImagePath FROM Images WHERE NoteID = @noteID ORDER BY ImageID ASC";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@noteID", noteID);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string path = dr["ImagePath"] != DBNull.Value ? dr["ImagePath"].ToString() : "";

                            if (!string.IsNullOrEmpty(path) && File.Exists(path))
                            {
                                if (!currentNoteImagePaths.Contains(path)) currentNoteImagePaths.Add(path);
                                if (!selectedImagePaths.Contains(path)) selectedImagePaths.Add(path);
                                AddImageToSolPreview(path);
                            }
                        }
                    }

                    if (lblImagePath != null)
                        lblImagePath.Text = $"Seçilen Görsel: {selectedImagePaths.Count} Adet";

                    RenderGalleryImages();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Görseller yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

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

        #region YARDIMCI METODLAR VE DETAY KARTI HİZALAMA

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
                using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    pbMini.Image = Image.FromStream(fs);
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

            currentNoteImagePaths.Clear();
            RenderGalleryImages();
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

            if (currentNoteImagePaths == null || currentNoteImagePaths.Count == 0) return;

            string firstPath = currentNoteImagePaths[0];
            if (!string.IsNullOrEmpty(firstPath) && File.Exists(firstPath))
            {
                try
                {
                    using (MemoryStream ms = new MemoryStream(File.ReadAllBytes(firstPath)))
                    {
                        if (pbDetailMainPreview != null)
                            pbDetailMainPreview.Image = Image.FromStream(ms);
                    }
                }
                catch { }
            }

            foreach (string path in currentNoteImagePaths)
            {
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    PictureBox pb = new PictureBox
                    {
                        Size = new Size(55, 55),
                        SizeMode = PictureBoxSizeMode.Zoom,
                        BorderStyle = BorderStyle.FixedSingle,
                        Cursor = Cursors.Hand,
                        Margin = new Padding(3),
                        Tag = path
                    };

                    try
                    {
                        using (MemoryStream ms = new MemoryStream(File.ReadAllBytes(path)))
                        {
                            pb.Image = Image.FromStream(ms);
                        }
                    }
                    catch { continue; }

                    pb.Click += (s, e) =>
                    {
                        if (s is PictureBox clickedPb && clickedPb.Tag is string targetPath)
                        {
                            if (!string.IsNullOrEmpty(targetPath) && File.Exists(targetPath))
                            {
                                if (pbDetailMainPreview != null && pbDetailMainPreview.Image != null)
                                {
                                    Image oldImg = pbDetailMainPreview.Image;
                                    pbDetailMainPreview.Image = null;
                                    oldImg.Dispose();
                                }

                                try
                                {
                                    using (MemoryStream ms = new MemoryStream(File.ReadAllBytes(targetPath)))
                                    {
                                        if (pbDetailMainPreview != null)
                                            pbDetailMainPreview.Image = Image.FromStream(ms);
                                    }
                                }
                                catch { }
                            }
                        }
                    };

                    pb.DoubleClick += (s, e) =>
                    {
                        if (s is PictureBox clickedPb && clickedPb.Image != null)
                        {
                            ShowMaximizedImage(clickedPb.Image);
                        }
                    };

                    if (pnlGallery != null)
                        pnlGallery.Controls.Add(pb);
                }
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

        private void LoadNotes()
        {
            try
            {
                string searchKey = txtSearch != null ? txtSearch.Text.Trim() : "";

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
                                N.ReceiverUserID
                             FROM Notes N
                             LEFT JOIN Users U1 ON N.SenderUserID = U1.UserID
                             LEFT JOIN Users U2 ON N.ReceiverUserID = U2.UserID
                             WHERE (N.ReceiverUserID = @currentUserID OR N.SenderUserID = @currentUserID)";

                    if (!string.IsNullOrEmpty(searchKey))
                    {
                        query += " AND (N.Title LIKE @search OR N.Content LIKE @search OR N.Status LIKE @search OR U1.FullName LIKE @search OR U2.FullName LIKE @search)";
                    }

                    query += " ORDER BY N.CreatedDate DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@currentUserID", UserSession.CurrentUserID);

                    if (!string.IsNullOrEmpty(searchKey))
                        cmd.Parameters.AddWithValue("@search", "%" + searchKey + "%");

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

                // Resimleri doğrudan veritabanındaki Images tablosundan yüklüyoruz
                LoadNoteImagesFromDb(selectedNoteID);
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

                    // OUTPUT INSERTED.NoteID ile eklenen notun ID'si alınır
                    string query = @"INSERT INTO Notes (Title, Content, Status, SenderUserID, ReceiverUserID, CreatedDate) 
                                     OUTPUT INSERTED.NoteID
                                     VALUES (@title, @content, @status, @senderID, @receiverID, GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@title", txtTitle.Text.Trim());
                        cmd.Parameters.AddWithValue("@content", txtContent != null ? txtContent.Text.Trim() : "");

                        string status = (cmbStatus != null && cmbStatus.SelectedItem != null) ? cmbStatus.SelectedItem.ToString() : "Yeni";
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.Parameters.AddWithValue("@senderID", UserSession.CurrentUserID > 0 ? UserSession.CurrentUserID : (object)DBNull.Value);

                        if (cmbReceiverUser == null || cmbReceiverUser.SelectedValue == DBNull.Value || cmbReceiverUser.SelectedValue == null)
                            cmd.Parameters.AddWithValue("@receiverID", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@receiverID", cmbReceiverUser.SelectedValue);

                        // 1. Notu veritabanına kaydet ve yeni NoteID'yi al
                        int newNoteID = Convert.ToInt32(cmd.ExecuteScalar());

                        // 2. Seçilen resimleri Images tablosuna byte[] (ImageData) olarak aktar
                        SaveNoteImagesToDatabase(newNoteID, selectedImagePaths, conn);

                        Logger.WriteLog(UserSession.CurrentUserID, "Not Ekleme", $"'{txtTitle.Text.Trim()}' başlıklı yeni bir not eklendi.");

                        MessageBox.Show("Not ve resimleri başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        btnClear_Click(null, null);
                        LoadNotes();
                    }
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

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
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

                        // Eski resimleri Images tablosundan silip güncel listedekileri byte[] olarak kaydediyoruz
                        string deleteOldImagesQuery = "DELETE FROM Images WHERE NoteID = @noteID";
                        using (SqlCommand delCmd = new SqlCommand(deleteOldImagesQuery, conn))
                        {
                            delCmd.Parameters.AddWithValue("@noteID", selectedNoteID);
                            delCmd.ExecuteNonQuery();
                        }

                        SaveNoteImagesToDatabase(selectedNoteID, selectedImagePaths, conn);

                        string noteTitle = txtTitle != null ? txtTitle.Text.Trim() : "";
                        Logger.WriteLog(UserSession.CurrentUserID, "Not Güncelleme", $"'{noteTitle}' başlıklı not güncellendi. (ID: {selectedNoteID})");

                        MessageBox.Show("Not başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        btnClear_Click(null, null);
                        LoadNotes();
                    }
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

            if (MessageBox.Show("Seçili notu silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = DbHelper.GetConnection())
                    {
                        if (conn.State == ConnectionState.Closed) conn.Open();

                        string deletedNoteTitle = txtTitle != null ? txtTitle.Text.Trim() : "Bilinmeyen Not";

                        // Önce ilişkili resimleri Images tablosundan sil
                        string deleteImagesQuery = "DELETE FROM Images WHERE NoteID = @noteID";
                        using (SqlCommand delImgCmd = new SqlCommand(deleteImagesQuery, conn))
                        {
                            delImgCmd.Parameters.AddWithValue("@noteID", selectedNoteID);
                            delImgCmd.ExecuteNonQuery();
                        }

                        // Ardından notu sil
                        string query = "DELETE FROM Notes WHERE NoteID = @noteID";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@noteID", selectedNoteID);
                            cmd.ExecuteNonQuery();
                        }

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

                        iTextSharp.text.pdf.PdfPTable pdfTable = new iTextSharp.text.pdf.PdfPTable(visibleColumnCount);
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

                        if (currentNoteImagePaths.Count > 0)
                        {
                            pdfDoc.Add(new iTextSharp.text.Paragraph($"EKLENEN GÖRSELLER ({currentNoteImagePaths.Count} Adet)", sectionFont));
                            pdfDoc.Add(new iTextSharp.text.Paragraph(" "));

                            iTextSharp.text.pdf.PdfPTable imgGrid = new iTextSharp.text.pdf.PdfPTable(2);
                            imgGrid.WidthPercentage = 100;

                            foreach (string imgPath in currentNoteImagePaths)
                            {
                                try
                                {
                                    if (File.Exists(imgPath))
                                    {
                                        iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(imgPath);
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
                                }
                                catch { }
                            }

                            if (currentNoteImagePaths.Count % 2 != 0)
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