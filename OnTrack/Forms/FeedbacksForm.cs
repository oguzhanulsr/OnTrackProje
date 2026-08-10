using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices; // WinAPI Scrollbar gizleme için
using System.Windows.Forms;
using ClosedXML.Excel;
using OnTrack;

namespace OnTrackDB
{
    public partial class FeedbacksForm : Form
    {
        // WINAPI - Sol Galeri Gri Scrollbar'ını Gizleme Tanımlamaları
        [DllImport("user32.dll")]
        private static extern bool ShowScrollBar(IntPtr hWnd, int wBar, bool bShow);
        private const int SB_VERT = 1;

        // Veritabanı Bağlantı 
        private string connectionString = @"Server=DESKTOP-4E1PEIC\SQLEXPRESS;Database=OnTrackDB;Trusted_Connection=True;";

        // Seçilen resim yollarını hafızada tutacak liste
        private List<string> selectedImagePaths = new List<string>();

        // Seçili kaydın ID'sini tutacak değişken
        private int selectedFeedbackID = 0;

        // Sağ alt galeri ve Sol önizleme için dinamik paneller
        private FlowLayoutPanel flpThumbnails;
        private FlowLayoutPanel flpMiniPreviews;

        public FeedbacksForm()
        {
            InitializeComponent();
        }

        // Form Yüklendiğinde
        private void FeedbacksForm_Load(object sender, EventArgs e)
        {
            // Sol önizleme panelini otomatik bağla
            InitMiniPreviewPanel();

            // Tıklama olaylarını garantiye alıyoruz
            if (dgvFeedbacks != null)
            {
                dgvFeedbacks.CellClick -= dgvFeedbacks_CellClick;
                dgvFeedbacks.CellClick += dgvFeedbacks_CellClick;
            }

            // Arama kutusu olayı
            if (txtSearch != null)
            {
                txtSearch.TextChanged -= txtSearch_TextChanged;
                txtSearch.TextChanged += txtSearch_TextChanged;
            }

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

            InitThumbnailPanel(); // Sağ alttaki resim galerisi panelini hazırla
            SetCurrentUserInfo(); // Oturum açan kullanıcının Ad Soyad bilgisini getir
            ListFeedbacks();      // Listeyi doldur
            ClearForm();          // Formu varsayılan duruma getir
        }

        /// Resim 2'deki (Notes) tasarımı yakalamak için sol paneldeki tekli resmi gizler 
        /// ve yerine ızgara yapılı FlowLayoutPanel'i yerleştirir.        
        private void InitMiniPreviewPanel()
        {
            if (flpMiniPreviews == null)
            {
                Control[] found = this.Controls.Find("flpMiniPreviews", true);
                if (found.Length > 0 && found[0] is FlowLayoutPanel flp)
                {
                    flpMiniPreviews = flp;
                }
                else
                {
                    flpMiniPreviews = new FlowLayoutPanel
                    {
                        Name = "flpMiniPreviews",
                        AutoScroll = true,
                        WrapContents = true,
                        BackColor = Color.Transparent
                    };

                    // Sol paneldeki büyük PictureBox'ı bulalım ki yerini onunla değiştirelim
                    PictureBox leftPb = null;
                    if (pnlLeft != null)
                    {
                        if (pbPreview != null && pbPreview.Parent == pnlLeft) leftPb = pbPreview;
                        else if (pbMiniPreview != null && pbMiniPreview.Parent == pnlLeft) leftPb = pbMiniPreview;
                    }

                    // Fallback (Bulamazsa konumuna göre sol taraftakini seçer)
                    if (leftPb == null)
                    {
                        if (pbPreview != null && pbPreview.Location.X < this.Width / 2) leftPb = pbPreview;
                        else if (pbMiniPreview != null && pbMiniPreview.Location.X < this.Width / 2) leftPb = pbMiniPreview;
                    }

                    if (leftPb != null)
                    {
                        // FlowLayoutPanel'i tam olarak sol resmin (leftPb) boyutlarına ve yerine ayarlıyoruz
                        flpMiniPreviews.Location = leftPb.Location;
                        flpMiniPreviews.Size = leftPb.Size;
                        flpMiniPreviews.Anchor = leftPb.Anchor;

                        if (leftPb.Parent != null)
                        {
                            leftPb.Parent.Controls.Add(flpMiniPreviews);
                        }
                        else
                        {
                            this.Controls.Add(flpMiniPreviews);
                        }

                        flpMiniPreviews.BringToFront();

                        // İstemediğimiz tekli büyük resmi gizliyoruz ki yerine ızgaramız gelsin
                        leftPb.Visible = false;
                    }
                    else if (pnlLeft != null)
                    {
                        // Resim alanı bulunamazsa manuel boyutlandırıp sol panele ekle
                        flpMiniPreviews.Location = new Point(10, 350);
                        flpMiniPreviews.Size = new Size(pnlLeft.Width - 20, 220);
                        flpMiniPreviews.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                        pnlLeft.Controls.Add(flpMiniPreviews);
                        flpMiniPreviews.BringToFront();
                    }
                }
            }

            // Scrollbar Gizleme Dinleyicileri
            if (flpMiniPreviews != null)
            {
                flpMiniPreviews.ControlAdded += (s, ev) => HideLeftScrollbar();
                flpMiniPreviews.ControlRemoved += (s, ev) => HideLeftScrollbar();
                flpMiniPreviews.MouseEnter += (s, ev) => HideLeftScrollbar();
            }
        }

        /// Sol paneldeki dikey gri kaydırma çubuğunu gizler.
        private void HideLeftScrollbar()
        {
            if (flpMiniPreviews != null && flpMiniPreviews.IsHandleCreated)
            {
                ShowScrollBar(flpMiniPreviews.Handle, SB_VERT, false);
            }
        }

        // Sağ alttaki detay alanına çoklu resim galerisi (FlowLayoutPanel) ekler
        private void InitThumbnailPanel()
        {
            if (pnlRightBottom != null && flpThumbnails == null)
            {
                flpThumbnails = new FlowLayoutPanel
                {
                    Dock = DockStyle.Bottom,
                    Height = 70,
                    AutoScroll = true,
                    BackColor = Color.FromArgb(241, 245, 249),
                    Padding = new Padding(5)
                };
                pnlRightBottom.Controls.Add(flpThumbnails);
                flpThumbnails.BringToFront();
            }
        }

        #region KARE POP-UP RESİM BÜYÜTME VE MOUSE WHEEL ZOOM METODLARI

        private void PictureBox_Click(object sender, EventArgs e)
        {
            if (sender is PictureBox pb)
            {
                ShowMaximizedImage(pb);
            }
        }

        private void ShowMaximizedImage(PictureBox pb)
        {
            if (pb == null || pb.Image == null) return;

            using (Form imageViewer = new Form())
            {
                imageViewer.Text = "Ekran Görüntüsü";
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

                Image originalImage = pb.Image;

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

        #region DİNAMİK SOL GALERİ VE HOVER ✕ ÇARPI MANTIĞI
        /// Sol önizleme alanına resimleri 80x80 şık kareler halinde ekler.
        private void AddImageToSolPreview(string filePath)
        {
            if (!File.Exists(filePath)) return;

            Panel itemPanel = new Panel
            {
                Size = new Size(80, 80), // Notes modülündeki gibi boyutlandırıldı
                Margin = new Padding(4),
                Tag = filePath,
                BackColor = Color.FromArgb(40, 40, 40)
            };

            PictureBox pbMini = new PictureBox
            {
                Size = new Size(80, 80),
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

            // Yuvarlak Minimalist Çarpı Butonu
            Button btnRemove = new Button
            {
                Text = "✕",
                Size = new Size(20, 20),
                Location = new Point(58, 2), // Köşeye şık bir şekilde oturtuldu
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Visible = false,
                Font = new Font("Segoe UI", 8, FontStyle.Bold)
            };
            btnRemove.FlatAppearance.BorderSize = 0;

            System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
            gp.AddEllipse(0, 0, btnRemove.Width, btnRemove.Height);
            btnRemove.Region = new Region(gp);

            // HOVER MANTIĞI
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
                ShowMaximizedImage(pbMini);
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
                    lblImagePath.Text = selectedImagePaths.Count > 0 ? $"{selectedImagePaths.Count} görsel yüklü" : "Dosya Seçilmedi";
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

        #endregion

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

                    if (dgvFeedbacks.Columns["FeedbackID"] != null) dgvFeedbacks.Columns["FeedbackID"].Visible = false;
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

                    string firstImage = selectedImagePaths.Count > 0 ? selectedImagePaths[0] : "";

                    string query = @"INSERT INTO Feedbacks (Title, Type, Status, Description, ImagePath, CreatedBy) 
                                     OUTPUT INSERTED.FeedbackID
                                     VALUES (@Title, @Type, @Status, @Description, @ImagePath, @CreatedBy)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Title", txtTitle.Text.Trim());
                    cmd.Parameters.AddWithValue("@Type", cmbType.SelectedItem != null ? cmbType.SelectedItem.ToString() : "");
                    string selectedStatus = (cmbStatus != null && cmbStatus.SelectedItem != null) ? cmbStatus.SelectedItem.ToString() : "Yeni";
                    cmd.Parameters.AddWithValue("@Status", selectedStatus);
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@ImagePath", string.IsNullOrEmpty(firstImage) ? (object)DBNull.Value : firstImage);

                    string createdByText = !string.IsNullOrWhiteSpace(txtCreatedBy.Text) ? txtCreatedBy.Text.Trim() : "Anonim";
                    cmd.Parameters.AddWithValue("@CreatedBy", createdByText);

                    int newFeedbackID = Convert.ToInt32(cmd.ExecuteScalar());

                    SaveImagesToDatabase(newFeedbackID, selectedImagePaths, conn);

                    MessageBox.Show("Yeni geri bildirim ve görseller başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

                    string firstImage = selectedImagePaths.Count > 0 ? selectedImagePaths[0] : "";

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
                    cmd.Parameters.AddWithValue("@ImagePath", string.IsNullOrEmpty(firstImage) ? (object)DBNull.Value : firstImage);
                    cmd.Parameters.AddWithValue("@ID", selectedFeedbackID);

                    cmd.ExecuteNonQuery();

                    string deleteQuery = "DELETE FROM FeedbackImages WHERE FeedbackID = @FeedbackID";
                    SqlCommand delCmd = new SqlCommand(deleteQuery, conn);
                    delCmd.Parameters.AddWithValue("@FeedbackID", selectedFeedbackID);
                    delCmd.ExecuteNonQuery();

                    SaveImagesToDatabase(selectedFeedbackID, selectedImagePaths, conn);

                    MessageBox.Show("Seçili kayıt ve görseller başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

            DialogResult result = MessageBox.Show("Bu geri bildirimi ve bağlı tüm resimleri silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();

                        string deleteImgQuery = "DELETE FROM FeedbackImages WHERE FeedbackID = @ID";
                        SqlCommand cmdImg = new SqlCommand(deleteImgQuery, conn);
                        cmdImg.Parameters.AddWithValue("@ID", selectedFeedbackID);
                        cmdImg.ExecuteNonQuery();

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

        // 5. TEMİZLE BUTONU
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
                ofd.Title = "Ekran Görüntüsü veya Görselleri Seçiniz";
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
                    {
                        lblImagePath.Text = $"{selectedImagePaths.Count} adet görsel yüklü";
                    }

                    if (selectedImagePaths.Count > 0 && File.Exists(selectedImagePaths[0]))
                    {
                        LoadImageToPictureBox(pbPreview, selectedImagePaths[0]);
                        LoadImageToPictureBox(pbMiniPreview, selectedImagePaths[0]);
                    }
                }
            }
        }

        // 7. TABLODAN SATIR SEÇİLDİĞİNDE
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

                string idVal = GetValue("FeedbackID", 0);
                if (!string.IsNullOrEmpty(idVal))
                {
                    selectedFeedbackID = Convert.ToInt32(idVal);
                }

                txtTitle.Text = GetValue("Başlık", 1);
                txtDescription.Text = GetValue("Açıklama", 4);
                txtCreatedBy.Text = GetValue("Ekleyen", 5);

                string typeVal = GetValue("Tür", 2).Trim();
                if (!string.IsNullOrEmpty(typeVal) && cmbType != null)
                {
                    int index = cmbType.FindStringExact(typeVal);
                    cmbType.SelectedIndex = index != -1 ? index : cmbType.FindString(typeVal);
                }

                string statusVal = GetValue("Durum", 3).Trim();
                if (!string.IsNullOrEmpty(statusVal) && cmbStatus != null)
                {
                    int statusIndex = cmbStatus.FindStringExact(statusVal);
                    cmbStatus.SelectedIndex = statusIndex != -1 ? statusIndex : cmbStatus.FindString(statusVal);
                }

                string titleVal = GetValue("Başlık", 1);
                string senderVal = GetValue("Ekleyen", 5);
                string dateVal = GetValue("Tarih", 6);
                string contentVal = GetValue("Açıklama", 4);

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

                LoadFeedbackImages(selectedFeedbackID);
            }
        }

        private void LoadFeedbackImages(int feedbackID)
        {
            ClearImagePreviews();
            selectedImagePaths.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT ImagePath FROM FeedbackImages WHERE FeedbackID = @FeedbackID ORDER BY ImageID ASC";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@FeedbackID", feedbackID);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string path = dr["ImagePath"].ToString();
                            if (!string.IsNullOrEmpty(path) && File.Exists(path))
                            {
                                selectedImagePaths.Add(path);
                            }
                        }
                    }

                    if (selectedImagePaths.Count == 0)
                    {
                        string oldQuery = "SELECT ImagePath FROM Feedbacks WHERE FeedbackID = @FeedbackID";
                        SqlCommand oldCmd = new SqlCommand(oldQuery, conn);
                        oldCmd.Parameters.AddWithValue("@FeedbackID", feedbackID);
                        object result = oldCmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value && File.Exists(result.ToString()))
                        {
                            selectedImagePaths.Add(result.ToString());
                        }
                    }

                    if (selectedImagePaths.Count > 0)
                    {
                        if (lblImagePath != null)
                            lblImagePath.Text = $"{selectedImagePaths.Count} görsel yüklü";

                        foreach (string imgPath in selectedImagePaths)
                        {
                            AddImageToSolPreview(imgPath);
                        }

                        // Önizleme sadece sağdaki panele gönderiliyor, sol paneldeki büyük resmi kapattık!
                        LoadImageToPictureBox(pbPreview, selectedImagePaths[0]);
                        LoadImageToPictureBox(pbMiniPreview, selectedImagePaths[0]);

                        if (flpThumbnails != null)
                        {
                            flpThumbnails.Controls.Clear();

                            foreach (string imgPath in selectedImagePaths)
                            {
                                PictureBox thumb = new PictureBox
                                {
                                    Size = new Size(60, 50),
                                    SizeMode = PictureBoxSizeMode.Zoom,
                                    Cursor = Cursors.Hand,
                                    Margin = new Padding(3),
                                    BorderStyle = BorderStyle.FixedSingle,
                                    Tag = imgPath
                                };

                                using (FileStream fs = new FileStream(imgPath, FileMode.Open, FileAccess.Read))
                                {
                                    thumb.Image = Image.FromStream(fs);
                                }

                                thumb.Click += (s, e) =>
                                {
                                    if (s is PictureBox p && p.Tag != null)
                                    {
                                        LoadImageToPictureBox(pbPreview, p.Tag.ToString());
                                        LoadImageToPictureBox(pbMiniPreview, p.Tag.ToString());
                                    }
                                };

                                flpThumbnails.Controls.Add(thumb);
                            }
                        }
                    }
                    else
                    {
                        if (lblImagePath != null) lblImagePath.Text = "Görsel Yok";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Resimler yüklenirken hata: " + ex.Message);
                }
            }
        }

        private void LoadImageToPictureBox(PictureBox pb, string path)
        {
            if (pb == null || !File.Exists(path)) return;
            if (pb.Image != null)
            {
                Image oldImg = pb.Image;
                pb.Image = null;
                oldImg.Dispose();
            }

            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
            {
                pb.Image = Image.FromStream(fs);
                pb.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void SaveImagesToDatabase(int feedbackID, List<string> imagePaths, SqlConnection conn)
        {
            foreach (string path in imagePaths)
            {
                if (string.IsNullOrEmpty(path)) continue;

                string query = "INSERT INTO FeedbackImages (FeedbackID, ImagePath) VALUES (@FeedbackID, @ImagePath)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FeedbackID", feedbackID);
                cmd.Parameters.AddWithValue("@ImagePath", path);
                cmd.ExecuteNonQuery();
            }
        }

        // 8. ANLIK ARAMA YAPMA
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ListFeedbacks(txtSearch.Text.Trim());
        }

        #region DIŞA AKTAR (EXCEL & PDF) METOTLARI

        // --- EXCEL ANA BUTON VE YARDIMCI METOTLARI ---
        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvFeedbacks == null || dgvFeedbacks.Rows.Count == 0)
                {
                    MessageBox.Show("Dışa aktarılacak veri bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kullanıcıya PDF ile aynı Seçim Sorusu Soruluyor
                DialogResult dialog = MessageBox.Show(
                    "Excel Rapor Türünü Seçin:\n\n" +
                    "• EVET: Tüm geri bildirim listesini toplu Excel tablosu olarak aktarır.\n" +
                    "• HAYIR: Sadece o an seçili olan geri bildirimi Excel'e aktarır.",
                    "Excel Dışa Aktarma Seçeneği",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question
                );

                if (dialog == DialogResult.Cancel) return;

                if (dialog == DialogResult.Yes)
                {
                    ExportAllFeedbacksToExcel();
                }
                else if (dialog == DialogResult.No)
                {
                    ExportSingleFeedbackToExcel();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Excel işlemi sırasında bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportAllFeedbacksToExcel()
        {
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Çalışma Kitabı|*.xlsx", FileName = "Geri_Bildirimler_Tüm_Rapor.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var workbook = new ClosedXML.Excel.XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Tüm Geri Bildirimler");

                        int colIndex = 1;
                        foreach (DataGridViewColumn col in dgvFeedbacks.Columns)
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
                        foreach (DataGridViewRow row in dgvFeedbacks.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                colIndex = 1;
                                foreach (DataGridViewColumn col in dgvFeedbacks.Columns)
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

                    MessageBox.Show("Tüm geri bildirimler Excel olarak başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void ExportSingleFeedbackToExcel()
        {
            if (dgvFeedbacks.CurrentRow == null || dgvFeedbacks.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Lütfen önce tablodan bir geri bildirim seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dgvFeedbacks.CurrentRow;

            int feedbackId = 0;
            if (dgvFeedbacks.Columns.Contains("FeedbackID") && row.Cells["FeedbackID"].Value != null)
            {
                int.TryParse(row.Cells["FeedbackID"].Value.ToString(), out feedbackId);
            }

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Çalışma Kitabı|*.xlsx", FileName = $"Geri_Bildirim_{feedbackId}.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var workbook = new ClosedXML.Excel.XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Geri Bildirim Detay");

                        int colIndex = 1;
                        foreach (DataGridViewColumn col in dgvFeedbacks.Columns)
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
                        foreach (DataGridViewColumn col in dgvFeedbacks.Columns)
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

                    MessageBox.Show("Seçili geri bildirim Excel olarak başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // --- PDF ANA BUTON VE YARDIMCI METOTLARI ---
        private void btnExportPdf_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvFeedbacks == null || dgvFeedbacks.Rows.Count == 0)
                {
                    MessageBox.Show("Dışa aktarılacak veri bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 1. Kullanıcıya Seçim Sor
                DialogResult dialog = MessageBox.Show(
                    "PDF Rapor Türünü Seçin:\n\n" +
                    "• EVET: Tüm geri bildirim listesini toplu tablo olarak aktarır.\n" +
                    "• HAYIR: Seçili olan geri bildirimin detaylı raporunu aktarır.",
                    "PDF Dışa Aktarma Seçeneği",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question
                );

                if (dialog == DialogResult.Cancel) return;

                // --- SEÇENEK 1: TÜM LİSTEYİ DIŞA AKTAR (EVET) ---
                if (dialog == DialogResult.Yes)
                {
                    ExportAllFeedbacksToPdf();
                }
                // --- SEÇENEK 2: SADECE SEÇİLİ KAYDI DIŞA AKTAR (HAYIR) ---
                else if (dialog == DialogResult.No)
                {
                    ExportSingleFeedbackToPdf();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("PDF işlemi sırasında bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // TÜM LİSTEYİ TOPLU PDF YAPMA
        private void ExportAllFeedbacksToPdf()
        {
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "PDF Dosyası|*.pdf", FileName = "Geri_Bildirimler_Tüm_Rapor.pdf" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                    iTextSharp.text.pdf.BaseFont bf = iTextSharp.text.pdf.BaseFont.CreateFont(fontPath, iTextSharp.text.pdf.BaseFont.IDENTITY_H, iTextSharp.text.pdf.BaseFont.EMBEDDED);

                    iTextSharp.text.Font titleFont = new iTextSharp.text.Font(bf, 16, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.BLACK);
                    iTextSharp.text.Font headerFont = new iTextSharp.text.Font(bf, 10, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.WHITE);
                    iTextSharp.text.Font cellFont = new iTextSharp.text.Font(bf, 9, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);
                    iTextSharp.text.Font smallNoteFont = new iTextSharp.text.Font(bf, 7, iTextSharp.text.Font.ITALIC, iTextSharp.text.BaseColor.GRAY);

                    // Yatay A4 (Landscape)
                    iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4.Rotate(), 15f, 15f, 20f, 20f);

                    using (FileStream stream = new FileStream(sfd.FileName, FileMode.Create))
                    {
                        iTextSharp.text.pdf.PdfWriter.GetInstance(pdfDoc, stream);
                        pdfDoc.Open();

                        iTextSharp.text.Paragraph title = new iTextSharp.text.Paragraph("Tüm Geri Bildirimler Raporu\n\n", titleFont);
                        title.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                        pdfDoc.Add(title);

                        int visibleColumnCount = 0;
                        foreach (DataGridViewColumn col in dgvFeedbacks.Columns)
                        {
                            if (col.Visible) visibleColumnCount++;
                        }

                        iTextSharp.text.pdf.PdfPTable pdfTable = new iTextSharp.text.pdf.PdfPTable(visibleColumnCount + 1);
                        pdfTable.WidthPercentage = 100;

                        // Sütun Oranları (Başlık, Tür, Durum, Açıklama, Ekleyen, Tarih, Görseller)
                        float[] widths = new float[] { 14f, 7f, 8f, 32f, 12f, 12f, 15f };
                        pdfTable.SetWidths(widths);

                        // Tablo Başlıkları
                        foreach (DataGridViewColumn col in dgvFeedbacks.Columns)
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

                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            conn.Open();

                            foreach (DataGridViewRow row in dgvFeedbacks.Rows)
                            {
                                if (!row.IsNewRow)
                                {
                                    foreach (DataGridViewColumn col in dgvFeedbacks.Columns)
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

                                    List<string> imagePaths = new List<string>();
                                    if (dgvFeedbacks.Columns.Contains("FeedbackID") && row.Cells["FeedbackID"].Value != null)
                                    {
                                        int fId = Convert.ToInt32(row.Cells["FeedbackID"].Value);
                                        string imgQuery = "SELECT ImagePath FROM FeedbackImages WHERE FeedbackID = @fId ORDER BY ImageID ASC";
                                        using (SqlCommand cmdImg = new SqlCommand(imgQuery, conn))
                                        {
                                            cmdImg.Parameters.AddWithValue("@fId", fId);
                                            using (SqlDataReader reader = cmdImg.ExecuteReader())
                                            {
                                                while (reader.Read())
                                                {
                                                    string p = reader["ImagePath"] != DBNull.Value ? reader["ImagePath"].ToString() : "";
                                                    if (!string.IsNullOrEmpty(p) && File.Exists(p)) imagePaths.Add(p);
                                                }
                                            }
                                        }
                                    }

                                    // Max 6 Görsel Gösterimi (Taşmayı Önler)
                                    if (imagePaths.Count > 0)
                                    {
                                        int maxAllowed = 6;
                                        int totalCount = imagePaths.Count;

                                        iTextSharp.text.pdf.PdfPTable imgSubTable = new iTextSharp.text.pdf.PdfPTable(3);
                                        imgSubTable.WidthPercentage = 100;

                                        for (int i = 0; i < Math.Min(totalCount, maxAllowed); i++)
                                        {
                                            try
                                            {
                                                iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(imagePaths[i]);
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

                    MessageBox.Show("Tüm listenin raporu PDF olarak başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // SADECE SEÇİLİ TEK KAYDI PDF YAPMA
        private void ExportSingleFeedbackToPdf()
        {
            if (dgvFeedbacks.CurrentRow == null || dgvFeedbacks.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Lütfen önce tablodan bir geri bildirim seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dgvFeedbacks.CurrentRow;

            // Sütun değerlerini güvenli alma fonksiyonu (Sıra kaymasını önler)
            string GetCellValue(string columnName, int fallbackIndex)
            {
                if (dgvFeedbacks.Columns.Contains(columnName) && row.Cells[columnName].Value != null)
                    return row.Cells[columnName].Value.ToString();

                if (row.Cells.Count > fallbackIndex && row.Cells[fallbackIndex].Value != null)
                    return row.Cells[fallbackIndex].Value.ToString();

                return "-";
            }

            int feedbackId = 0;
            int.TryParse(GetCellValue("FeedbackID", 0), out feedbackId);

            string baslik = GetCellValue("Title", 1);
            string tur = GetCellValue("Type", 2);
            string durum = GetCellValue("Status", 3);
            string aciklama = GetCellValue("Description", 4);
            string ekleyen = GetCellValue("CreatedBy", 5);
            string tarih = GetCellValue("CreatedDate", 6);

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "PDF Dosyası|*.pdf", FileName = $"Geri_Bildirim_{feedbackId}.pdf" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                    iTextSharp.text.pdf.BaseFont bf = iTextSharp.text.pdf.BaseFont.CreateFont(fontPath, iTextSharp.text.pdf.BaseFont.IDENTITY_H, iTextSharp.text.pdf.BaseFont.EMBEDDED);

                    // Renk Paleti (Modern Kurumsal)
                    iTextSharp.text.BaseColor primaryColor = new iTextSharp.text.BaseColor(34, 49, 63);   // Koyu Lacivert/Gri
                    iTextSharp.text.BaseColor accentColor = new iTextSharp.text.BaseColor(52, 152, 219);  // Mavi Accent
                    iTextSharp.text.BaseColor bgColor = new iTextSharp.text.BaseColor(248, 249, 250);     // Açık Gri Arka Plan
                    iTextSharp.text.BaseColor borderColor = new iTextSharp.text.BaseColor(226, 232, 240); // İnce Yumuşak Çizgi

                    // Fontlar
                    iTextSharp.text.Font titleFont = new iTextSharp.text.Font(bf, 18, iTextSharp.text.Font.BOLD, primaryColor);
                    iTextSharp.text.Font subTitleFont = new iTextSharp.text.Font(bf, 9, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.GRAY);
                    iTextSharp.text.Font sectionFont = new iTextSharp.text.Font(bf, 11, iTextSharp.text.Font.BOLD, primaryColor);
                    iTextSharp.text.Font labelFont = new iTextSharp.text.Font(bf, 9, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(100, 110, 120));
                    iTextSharp.text.Font valueFont = new iTextSharp.text.Font(bf, 10, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);

                    // Document Tanımı (Sayfa Kenar Boşlukları Derli Toplu)
                    iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 36f, 36f, 36f, 36f);

                    using (FileStream stream = new FileStream(sfd.FileName, FileMode.Create))
                    {
                        iTextSharp.text.pdf.PdfWriter.GetInstance(pdfDoc, stream);
                        pdfDoc.Open();

                        // 1. BAŞLIK BÖLÜMÜ (Modern Başlık Şeridi)
                        iTextSharp.text.pdf.PdfPTable headerTable = new iTextSharp.text.pdf.PdfPTable(1);
                        headerTable.WidthPercentage = 100;

                        iTextSharp.text.pdf.PdfPCell headerCell = new iTextSharp.text.pdf.PdfPCell();
                        headerCell.Border = iTextSharp.text.Rectangle.BOTTOM_BORDER;
                        headerCell.BorderWidthBottom = 2f;
                        headerCell.BorderColorBottom = accentColor;
                        headerCell.PaddingBottom = 10f;

                        headerCell.AddElement(new iTextSharp.text.Paragraph("GERİ BİLDİRİM DETAY RAPORU", titleFont));
                        headerCell.AddElement(new iTextSharp.text.Paragraph($"Rapor Oluşturulma Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}", subTitleFont));

                        headerTable.AddCell(headerCell);
                        pdfDoc.Add(headerTable);

                        pdfDoc.Add(new iTextSharp.text.Paragraph("\n"));

                        // 2. DETAY BİLGİLERİ TABLOSU (Çerçevesiz, Temiz Kart Düzeni)
                        iTextSharp.text.pdf.PdfPTable infoTable = new iTextSharp.text.pdf.PdfPTable(4); // 4 Sütunlu Yan Yan Düzen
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

                        AddInfoField("Bildirim No:", $"#{feedbackId}");
                        AddInfoField("Tarih:", tarih);
                        AddInfoField("Tür:", tur);
                        AddInfoField("Durum:", durum);
                        AddInfoField("Ekleyen:", ekleyen);
                        AddInfoField("Başlık:", baslik);

                        pdfDoc.Add(infoTable);
                        pdfDoc.Add(new iTextSharp.text.Paragraph("\n"));

                        // 3. AÇIKLAMA BÖLÜMÜ (Modern Kart Yapısı)
                        pdfDoc.Add(new iTextSharp.text.Paragraph("AÇIKLAMA & DETAYLAR", sectionFont));
                        pdfDoc.Add(new iTextSharp.text.Paragraph(" "));

                        iTextSharp.text.pdf.PdfPTable descTable = new iTextSharp.text.pdf.PdfPTable(1);
                        descTable.WidthPercentage = 100;

                        iTextSharp.text.pdf.PdfPCell descCell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(string.IsNullOrWhiteSpace(aciklama) ? "Açıklama belirtilmemiş." : aciklama, valueFont));
                        descCell.Padding = 12;
                        descCell.BackgroundColor = bgColor;
                        descCell.Border = iTextSharp.text.Rectangle.BOX;
                        descCell.BorderColor = borderColor;

                        descTable.AddCell(descCell);
                        pdfDoc.Add(descTable);
                        pdfDoc.Add(new iTextSharp.text.Paragraph("\n"));

                        // 4. RESİMLERİ ÇEKME VE GÖRSEL GALERİ
                        List<string> imagePaths = new List<string>();
                        if (feedbackId > 0)
                        {
                            using (SqlConnection conn = new SqlConnection(connectionString))
                            {
                                conn.Open();
                                string imgQuery = "SELECT ImagePath FROM FeedbackImages WHERE FeedbackID = @fId ORDER BY ImageID ASC";
                                using (SqlCommand cmdImg = new SqlCommand(imgQuery, conn))
                                {
                                    cmdImg.Parameters.AddWithValue("@fId", feedbackId);
                                    using (SqlDataReader reader = cmdImg.ExecuteReader())
                                    {
                                        while (reader.Read())
                                        {
                                            string p = reader["ImagePath"] != DBNull.Value ? reader["ImagePath"].ToString() : "";
                                            if (!string.IsNullOrEmpty(p) && File.Exists(p)) imagePaths.Add(p);
                                        }
                                    }
                                }
                            }
                        }

                        if (imagePaths.Count > 0)
                        {
                            pdfDoc.Add(new iTextSharp.text.Paragraph($"EKRAN GÖRÜNTÜLERİ ({imagePaths.Count} Adet)", sectionFont));
                            pdfDoc.Add(new iTextSharp.text.Paragraph(" "));

                            iTextSharp.text.pdf.PdfPTable imgGrid = new iTextSharp.text.pdf.PdfPTable(2);
                            imgGrid.WidthPercentage = 100;

                            foreach (string imgPath in imagePaths)
                            {
                                try
                                {
                                    iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(imgPath);

                                    // En-Boy Oranını (Aspect Ratio) Koru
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

                            if (imagePaths.Count % 2 != 0)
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

                    MessageBox.Show("Seçili geri bildirimin raporu PDF olarak kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        #endregion

        // FORMU SIFIRLAMA YARDIMCI METODU
        private void ClearForm()
        {
            selectedFeedbackID = 0;
            if (txtTitle != null) txtTitle.Clear();
            if (cmbType != null) cmbType.SelectedIndex = -1;
            if (cmbStatus != null) cmbStatus.SelectedIndex = 0;
            if (txtDescription != null) txtDescription.Clear();

            SetCurrentUserInfo();

            selectedImagePaths.Clear();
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
            if (flpThumbnails != null)
            {
                flpThumbnails.Controls.Clear();
            }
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
        private void dgvFeedbacks_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void txtCreatedBy_TextChanged(object sender, EventArgs e) { }
        private void guna2Panel2_Paint(object sender, PaintEventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void pnlLeft_Paint(object sender, PaintEventArgs e) { }
        private void pnlLeft_Paint_1(object sender, PaintEventArgs e) { }
        private void pnlLeft_Paint_2(object sender, PaintEventArgs e) { }
    }
}