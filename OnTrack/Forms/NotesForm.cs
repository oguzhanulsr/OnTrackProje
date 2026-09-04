using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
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

        // Çoklu Görsel ve Dosya Yönetimi Değişkenleri
        private List<string> selectedImagePaths = new List<string>(); // Sol formda yüklenmeyi bekleyen aktif dosya yolları
        private List<Image> currentLoadedImages = new List<Image>(); // Detay kartında DB'den çekilen byte[] resimleri
        private int selectedNoteID = 0; // DataGrid'den seçilen notun ID'si

        // Seçilen Ek Dosya Değişkenleri (FileData - Dokümanlar için)
        private byte[] selectedNoteFileData = null;
        private string selectedNoteFileName = "";
        private string selectedNoteFileExtension = "";
        private string selectedFilePath = null;
        private byte[] selectedFileBytes = null;
        private string selectedFileName = null;
        private string selectedFileExtension = null;

        public NotesForm()
        {
            InitializeComponent();
            this.Load += NotesForm_Load;
        }

        private void NotesForm_Load(object sender, EventArgs e)
        {
            // Event bağlantılarını güvenli şekilde tekil olarak bağla (Çift Tetiklenmeyi Önler)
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

            if (btnFilter != null) { btnFilter.Click -= btnFilter_Click; btnFilter.Click += btnFilter_Click; }
            if (btnClearFilter != null) { btnClearFilter.Click -= btnClearFilter_Click; btnClearFilter.Click += btnClearFilter_Click; }

            if (btnSave != null) { btnSave.Click -= btnSave_Click; btnSave.Click += btnSave_Click; }
            if (btnUpdate != null) { btnUpdate.Click -= btnUpdate_Click; btnUpdate.Click += btnUpdate_Click; }
            if (btnDelete != null) { btnDelete.Click -= btnDelete_Click; btnDelete.Click += btnDelete_Click; }
            if (btnClear != null) { btnClear.Click -= btnClear_Click; btnClear.Click += btnClear_Click; }
            if (btnSelectImage != null) { btnSelectImage.Click -= btnSelectImage_Click; btnSelectImage.Click += btnSelectImage_Click; }

            // Dosya İşlemleri Buton Bağlantıları
            if (btnDownloadFile != null) { btnDownloadFile.Click -= btnDownloadFile_Click; btnDownloadFile.Click += btnDownloadFile_Click; }
            if (btnRemoveFileChip != null) { btnRemoveFileChip.Click -= btnRemoveFileChip_Click; btnRemoveFileChip.Click += btnRemoveFileChip_Click; }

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

        private void FileDropZone_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Tüm Dosyalar (*.*)|*.*|PDF Dosyaları (*.pdf)|*.pdf|Sıkıştırılmış Dosyalar (*.zip;*.rar)|*.zip;*.rar|Metin Dosyaları (*.txt)|*.txt";
                ofd.Title = "Ek Dosya Seçin";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    ProcessSelectedFile(ofd.FileName);
                }
            }
        }

        private void ProcessSelectedFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath)) return;

            try
            {
                selectedFilePath = filePath;
                selectedFileName = Path.GetFileName(selectedFilePath);
                selectedFileExtension = Path.GetExtension(selectedFilePath);
                selectedFileBytes = File.ReadAllBytes(selectedFilePath);

                if (lblChipFileName != null)
                {
                    lblChipFileName.Text = selectedFileName;
                    lblChipFileName.ForeColor = Color.FromArgb(40, 167, 69);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya okunurken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HideLeftScrollbar()
        {
            if (flpMiniPreviews != null && flpMiniPreviews.IsHandleCreated)
            {
                ShowScrollBar(flpMiniPreviews.Handle, SB_VERT, false);
            }
        }

        private void UpdateSaveButtonState()
        {
            if (btnSave == null) return;

            bool hasSelectedNote = selectedNoteID > 0;
            btnSave.Enabled = !hasSelectedNote;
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

        private bool IsImageFile(string filePath)
        {
            string ext = Path.GetExtension(filePath)?.ToLower();
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp" || ext == ".gif";
        }

        private byte[] ImageToByteArray(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath)) return null;
            return File.ReadAllBytes(filePath);
        }

        // Profesyonel Çarpı Butonu Oluşturucu
        private Button CreateProfessionalRemoveButton()
        {
            Button btn = new Button
            {
                Size = new Size(22, 22),
                Location = new Point(40, 2),
                BackColor = Color.FromArgb(230, 57, 70), // Modern Crimson Kırmızı
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Visible = false // Varsayılan olarak gizli
            };
            btn.FlatAppearance.BorderSize = 0;

            // Düzgün bir daire formu kazandırma
            GraphicsPath gp = new GraphicsPath();
            gp.AddEllipse(0, 0, btn.Width, btn.Height);
            btn.Region = new Region(gp);

            // Antialiasing ile pürüzsüz vektörel 'X' çizimi
            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using (Pen pen = new Pen(Color.White, 2.0f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;

                    int padding = 6;
                    e.Graphics.DrawLine(pen, padding, padding, btn.Width - padding, btn.Height - padding);
                    e.Graphics.DrawLine(pen, btn.Width - padding, padding, padding, btn.Height - padding);
                }
            };

            // Fare üzerine geldiğinde renk değişimi (Hover efekti)
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(200, 35, 51);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(230, 57, 70);

            return btn;
        }

        // 1. Yeni Dosya Eklendiğinde Sol Panele Kart Ekler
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

            bool isImg = IsImageFile(filePath);

            if (isImg)
            {
                try
                {
                    using (MemoryStream ms = new MemoryStream(File.ReadAllBytes(filePath)))
                    {
                        pbMini.Image = Image.FromStream(ms);
                    }
                }
                catch { return; }
            }
            else
            {
                Bitmap fileIcon = new Bitmap(64, 64);
                using (Graphics g = Graphics.FromImage(fileIcon))
                {
                    g.Clear(Color.FromArgb(50, 50, 65));
                    string extText = Path.GetExtension(filePath).Replace(".", "").ToUpper();
                    using (Font f = new Font("Segoe UI", 9, FontStyle.Bold))
                    using (Brush b = new SolidBrush(Color.White))
                    {
                        g.DrawString(extText, f, b, new PointF(8, 22));
                    }
                }
                pbMini.Image = fileIcon;
            }

            Button btnRemove = CreateProfessionalRemoveButton();

            // HOVER (GÖRÜNÜRLÜK) EVENT'LERİ
            void ShowRemove() { btnRemove.Visible = true; }
            void HideRemove()
            {
                Point pt = itemPanel.PointToClient(Cursor.Position);
                if (!itemPanel.ClientRectangle.Contains(pt))
                {
                    btnRemove.Visible = false;
                }
            }

            itemPanel.MouseEnter += (s, e) => ShowRemove();
            itemPanel.MouseLeave += (s, e) => HideRemove();

            pbMini.MouseEnter += (s, e) => ShowRemove();
            pbMini.MouseLeave += (s, e) => HideRemove();

            btnRemove.MouseEnter += (s, e) => ShowRemove();
            btnRemove.MouseLeave += (s, e) => HideRemove();

            pbMini.Click += (s, e) =>
            {
                if (isImg && pbMini.Image != null)
                {
                    ShowMaximizedImage(pbMini.Image);
                }
                else
                {
                    try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(filePath) { UseShellExecute = true }); } catch { }
                }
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
                    lblImagePath.Text = $"Seçilen Dosya: {flpMiniPreviews.Controls.Count} Adet";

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

            if (lblImagePath != null)
                lblImagePath.Text = $"Seçilen Dosya: {flpMiniPreviews.Controls.Count} Adet";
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

            foreach (var img in currentLoadedImages)
            {
                img?.Dispose();
            }
            currentLoadedImages.Clear();

            selectedNoteFileData = null;
            selectedNoteFileName = "";
            selectedNoteFileExtension = "";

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

            if (currentLoadedImages.Count == 0) return;

            // İlk görseli ana önizleme paneline yükle
            pbDetailMainPreview.Image = new Bitmap(currentLoadedImages[0]);

            // Galeride thumbnail olarak görselleri diz
            foreach (Image img in currentLoadedImages)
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
                    if (s is PictureBox clickedPb && clickedPb.Image != null)
                    {
                        if (pbDetailMainPreview != null && pbDetailMainPreview.Image != null)
                        {
                            Image oldImg = pbDetailMainPreview.Image;
                            pbDetailMainPreview.Image = null;
                            oldImg.Dispose();
                        }
                        pbDetailMainPreview.Image = new Bitmap(clickedPb.Image);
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

        private void ClearSolFormPreviews()
        {
            selectedImagePaths.Clear();
            selectedNoteFileData = null;
            selectedNoteFileName = "";
            selectedNoteFileExtension = "";

            selectedFilePath = null;
            selectedFileBytes = null;
            selectedFileName = null;
            selectedFileExtension = null;

            if (lblChipFileName != null)
            {
                lblChipFileName.Text = "Seçilen Dosya Yok";
                lblChipFileName.ForeColor = Color.Gray;
            }

            if (lblImagePath != null)
                lblImagePath.Text = "Seçilen Dosya: 0 Adet";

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

        private void LoadNoteImagesFromDatabase(int noteID)
        {
            currentLoadedImages.Clear();

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    string query = "SELECT ImageData FROM Images WHERE NoteID = @noteID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@noteID", noteID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (reader["ImageData"] != DBNull.Value)
                            {
                                byte[] imgData = (byte[])reader["ImageData"];
                                using (MemoryStream ms = new MemoryStream(imgData))
                                {
                                    Image img = Image.FromStream(ms);
                                    currentLoadedImages.Add(img);

                                    // Yüklenen resimleri sol taraftaki sarı ile çevrelenmiş alana aktar
                                    AddLoadedImageToSolPreview(img);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Resimler çekilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddLoadedImageToSolPreview(Image imgObj)
        {
            if (imgObj == null) return;

            Panel itemPanel = new Panel
            {
                Size = new Size(64, 64),
                Margin = new Padding(3),
                BackColor = Color.FromArgb(40, 40, 40)
            };

            PictureBox pbMini = new PictureBox
            {
                Size = new Size(64, 64),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.None,
                Dock = DockStyle.Fill,
                Cursor = Cursors.Hand,
                Image = new Bitmap(imgObj)
            };

            Button btnRemove = CreateProfessionalRemoveButton();

            // HOVER (GÖRÜNÜRLÜK) EVENT'LERİ
            void ShowRemove() { btnRemove.Visible = true; }
            void HideRemove()
            {
                Point pt = itemPanel.PointToClient(Cursor.Position);
                if (!itemPanel.ClientRectangle.Contains(pt))
                {
                    btnRemove.Visible = false;
                }
            }

            itemPanel.MouseEnter += (s, e) => ShowRemove();
            itemPanel.MouseLeave += (s, e) => HideRemove();

            pbMini.MouseEnter += (s, e) => ShowRemove();
            pbMini.MouseLeave += (s, e) => HideRemove();

            btnRemove.MouseEnter += (s, e) => ShowRemove();
            btnRemove.MouseLeave += (s, e) => HideRemove();

            pbMini.Click += (s, e) =>
            {
                if (pbMini.Image != null)
                {
                    ShowMaximizedImage(pbMini.Image);
                }
            };

            btnRemove.Click += (s, e) =>
            {
                currentLoadedImages.Remove(imgObj);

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
                    lblImagePath.Text = $"Seçilen Dosya: {flpMiniPreviews.Controls.Count} Adet";

                RenderGalleryImages();
            };

            itemPanel.Controls.Add(btnRemove);
            itemPanel.Controls.Add(pbMini);
            btnRemove.BringToFront();

            if (flpMiniPreviews != null)
            {
                flpMiniPreviews.Controls.Add(itemPanel);
                HideLeftScrollbar();
            }

            if (lblImagePath != null)
                lblImagePath.Text = $"Seçilen Dosya: {flpMiniPreviews.Controls.Count} Adet";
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
            catch { }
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
                                ISNULL(U1.FullName, 'Sistem') AS [Gönderen], 
                                ISNULL(U2.FullName, 'Kişisel Not') AS [Alıcı], 
                                N.CreatedDate AS [Tarih],
                                N.FileName,
                                N.FileData,
                                N.FileExtension,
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
                        if (dgvNotes.Columns["FileName"] != null) dgvNotes.Columns["FileName"].Visible = false;
                        if (dgvNotes.Columns["FileData"] != null) dgvNotes.Columns["FileData"].Visible = false;
                        if (dgvNotes.Columns["FileExtension"] != null) dgvNotes.Columns["FileExtension"].Visible = false;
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

                // Önce sol ve detay alanlarını temizliyoruz
                ClearSolFormPreviews();
                ClearDetailCard();

                // Veritabanından gelen Ek Dosya Bilgilerini Çek
                selectedNoteFileName = GetValue("FileName");
                selectedNoteFileExtension = GetValue("FileExtension");

                if (row.DataGridView.Columns.Contains("FileData") && row.Cells["FileData"].Value != DBNull.Value && row.Cells["FileData"].Value != null)
                {
                    selectedNoteFileData = (byte[])row.Cells["FileData"].Value;
                }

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

                // Sol taraftaki "Seçilen Dosya Yok" etiketini güncelleme kontrolü
                if (lblChipFileName != null)
                {
                    if (!string.IsNullOrEmpty(selectedNoteFileName))
                    {
                        lblChipFileName.Text = selectedNoteFileName;
                        lblChipFileName.ForeColor = Color.FromArgb(40, 167, 69);
                    }
                    else
                    {
                        lblChipFileName.Text = "Seçilen Dosya Yok";
                        lblChipFileName.ForeColor = Color.Gray;
                    }
                }

                string fileInfoText = !string.IsNullOrEmpty(selectedNoteFileName) ? $"\r\n📎 Ekli Dosya: {selectedNoteFileName}" : "";

                if (txtDetailDescription != null)
                {
                    txtDetailDescription.Text = $"📌 Başlık: {titleVal}\r\n" +
                                                $"🔄 Durum: {statusVal}\r\n" +
                                                $"👤 Ekleyen: {senderVal}\r\n" +
                                                $"📥 Alıcı: {receiverVal}\r\n" +
                                                $"📅 Tarih: {dateVal}" + fileInfoText + "\r\n\r\n" +
                                                $"📝 Açıklama:\r\n{contentVal}";
                }

                // Images Tablosundan Byte[] Fotoğrafları Yükle (Sol Panel ve Sağ Alt Panel İçin)
                LoadNoteImagesFromDatabase(selectedNoteID);

                RenderGalleryImages();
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

                    // 1. NOTU KAYDET VE YENİ OLUŞAN ID'Yİ AL
                    string query = @"INSERT INTO Notes (Title, Content, Status, SenderUserID, ReceiverUserID, FileName, FileData, FileExtension, CreatedDate) 
                                     VALUES (@title, @content, @status, @senderID, @receiverID, @fileName, @fileData, @fileExtension, GETDATE());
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

                    if (selectedFileBytes != null && selectedFileBytes.Length > 0)
                    {
                        cmd.Parameters.AddWithValue("@fileName", selectedFileName ?? (object)DBNull.Value);
                        cmd.Parameters.Add("@fileData", SqlDbType.VarBinary, -1).Value = selectedFileBytes;
                        cmd.Parameters.AddWithValue("@fileExtension", selectedFileExtension ?? (object)DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@fileName", DBNull.Value);
                        cmd.Parameters.Add("@fileData", SqlDbType.VarBinary, -1).Value = DBNull.Value;
                        cmd.Parameters.AddWithValue("@fileExtension", DBNull.Value);
                    }

                    int insertedNoteID = Convert.ToInt32(cmd.ExecuteScalar());

                    // 2. FOTOĞRAFLARI IMAGES TABLOSUNA BYTE ARRAY OLARAK KAYDET
                    string imageQuery = @"INSERT INTO Images (FeedbackID, NoteID, ImagePath, UploadedAt, ImageData) 
                                          VALUES (NULL, @NoteID, @ImagePath, GETDATE(), @ImageData)";

                    foreach (string imgPath in selectedImagePaths)
                    {
                        if (IsImageFile(imgPath))
                        {
                            byte[] imgBytes = ImageToByteArray(imgPath);
                            if (imgBytes != null)
                            {
                                using (SqlCommand imgCmd = new SqlCommand(imageQuery, conn))
                                {
                                    imgCmd.Parameters.AddWithValue("@NoteID", insertedNoteID);
                                    imgCmd.Parameters.AddWithValue("@ImagePath", Path.GetFileName(imgPath));
                                    imgCmd.Parameters.Add("@ImageData", SqlDbType.VarBinary, -1).Value = imgBytes;
                                    imgCmd.ExecuteNonQuery();
                                }
                            }
                        }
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

                    // 1. NOTES TABLOSUNU GÜNCELLE
                    string query = @"UPDATE Notes 
                     SET Title = @title, Content = @content, Status = @status, ReceiverUserID = @receiverID, 
                         FileName = @fileName, FileData = @fileData, FileExtension = @fileExtension 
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

                    if (selectedFileBytes != null && selectedFileBytes.Length > 0)
                    {
                        cmd.Parameters.AddWithValue("@fileName", selectedFileName ?? (object)DBNull.Value);
                        cmd.Parameters.Add("@fileData", SqlDbType.VarBinary, -1).Value = selectedFileBytes;
                        cmd.Parameters.AddWithValue("@fileExtension", selectedFileExtension ?? (object)DBNull.Value);
                    }
                    else if (selectedNoteFileData != null && selectedNoteFileData.Length > 0)
                    {
                        cmd.Parameters.AddWithValue("@fileName", string.IsNullOrEmpty(selectedNoteFileName) ? (object)DBNull.Value : selectedNoteFileName);
                        cmd.Parameters.Add("@fileData", SqlDbType.VarBinary, -1).Value = selectedNoteFileData;
                        cmd.Parameters.AddWithValue("@fileExtension", string.IsNullOrEmpty(selectedNoteFileExtension) ? (object)DBNull.Value : selectedNoteFileExtension);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@fileName", DBNull.Value);
                        cmd.Parameters.Add("@fileData", SqlDbType.VarBinary, -1).Value = DBNull.Value;
                        cmd.Parameters.AddWithValue("@fileExtension", DBNull.Value);
                    }

                    cmd.Parameters.AddWithValue("@noteID", selectedNoteID);
                    cmd.ExecuteNonQuery();

                    // 2. IMAGES TABLOSUNDAKİ ESKİ RESİMLERİ TEMİZLE VE GÜNCEL RESİMLERİ EKLE
                    string deleteImgs = "DELETE FROM Images WHERE NoteID = @NoteID";
                    using (SqlCommand delCmd = new SqlCommand(deleteImgs, conn))
                    {
                        delCmd.Parameters.AddWithValue("@NoteID", selectedNoteID);
                        delCmd.ExecuteNonQuery();
                    }

                    string insertImg = @"INSERT INTO Images (FeedbackID, NoteID, ImagePath, UploadedAt, ImageData) 
                                         VALUES (NULL, @NoteID, @ImagePath, GETDATE(), @ImageData)";

                    // Bilgisayardan Yeni Seçilen Görselleri Kaydet
                    foreach (string imgPath in selectedImagePaths)
                    {
                        if (IsImageFile(imgPath))
                        {
                            byte[] imgBytes = ImageToByteArray(imgPath);
                            if (imgBytes != null)
                            {
                                using (SqlCommand imgCmd = new SqlCommand(insertImg, conn))
                                {
                                    imgCmd.Parameters.AddWithValue("@NoteID", selectedNoteID);
                                    imgCmd.Parameters.AddWithValue("@ImagePath", Path.GetFileName(imgPath));
                                    imgCmd.Parameters.Add("@ImageData", SqlDbType.VarBinary, -1).Value = imgBytes;
                                    imgCmd.ExecuteNonQuery();
                                }
                            }
                        }
                    }

                    // Önceden Yüklü Olup Silinmeyen Görselleri Tekrar Kaydet
                    foreach (Image loadedImg in currentLoadedImages)
                    {
                        using (MemoryStream ms = new MemoryStream())
                        {
                            loadedImg.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                            byte[] imgBytes = ms.ToArray();

                            using (SqlCommand imgCmd = new SqlCommand(insertImg, conn))
                            {
                                imgCmd.Parameters.AddWithValue("@NoteID", selectedNoteID);
                                imgCmd.Parameters.AddWithValue("@ImagePath", "ExistingImage.png");
                                imgCmd.Parameters.Add("@ImageData", SqlDbType.VarBinary, -1).Value = imgBytes;
                                imgCmd.ExecuteNonQuery();
                            }
                        }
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

            if (MessageBox.Show("Seçili notu silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = DbHelper.GetConnection())
                    {
                        if (conn.State == ConnectionState.Closed) conn.Open();

                        string deletedNoteTitle = txtTitle != null ? txtTitle.Text.Trim() : "Bilinmeyen Not";

                        // Önce Images tablosundaki ilişkili resimleri sil
                        string deleteImgs = "DELETE FROM Images WHERE NoteID = @noteID";
                        using (SqlCommand imgCmd = new SqlCommand(deleteImgs, conn))
                        {
                            imgCmd.Parameters.AddWithValue("@noteID", selectedNoteID);
                            imgCmd.ExecuteNonQuery();
                        }

                        // Ardından ana not kaydını sil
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
                ofd.Filter = "Tüm Desteklenen Dosyalar|*.jpg;*.jpeg;*.png;*.bmp;*.txt;*.pdf;*.docx;*.xlsx;*.zip|Metin Dosyaları (*.txt)|*.txt|Görseller|*.jpg;*.jpeg;*.png;*.bmp|Tüm Dosyalar|*.*";
                ofd.Title = "Not İçin Dosya/Görsel Seçin";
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

                        // Görselleri Images Tablosundan Byte Array olarak al ve PDF'e bas
                        if (currentLoadedImages.Count > 0)
                        {
                            pdfDoc.Add(new iTextSharp.text.Paragraph($"EKLENEN GÖRSELLER ({currentLoadedImages.Count} Adet)", sectionFont));
                            pdfDoc.Add(new iTextSharp.text.Paragraph(" "));

                            iTextSharp.text.pdf.PdfPTable imgGrid = new iTextSharp.text.pdf.PdfPTable(2);
                            imgGrid.WidthPercentage = 100;

                            foreach (Image imgObj in currentLoadedImages)
                            {
                                try
                                {
                                    iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(imgObj, System.Drawing.Imaging.ImageFormat.Png);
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

                            if (currentLoadedImages.Count % 2 != 0)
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

        // Dosya Sürükle Bırak Olayları
        private void pnlFileDropZone_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        private void pnlFileDropZone_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files != null && files.Length > 0)
            {
                ProcessSelectedFile(files[0]);
                UpdateSaveButtonState();
            }
        }

        private void lblDropFileText_Click(object sender, EventArgs e)
        {
            FileDropZone_Click(sender, e);
        }

        private void btnDownloadFile_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(selectedFilePath) && File.Exists(selectedFilePath))
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(selectedFilePath) { UseShellExecute = true });
                    return;
                }

                if (selectedNoteFileData != null && selectedNoteFileData.Length > 0 && !string.IsNullOrEmpty(selectedNoteFileName))
                {
                    string tempPath = Path.Combine(Path.GetTempPath(), selectedNoteFileName);
                    File.WriteAllBytes(tempPath, selectedNoteFileData);
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(tempPath) { UseShellExecute = true });
                    return;
                }

                MessageBox.Show("Açılacak veya indirilecek geçerli bir dosya bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya açılırken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveFileChip_Click(object sender, EventArgs e)
        {
            // Yeni seçilen dosya değişkenlerini temizle
            selectedFilePath = null;
            selectedFileBytes = null;
            selectedFileName = null;
            selectedFileExtension = null;

            // DB'den gelen mevcut dosya değişkenlerini de sıfırla ki Güncelleme işlemi silindiğini anlasın!
            selectedNoteFileData = null;
            selectedNoteFileName = "";
            selectedNoteFileExtension = "";

            if (lblChipFileName != null)
            {
                lblChipFileName.Text = "Seçilen Dosya Yok";
                lblChipFileName.ForeColor = Color.Gray;
            }

            UpdateSaveButtonState();
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void guna2Panel1_Paint(object sender, PaintEventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
    }
}