using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices; // WinAPI entegrasyonu için eklendi
using System.Windows.Forms;
using OnTrack.Helpers; // DbHelper ve UserSession için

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

        /// <summary>
        /// Sol paneldeki dikey gri kaydırma çubuğunu gizler (Tekerlekle kaydırma aktif kalır).
        /// </summary>
        private void HideLeftScrollbar()
        {
            if (flpMiniPreviews != null && flpMiniPreviews.IsHandleCreated)
            {
                ShowScrollBar(flpMiniPreviews.Handle, SB_VERT, false);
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

        #region YARDIMCI METODLAR VE DETAY KARTI HİZALAMA

        /// <summary>
        /// Sol taraftaki önizleme alanına (flpMiniPreviews) sağ üst köşesinde ÇARPI (✕) butonu olan resim ekler.
        /// </summary>
        private void AddImageToSolPreview(string filePath)
        {
            if (!File.Exists(filePath)) return;

            // 1. Kapsayıcı Kart Panel (Resmi tam kaplayan şık çerçeve)
            Panel itemPanel = new Panel
            {
                Size = new Size(64, 64),
                Margin = new Padding(3),
                Tag = filePath,
                BackColor = Color.FromArgb(40, 40, 40) // Modern koyu arka plan
            };

            // 2. Resim Kutusu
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

            // 3. Şık, Yuvarlak Minimalist Çarpı Butonu
            Button btnRemove = new Button
            {
                Text = "✕",
                Size = new Size(18, 18),
                Location = new Point(44, 2), // Sağ üst köşe konumu
                BackColor = Color.FromArgb(220, 53, 69), // Yumuşak modern kırmızı
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Visible = false, // VARSAYILAN OLARAK GİZLİ (Fare gelince açılacak)
                Font = new Font("Segoe UI", 7, FontStyle.Bold)
            };
            btnRemove.FlatAppearance.BorderSize = 0;

            // Butonu Tam Yuvarlak Yapma (GraphicsPath)
            System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
            gp.AddEllipse(0, 0, btnRemove.Width, btnRemove.Height);
            btnRemove.Region = new Region(gp);

            // --- HOVER (ÜZERİNE GELİNCE GÖSTER / AYRILINCA GİZLE) MANTIĞI ---
            void ShowRemoveButton(object s, EventArgs e) => btnRemove.Visible = true;
            void HideRemoveButton(object s, EventArgs e)
            {
                // Fare panelin dışına çıktıysa gizle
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

            // --- TIKLAMA OLAYLARI ---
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

            // Elemanları Birleştir
            itemPanel.Controls.Add(btnRemove);
            itemPanel.Controls.Add(pbMini);
            btnRemove.BringToFront(); // Çarpı butonunu öne getir

            if (flpMiniPreviews != null)
            {
                flpMiniPreviews.Controls.Add(itemPanel);
                HideLeftScrollbar(); // Yeni görsel girince barı tekrar sakla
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
                        if (dgvNotes.Columns["ImagePath"] != null) dgvNotes.Columns["ImagePath"].Visible = false;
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
                string rawImagePaths = GetValue("ImagePath");

                // 1. Sol Form Metin Kutularını Doldur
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

                // 2. Sağ Alt Detay Kart Metnini Doldur
                if (txtDetailDescription != null)
                {
                    txtDetailDescription.Text = $"📌 Başlık: {titleVal}\r\n" +
                                                $"🔄 Durum: {statusVal}\r\n" +
                                                $"👤 Ekleyen: {senderVal}\r\n" +
                                                $"📥 Alıcı: {receiverVal}\r\n" +
                                                $"📅 Tarih: {dateVal}\r\n\r\n" +
                                                $"📝 Açıklama:\r\n{contentVal}";
                }

                // 3. Görselleri Temizle ve Yükle
                ClearSolFormPreviews();
                currentNoteImagePaths.Clear();

                if (!string.IsNullOrWhiteSpace(rawImagePaths))
                {
                    string[] paths = rawImagePaths.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (string path in paths)
                    {
                        string trimmedPath = path.Trim();
                        if (File.Exists(trimmedPath))
                        {
                            currentNoteImagePaths.Add(trimmedPath);
                            selectedImagePaths.Add(trimmedPath);
                            AddImageToSolPreview(trimmedPath); // Çarpı butonlu şekilde sol alana çiz
                        }
                    }

                    if (lblImagePath != null)
                        lblImagePath.Text = $"Seçilen Görsel: {selectedImagePaths.Count} Adet";
                }

                // Sağ Alt Detay Galerisini ve Ana Resmi Çiz
                RenderGalleryImages();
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

                    string joinedPaths = selectedImagePaths.Count > 0 ? string.Join("|", selectedImagePaths) : null;
                    cmd.Parameters.AddWithValue("@imagePath", string.IsNullOrEmpty(joinedPaths) ? (object)DBNull.Value : joinedPaths);

                    cmd.ExecuteNonQuery();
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

                    // Mevcut + yeni eklenen tüm görselleri birleştirir
                    string finalPaths = selectedImagePaths.Count > 0 ? string.Join("|", selectedImagePaths) : null;
                    cmd.Parameters.AddWithValue("@imagePath", string.IsNullOrEmpty(finalPaths) ? (object)DBNull.Value : finalPaths);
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

                        string query = "DELETE FROM Notes WHERE NoteID = @noteID";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@noteID", selectedNoteID);

                        cmd.ExecuteNonQuery();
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
                        // Mevcut görsel üstüne ekleme yapılması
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

        private void pnlLeft_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}