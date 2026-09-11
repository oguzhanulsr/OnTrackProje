using Guna.UI2.WinForms;
using OnTrack;
using OnTrack.Helpers;
using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace OnTrack.Forms
{
    public partial class FeedbacksForm : Form
    {
        #region --- WINAPI & DEĞİŞKENLER ---

        [DllImport("user32.dll")]
        private static extern bool ShowScrollBar(IntPtr hWnd, int wBar, bool bShow);
        private const int SB_VERT = 1;

        // Görsel Değişkenleri
        private List<string> selectedImagePaths = new List<string>();
        private List<byte[]> selectedImageBytesList = new List<byte[]>();
        private int selectedFeedbackID = 0;

        // Genel Dosya Yükleme Değişkenleri
        private string selectedFilePath = null;
        private byte[] selectedFileBytes = null;
        private string selectedFileName = null;
        private string selectedFileExtension = null;

        private FlowLayoutPanel flpThumbnails;

        #endregion

        public FeedbacksForm()
        {
            InitializeComponent();
        }

        private void FeedbacksForm_Load(object sender, EventArgs e)
        {
            LoadFormLogo();
            InitMiniPreviewPanelEvents();
            InitFileDropZoneEvents();

            if (dgvFeedbacks != null)
            {
                dgvFeedbacks.CellClick -= dgvFeedbacks_CellClick;
                dgvFeedbacks.CellClick += dgvFeedbacks_CellClick;
            }

            if (txtSearch != null)
            {
                txtSearch.TextChanged -= txtSearch_TextChanged;
                txtSearch.TextChanged += txtSearch_TextChanged;
            }

            if (pbPreview != null)
            {
                pbPreview.Click -= PictureBox_Click;
                pbPreview.Click += PictureBox_Click;
                pbPreview.Cursor = Cursors.Hand;
            }

            // PDF ve Excel Buton Event Bağlantıları
            if (btnExportExcel != null) { btnExportExcel.Click -= btnExportExcel_Click; btnExportExcel.Click += btnExportExcel_Click; }
            if (btnExportPdf != null) { btnExportPdf.Click -= btnExportPdf_Click; btnExportPdf.Click += btnExportPdf_Click; }

            InitThumbnailPanel();
            LoadUsersToAssignToComboBox();
            ListFeedbacks();
            ClearForm();
        }

        #region --- SÜRÜKLE - BIRAK VE DOSYA BÖLGESİ ETKİLEŞİMLERİ ---

        private void InitFileDropZoneEvents()
        {
            Control[] dropControls = new Control[] { tlpFileSelect, pnlFileDropZone, lblDropFileText };

            foreach (Control ctrl in dropControls)
            {
                if (ctrl != null)
                {
                    
                    ctrl.AllowDrop = true;
                    ctrl.DragEnter -= FileDropZone_DragEnter;
                    ctrl.DragDrop -= FileDropZone_DragDrop;
                    ctrl.DragEnter += FileDropZone_DragEnter;
                    ctrl.DragDrop += FileDropZone_DragDrop;

                    
                    ctrl.Click -= FileDropZone_Click;
                }
            }

            // Tıklama olayını SADECE ana panele bağla
            if (pnlFileDropZone != null)
            {
                pnlFileDropZone.Click += FileDropZone_Click;
            }
        }

        private void FileDropZone_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Tüm Dosyalar (*.*)|*.*|PDF Dosyaları (*.pdf)|*.pdf|Sıkıştırılmış Dosyalar (*.zip;*.rar)|*.zip;*.rar";
                ofd.Title = "Ek Dosya Seçin";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    ProcessSelectedFile(ofd.FileName);
                }
            }
        }

        private void FileDropZone_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        private void FileDropZone_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files != null && files.Length > 0)
            {
                ProcessSelectedFile(files[0]);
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

        #endregion

        private void LoadFormLogo()
        {
            try
            {
                string logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ondesk-onyl-logo.png");
                if (File.Exists(logoPath) && guna2CirclePictureBox1 != null)
                {
                    using (FileStream fs = new FileStream(logoPath, FileMode.Open, FileAccess.Read))
                    {
                        guna2CirclePictureBox1.Image = Image.FromStream(fs);
                    }
                }
            }
            catch { }
        }

        #region --- PANEL & KAYDIRMA METOTLARI ---

        private void InitMiniPreviewPanelEvents()
        {
            if (flpMiniPreviews != null)
            {
                flpMiniPreviews.ControlAdded += (s, ev) => HideLeftScrollbar();
                flpMiniPreviews.ControlRemoved += (s, ev) => HideLeftScrollbar();
                flpMiniPreviews.MouseEnter += (s, ev) => HideLeftScrollbar();
            }
        }

        private void HideLeftScrollbar()
        {
            if (flpMiniPreviews != null && flpMiniPreviews.IsHandleCreated)
            {
                ShowScrollBar(flpMiniPreviews.Handle, SB_VERT, false);
            }
        }

        private void InitThumbnailPanel()
        {
            if (pnlGallery != null && flpThumbnails == null)
            {
                flpThumbnails = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    WrapContents = true,
                    BackColor = Color.FromArgb(248, 250, 252),
                    Padding = new Padding(4)
                };
                pnlGallery.Controls.Add(flpThumbnails);
                flpThumbnails.BringToFront();
            }
        }

        #endregion

        #region --- GÖRSEL POP-UP & ZOOM MANTIGI ---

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
                imageViewer.Text = "Ekran Görüntüsü Önizleme";
                imageViewer.Size = new Size(700, 700);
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

        #region --- DİNAMİK SOL GALERİ VE SİLME BUTONU ---

        private void AddImageToSolPreview(string filePath, Image loadedImg = null, byte[] imgBytes = null)
        {
            if (flpMiniPreviews == null) return;

            Panel itemPanel = new Panel
            {
                Size = new Size(70, 70),
                Margin = new Padding(3),
                Tag = filePath,
                BackColor = Color.FromArgb(240, 240, 240)
            };

            PictureBox pbMini = new PictureBox
            {
                Size = new Size(70, 70),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                Dock = DockStyle.Fill,
                Cursor = Cursors.Hand
            };

            if (loadedImg != null)
            {
                pbMini.Image = new Bitmap(loadedImg);
            }
            else if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
            {
                try
                {
                    using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                    {
                        pbMini.Image = Image.FromStream(fs);
                    }
                }
                catch { return; }
            }
            else
            {
                return;
            }

            Button btnRemove = new Button
            {
                Size = new Size(20, 20),
                Location = new Point(46, 3),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Visible = false,
                BackColor = Color.Transparent
            };
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnRemove.FlatAppearance.MouseOverBackColor = Color.Transparent;

            btnRemove.Paint += (s, pe) =>
            {
                pe.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                pe.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(230, 57, 70)))
                {
                    pe.Graphics.FillEllipse(bgBrush, 0, 0, btnRemove.Width - 1, btnRemove.Height - 1);
                }

                using (Pen xPen = new Pen(Color.White, 2f))
                {
                    xPen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                    xPen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

                    int margin = 6;
                    pe.Graphics.DrawLine(xPen, margin, margin, btnRemove.Width - margin - 1, btnRemove.Height - margin - 1);
                    pe.Graphics.DrawLine(xPen, btnRemove.Width - margin - 1, margin, margin, btnRemove.Height - margin - 1);
                }
            };

            Timer hoverTimer = new Timer { Interval = 50 };

            hoverTimer.Tick += (s, e) =>
            {
                if (itemPanel.IsDisposed)
                {
                    hoverTimer.Stop();
                    hoverTimer.Dispose();
                    return;
                }

                Point p = itemPanel.PointToClient(Cursor.Position);
                bool isHovered = itemPanel.ClientRectangle.Contains(p);
                if (btnRemove.Visible != isHovered)
                {
                    btnRemove.Visible = isHovered;
                }
            };

            hoverTimer.Start();

            pbMini.Click += (s, e) => ShowMaximizedImage(pbMini);

            btnRemove.Click += (s, e) =>
            {
                hoverTimer.Stop();
                hoverTimer.Dispose();

                if (!string.IsNullOrEmpty(filePath))
                    selectedImagePaths.Remove(filePath);

                if (imgBytes != null)
                    selectedImageBytesList.Remove(imgBytes);

                if (pbMini.Image != null)
                {
                    Image temp = pbMini.Image;
                    pbMini.Image = null;
                    temp.Dispose();
                }

                flpMiniPreviews.Controls.Remove(itemPanel);
                itemPanel.Dispose();

                int totalCount = selectedImagePaths.Count + selectedImageBytesList.Count;
                if (lblImagePath != null)
                    lblImagePath.Text = totalCount > 0 ? $"{totalCount} görsel yüklü" : "Dosya Seçilmedi";
            };

            itemPanel.Controls.Add(btnRemove);
            itemPanel.Controls.Add(pbMini);
            btnRemove.BringToFront();

            flpMiniPreviews.Controls.Add(itemPanel);
            HideLeftScrollbar();
        }

        private void ClearImagePreviews()
        {
            if (flpMiniPreviews != null)
            {
                for (int i = flpMiniPreviews.Controls.Count - 1; i >= 0; i--)
                {
                    Control ctrl = flpMiniPreviews.Controls[i];
                    flpMiniPreviews.Controls.RemoveAt(i);
                    ctrl.Dispose();
                }
            }

            if (flpThumbnails != null)
            {
                for (int i = flpThumbnails.Controls.Count - 1; i >= 0; i--)
                {
                    Control ctrl = flpThumbnails.Controls[i];
                    flpThumbnails.Controls.RemoveAt(i);
                    ctrl.Dispose();
                }
            }

            if (pbPreview != null)
            {
                if (pbPreview.Image != null)
                {
                    pbPreview.Image.Dispose();
                    pbPreview.Image = null;
                }
            }

            if (lblImagePath != null)
                lblImagePath.Text = "Dosya Seçilmedi";
        }

        private void ClearSelectedFile()
        {
            selectedFilePath = null;
            selectedFileBytes = null;
            selectedFileName = null;
            selectedFileExtension = null;

            if (lblChipFileName != null)
            {
                lblChipFileName.Text = "Ekli dosya yok";
                lblChipFileName.ForeColor = Color.FromArgb(51, 65, 85);
            }
        }

        private void ClearForm()
        {
            selectedFeedbackID = 0;
            txtTitle.Text = "";
            txtDescription.Text = "";
            cmbType.SelectedIndex = -1;
            cmbStatus.SelectedIndex = 0;
            if (cmbAssignTo != null) cmbAssignTo.SelectedIndex = -1;

            if (txtDetailDescription != null)
            {
                txtDetailDescription.Text = "Lütfen detaylarını görüntülemek istediğiniz geri bildirimi yukarıdaki tablodan seçiniz.";
                txtDetailDescription.ScrollBars = ScrollBars.None;
            }

            selectedImagePaths.Clear();
            selectedImageBytesList.Clear();
            ClearImagePreviews();
            ClearSelectedFile();

            SetCurrentUserInfo();

            if (btnSave != null) btnSave.Enabled = true;
        }

        #endregion

        #region --- DOSYA YÜKLEME VE İNDİRME İŞLEMLERİ ---

        private void btnSelectDocument_Click(object sender, EventArgs e)
        {
            FileDropZone_Click(sender, e);
        }

        private void btnCancelDocument_Click(object sender, EventArgs e)
        {
            ClearSelectedFile();
        }

        private void btnDownloadFile_Click(object sender, EventArgs e)
        {
            if (selectedFeedbackID == 0)
            {
                MessageBox.Show("Lütfen dosyasını indirmek veya açmak istediğiniz geri bildirimi tablodan seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT FileData, FileName, FileExtension FROM Feedbacks WHERE FeedbackID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", selectedFeedbackID);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read() && dr["FileData"] != DBNull.Value)
                        {
                            byte[] fileData = (byte[])dr["FileData"];
                            string fileName = dr["FileName"]?.ToString() ?? "ekli_dosya";
                            string fileExt = dr["FileExtension"]?.ToString() ?? "";

                            if (!fileName.EndsWith(fileExt, StringComparison.OrdinalIgnoreCase))
                            {
                                fileName += fileExt;
                            }

                            string tempPath = Path.Combine(Path.GetTempPath(), fileName);
                            File.WriteAllBytes(tempPath, fileData);

                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(tempPath) { UseShellExecute = true });
                        }
                        else
                        {
                            MessageBox.Show("Bu geri bildirime ait yüklü bir dosya bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya açılırken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region --- VERİTABANI & CRUD İŞLEMLERİ ---

        private object GetUserIdByFullName(string fullName, SqlConnection conn)
        {
            if (string.IsNullOrWhiteSpace(fullName) || fullName == "Atanmadı")
                return DBNull.Value;

            string query = "SELECT UserID FROM Users WHERE FullName = @FullName";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@FullName", fullName.Trim());
                object result = cmd.ExecuteScalar();
                return result ?? DBNull.Value;
            }
        }

        private void SetCurrentUserInfo()
        {
            string currentUserName = "Anonim";

            if (!string.IsNullOrEmpty(UserSession.CurrentFullName))
            {
                currentUserName = UserSession.CurrentFullName;
            }
            else if (!string.IsNullOrEmpty(UserSession.CurrentUsername))
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    try
                    {
                        conn.Open();
                        string query = "SELECT FullName FROM Users WHERE Username = @Username";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@Username", UserSession.CurrentUsername);

                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value && !string.IsNullOrWhiteSpace(result.ToString()))
                        {
                            currentUserName = result.ToString();
                        }
                        else
                        {
                            currentUserName = UserSession.CurrentUsername;
                        }
                    }
                    catch
                    {
                        currentUserName = UserSession.CurrentUsername;
                    }
                }
            }

            if (this.Controls.Find("txtCreatedBy", true).Length > 0)
            {
                Control c = this.Controls.Find("txtCreatedBy", true)[0];
                c.Text = currentUserName;
            }
        }

        private void LoadUsersToAssignToComboBox()
        {
            if (cmbAssignTo == null) return;

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT FullName FROM Users WHERE FullName IS NOT NULL AND FullName <> '' ORDER BY FullName ASC";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    cmbAssignTo.Items.Clear();
                    while (reader.Read())
                    {
                        cmbAssignTo.Items.Add(reader["FullName"].ToString());
                    }
                }
                catch { }
            }
        }

        private void ListFeedbacks()
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                try
                {
                    conn.Open();

                    int currentUserId = UserSession.CurrentUserID;
                    string currentFullName = string.IsNullOrEmpty(UserSession.CurrentFullName) ? "" : UserSession.CurrentFullName;

                    bool isAdmin = (!string.IsNullOrEmpty(UserSession.CurrentRoleName) &&
                    UserSession.CurrentRoleName.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                || UserSession.CurrentRoleID == 1;

                    string query = @"SELECT 
                                F.FeedbackID, 
                                ISNULL(F.Title, '') AS [Başlık], 
                                ISNULL(F.Type, '') AS [Tür], 
                                ISNULL(F.Status, 'Yeni') AS [Durum],
                                ISNULL(F.Description, '') AS [Açıklama], 
                                ISNULL(F.CreatedBy, 'Anonim') AS [Ekleyen], 
                                ISNULL(CAST(U.FullName AS NVARCHAR(100)), N'Atanmadı') AS [Alıcı],
                                F.CreatedAt AS [Tarih],
                                ISNULL(F.AssignedToUserId, 0) AS [AssignedToUserId]
                             FROM Feedbacks F
                             LEFT JOIN Users U ON F.AssignedToUserId = U.UserID
                             WHERE @IsAdmin = 1
                                OR F.AssignedToUserId IS NULL 
                                OR F.AssignedToUserId = 0 
                                OR F.AssignedToUserId = @CurrentUserID
                                OR F.CreatedBy = @CurrentFullName
                             ORDER BY F.CreatedAt DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@IsAdmin", isAdmin ? 1 : 0);
                    cmd.Parameters.AddWithValue("@CurrentUserID", currentUserId);
                    cmd.Parameters.AddWithValue("@CurrentFullName", currentFullName);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvFeedbacks.DataSource = null;
                    dgvFeedbacks.AutoGenerateColumns = true;
                    dgvFeedbacks.DataSource = dt;

                    if (dgvFeedbacks.Columns["FeedbackID"] != null)
                        dgvFeedbacks.Columns["FeedbackID"].Visible = false;

                    if (dgvFeedbacks.Columns["AssignedToUserId"] != null)
                        dgvFeedbacks.Columns["AssignedToUserId"].Visible = false;

                    dgvFeedbacks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || cmbType.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen Başlık ve Tür alanlarını doldurunuz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"INSERT INTO Feedbacks (Title, Type, Status, Description, CreatedBy, AssignedToUserId, FileData, FileName, FileExtension) 
                                     OUTPUT INSERTED.FeedbackID
                                     VALUES (@Title, @Type, @Status, @Description, @CreatedBy, @AssignedToUserId, @FileData, @FileName, @FileExtension)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Title", txtTitle.Text.Trim());
                    cmd.Parameters.AddWithValue("@Type", cmbType.SelectedItem != null ? cmbType.SelectedItem.ToString() : "");
                    string selectedStatus = (cmbStatus != null && cmbStatus.SelectedItem != null) ? cmbStatus.SelectedItem.ToString() : "Yeni";
                    cmd.Parameters.AddWithValue("@Status", selectedStatus);
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());

                    string createdByText = !string.IsNullOrEmpty(UserSession.CurrentFullName) ? UserSession.CurrentFullName : "Anonim";
                    cmd.Parameters.AddWithValue("@CreatedBy", createdByText);

                    string assignToText = (cmbAssignTo != null && cmbAssignTo.SelectedItem != null) ? cmbAssignTo.SelectedItem.ToString() : "";
                    cmd.Parameters.AddWithValue("@AssignedToUserId", GetUserIdByFullName(assignToText, conn));

                    if (selectedFileBytes != null)
                    {
                        cmd.Parameters.Add("@FileData", SqlDbType.VarBinary, -1).Value = selectedFileBytes;
                        cmd.Parameters.AddWithValue("@FileName", selectedFileName);
                        cmd.Parameters.AddWithValue("@FileExtension", selectedFileExtension);
                    }
                    else
                    {
                        cmd.Parameters.Add("@FileData", SqlDbType.VarBinary).Value = DBNull.Value;
                        cmd.Parameters.AddWithValue("@FileName", DBNull.Value);
                        cmd.Parameters.AddWithValue("@FileExtension", DBNull.Value);
                    }

                    int newFeedbackID = Convert.ToInt32(cmd.ExecuteScalar());

                    SaveImagesToDatabase(newFeedbackID, conn);

                    Logger.WriteLog(UserSession.CurrentUserID, "Geri Bildirim Ekleme", $"'{txtTitle.Text.Trim()}' başlıklı yeni geri bildirim oluşturuldu. (ID: {newFeedbackID})");

                    MessageBox.Show("Yeni geri bildirim, dosyası ve görselleri başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ListFeedbacks();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kaydetme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedFeedbackID == 0)
            {
                MessageBox.Show("Lütfen tablodan güncellemek istediğiniz kaydı seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"UPDATE Feedbacks 
                                     SET Title = @Title, 
                                         Type = @Type, 
                                         Status = @Status,
                                         Description = @Description, 
                                         AssignedToUserId = @AssignedToUserId,
                                         FileData = CASE WHEN @HasFile = 1 THEN @FileData ELSE FileData END,
                                         FileName = CASE WHEN @HasFile = 1 THEN @FileName ELSE FileName END,
                                         FileExtension = CASE WHEN @HasFile = 1 THEN @FileExtension ELSE FileExtension END
                                     WHERE FeedbackID = @ID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Title", txtTitle.Text.Trim());
                    cmd.Parameters.AddWithValue("@Type", cmbType.SelectedItem != null ? cmbType.SelectedItem.ToString() : "");
                    string selectedStatus = (cmbStatus != null && cmbStatus.SelectedItem != null) ? cmbStatus.SelectedItem.ToString() : "Devam Ediyor";
                    cmd.Parameters.AddWithValue("@Status", selectedStatus);
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());

                    string assignToText = (cmbAssignTo != null && cmbAssignTo.SelectedItem != null) ? cmbAssignTo.SelectedItem.ToString() : "";
                    cmd.Parameters.AddWithValue("@AssignedToUserId", GetUserIdByFullName(assignToText, conn));

                    if (selectedFileBytes != null)
                    {
                        cmd.Parameters.AddWithValue("@HasFile", 1);
                        cmd.Parameters.Add("@FileData", SqlDbType.VarBinary, -1).Value = selectedFileBytes;
                        cmd.Parameters.AddWithValue("@FileName", selectedFileName);
                        cmd.Parameters.AddWithValue("@FileExtension", selectedFileExtension);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@HasFile", 0);
                        cmd.Parameters.Add("@FileData", SqlDbType.VarBinary).Value = DBNull.Value;
                        cmd.Parameters.AddWithValue("@FileName", DBNull.Value);
                        cmd.Parameters.AddWithValue("@FileExtension", DBNull.Value);
                    }

                    cmd.Parameters.AddWithValue("@ID", selectedFeedbackID);

                    cmd.ExecuteNonQuery();

                    string deleteQuery = "DELETE FROM Images WHERE FeedbackID = @FeedbackID";
                    SqlCommand delCmd = new SqlCommand(deleteQuery, conn);
                    delCmd.Parameters.AddWithValue("@FeedbackID", selectedFeedbackID);
                    delCmd.ExecuteNonQuery();

                    SaveImagesToDatabase(selectedFeedbackID, conn);

                    Logger.WriteLog(UserSession.CurrentUserID, "Geri Bildirim Güncelleme", $"ID'si {selectedFeedbackID} olan geri bildirim güncellendi. Başlık: '{txtTitle.Text.Trim()}'");

                    MessageBox.Show("Seçili kayıt ve eklentileri başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ListFeedbacks();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaveImagesToDatabase(int feedbackID, SqlConnection conn)
        {
            string insertImageQuery = "INSERT INTO Images (FeedbackID, ImageData) VALUES (@FeedbackID, @ImageData)";

            foreach (string path in selectedImagePaths)
            {
                if (File.Exists(path))
                {
                    byte[] imageBytes = File.ReadAllBytes(path);
                    using (SqlCommand imgCmd = new SqlCommand(insertImageQuery, conn))
                    {
                        imgCmd.Parameters.AddWithValue("@FeedbackID", feedbackID);
                        imgCmd.Parameters.Add("@ImageData", SqlDbType.VarBinary, -1).Value = imageBytes;
                        imgCmd.ExecuteNonQuery();
                    }
                }
            }

            foreach (byte[] bytes in selectedImageBytesList)
            {
                using (SqlCommand imgCmd = new SqlCommand(insertImageQuery, conn))
                {
                    imgCmd.Parameters.AddWithValue("@FeedbackID", feedbackID);
                    imgCmd.Parameters.Add("@ImageData", SqlDbType.VarBinary, -1).Value = bytes;
                    imgCmd.ExecuteNonQuery();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedFeedbackID == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz geri bildirimi seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili geri bildirimi ve bağlı tüm görselleri silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    try
                    {
                        conn.Open();

                        string delImages = "DELETE FROM Images WHERE FeedbackID = @ID";
                        SqlCommand cmdImages = new SqlCommand(delImages, conn);
                        cmdImages.Parameters.AddWithValue("@ID", selectedFeedbackID);
                        cmdImages.ExecuteNonQuery();

                        string delFeedback = "DELETE FROM Feedbacks WHERE FeedbackID = @ID";
                        SqlCommand cmdFeedback = new SqlCommand(delFeedback, conn);
                        cmdFeedback.Parameters.AddWithValue("@ID", selectedFeedbackID);
                        cmdFeedback.ExecuteNonQuery();

                        Logger.WriteLog(UserSession.CurrentUserID, "Geri Bildirim Silme", $"ID'si {selectedFeedbackID} olan geri bildirim silindi.");

                        MessageBox.Show("Kayıt başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Görsel Dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                ofd.Title = "Görsel Seçin";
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

                    int totalCount = selectedImagePaths.Count + selectedImageBytesList.Count;
                    if (lblImagePath != null)
                        lblImagePath.Text = totalCount > 0 ? $"{totalCount} görsel yüklü" : "Dosya Seçilmedi";
                }
            }
        }

        #endregion

        #region --- GRID & SEÇİM & FİLTRELEME İŞLEMLERİ ---

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string filterText = txtSearch.Text.Trim().Replace("'", "''");
            if (dgvFeedbacks.DataSource is DataTable dt)
            {
                if (string.IsNullOrEmpty(filterText))
                {
                    dt.DefaultView.RowFilter = "";
                }
                else
                {
                    dt.DefaultView.RowFilter = $"[Başlık] LIKE '%{filterText}%' OR [Tür] LIKE '%{filterText}%' OR [Durum] LIKE '%{filterText}%' OR [Açıklama] LIKE '%{filterText}%' OR [Ekleyen] LIKE '%{filterText}%' OR [Alıcı] LIKE '%{filterText}%'";
                }
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            // Filtreleme buton eventi
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            // Temizle buton eventi
        }

        private void dgvFeedbacks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvFeedbacks.Rows[e.RowIndex];
                selectedFeedbackID = Convert.ToInt32(row.Cells["FeedbackID"].Value);

                if (btnSave != null) btnSave.Enabled = false;

                txtTitle.Text = row.Cells["Başlık"].Value?.ToString();
                cmbType.SelectedItem = row.Cells["Tür"].Value?.ToString();
                cmbStatus.SelectedItem = row.Cells["Durum"].Value?.ToString();

                string assignee = row.Cells["Alıcı"].Value?.ToString();
                if (cmbAssignTo != null)
                {
                    if (!string.IsNullOrEmpty(assignee) && cmbAssignTo.Items.Contains(assignee))
                        cmbAssignTo.SelectedItem = assignee;
                    else
                        cmbSelectedIndex_Reset();
                }

                txtDescription.Text = row.Cells["Açıklama"].Value?.ToString();

                selectedImagePaths.Clear();
                selectedImageBytesList.Clear();
                ClearImagePreviews();
                ClearSelectedFile();

                LoadImagesFromDatabase(selectedFeedbackID);
                LoadFileInfoAndPopulateDetailView(row);
            }
        }

        private void cmbSelectedIndex_Reset()
        {
            if (cmbAssignTo != null) cmbAssignTo.SelectedIndex = -1;
        }

        private void LoadFileInfoAndPopulateDetailView(DataGridViewRow row)
        {
            string fileName = "Ekli dosya yok";
            string dateStr = row.Cells["Tarih"].Value != DBNull.Value
                ? Convert.ToDateTime(row.Cells["Tarih"].Value).ToString("dd.MM.yyyy HH:mm")
                : "-";

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT FileName, FileExtension, FileData FROM Feedbacks WHERE FeedbackID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", selectedFeedbackID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read() && reader["FileData"] != DBNull.Value)
                        {
                            string fName = reader["FileName"]?.ToString() ?? "";
                            string fExt = reader["FileExtension"]?.ToString() ?? "";
                            fileName = fName.EndsWith(fExt, StringComparison.OrdinalIgnoreCase) ? fName : (fName + fExt);

                            if (lblChipFileName != null)
                            {
                                lblChipFileName.Text = fileName;
                                lblChipFileName.ForeColor = Color.FromArgb(16, 185, 129);
                            }
                        }
                        else
                        {
                            if (lblChipFileName != null)
                            {
                                lblChipFileName.Text = "Ekli dosya yok";
                                lblChipFileName.ForeColor = Color.FromArgb(100, 116, 139);
                            }
                        }
                    }
                }
                catch { }
            }

            if (txtDetailDescription != null)
            {
                string title = row.Cells["Başlık"].Value?.ToString() ?? "-";
                string status = row.Cells["Durum"].Value?.ToString() ?? "-";
                string creator = row.Cells["Ekleyen"].Value?.ToString() ?? "-";
                string assignee = row.Cells["Alıcı"].Value?.ToString() ?? "-";
                string desc = row.Cells["Açıklama"].Value?.ToString() ?? "";

                
                string formattedText =
                    $"📌 Başlık: {title}\r\n" +
                    $"🔄 Durum: {status}\r\n" +
                    $"👤 Ekleyen: {creator}\r\n" +
                    $"📥 Alıcı: {assignee}\r\n" +
                    $"📅 Tarih: {dateStr}\r\n" +
                    $"📎 Ekli Dosya: {fileName}\r\n\r\n" +
                    $"📝 Açıklama:\r\n" +
                    $"{desc}";

                txtDetailDescription.Text = formattedText;

                
                using (Graphics g = txtDetailDescription.CreateGraphics())
                {
                    SizeF size = g.MeasureString(formattedText, txtDetailDescription.Font, txtDetailDescription.Width);
                    if (size.Height > txtDetailDescription.Height)
                    {
                        txtDetailDescription.ScrollBars = ScrollBars.Vertical;
                    }
                    else
                    {
                        txtDetailDescription.ScrollBars = ScrollBars.None;
                    }
                }
            }
        }

        private void LoadImagesFromDatabase(int feedbackID)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT ImageData FROM Images WHERE FeedbackID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", feedbackID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        bool firstImageLoaded = false;

                        while (reader.Read())
                        {
                            if (reader["ImageData"] != DBNull.Value)
                            {
                                byte[] imgBytes = (byte[])reader["ImageData"];
                                selectedImageBytesList.Add(imgBytes);

                                using (MemoryStream ms = new MemoryStream(imgBytes))
                                {
                                    using (Image tempImg = Image.FromStream(ms))
                                    {
                                        Bitmap solPanelImg = new Bitmap(tempImg);
                                        AddImageToSolPreview(null, solPanelImg, imgBytes);

                                        if (flpThumbnails != null)
                                        {
                                            PictureBox pbThumb = new PictureBox
                                            {
                                                Size = new Size(60, 60),
                                                SizeMode = PictureBoxSizeMode.Zoom,
                                                BorderStyle = BorderStyle.FixedSingle,
                                                Cursor = Cursors.Hand,
                                                Margin = new Padding(3),
                                                Image = new Bitmap(tempImg)
                                            };

                                            pbThumb.Click += (s, ev) =>
                                            {
                                                if (pbPreview != null && pbThumb.Image != null)
                                                {
                                                    if (pbPreview.Image != null) pbPreview.Image.Dispose();
                                                    pbPreview.Image = new Bitmap(pbThumb.Image);
                                                }
                                            };

                                            flpThumbnails.Controls.Add(pbThumb);
                                        }

                                        if (!firstImageLoaded)
                                        {
                                            if (pbPreview != null)
                                            {
                                                if (pbPreview.Image != null) pbPreview.Image.Dispose();
                                                pbPreview.Image = new Bitmap(tempImg);
                                            }
                                            firstImageLoaded = true;
                                        }
                                    }
                                }
                            }
                        }
                    }

                    int totalCount = selectedImagePaths.Count + selectedImageBytesList.Count;
                    if (lblImagePath != null)
                        lblImagePath.Text = totalCount > 0 ? $"{totalCount} görsel yüklü" : "Dosya Seçilmedi";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Görseller yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region --- EXCEL VE PDF DIŞA AKTARMA İŞLEMLERİ ---

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvFeedbacks == null || dgvFeedbacks.Rows.Count == 0)
                {
                    MessageBox.Show("Dışa aktarılacak veri bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult dialog = MessageBox.Show(
                    "Excel Rapor Türünü Seçin:\n\n" +
                    "• EVET: Tüm geri bildirimler listesini toplu Excel tablosu olarak aktarır.\n" +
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
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Çalışma Kitabı|*.xlsx", FileName = "Geri_Bildirimler_Tum_Rapor.xlsx" })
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

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Çalışma Kitabı|*.xlsx", FileName = $"Geri_Bildirim_{feedbackId}_Detay.xlsx" })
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

        private void btnExportPdf_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvFeedbacks == null || dgvFeedbacks.Rows.Count == 0)
                {
                    MessageBox.Show("Dışa aktarılacak veri bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult dialog = MessageBox.Show(
                    "PDF Rapor Türünü Seçin:\n\n" +
                    "• EVET: Tüm geri bildirimler listesini toplu tablo olarak aktarır.\n" +
                    "• HAYIR: Seçili olan geri bildirimin detaylı raporunu aktarır.",
                    "PDF Dışa Aktarma Seçeneği",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question
                );

                if (dialog == DialogResult.Cancel) return;

                if (dialog == DialogResult.Yes)
                {
                    ExportAllFeedbacksToPdf();
                }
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

        private void ExportAllFeedbacksToPdf()
        {
            try
            {
                if (dgvFeedbacks.Rows.Count == 0)
                {
                    MessageBox.Show("Dışa aktarılacak veri bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                PdfReporter.ExportGridToPdf(
                    dgvFeedbacks,
                    "Geri Bildirim Raporu",
                    "Geri_Bildirimler_Raporu.pdf"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("PDF oluşturulurken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportSingleFeedbackToPdf()
        {
            string connectionString = DbHelper.GetConnection().ConnectionString;

            PdfReporter.ExportSingleRecordToPdf(
                dgvFeedbacks,
                connectionString,
                "GERİ BİLDİRİM",
                "FeedbackID",
                "Images",   
                "FeedbackID"
            );
        }
        #endregion
    }

    // SAYFA ALTI VE ÜSTÜ DÜZENLEYİCİ HELPER (PdfPageEvents)
    public class PdfPageEvents : iTextSharp.text.pdf.PdfPageEventHelper
    {
        private iTextSharp.text.pdf.BaseFont bf;

        public PdfPageEvents(iTextSharp.text.pdf.BaseFont baseFont)
        {
            bf = baseFont;
        }

        public override void OnEndPage(iTextSharp.text.pdf.PdfWriter writer, iTextSharp.text.Document document)
        {
            base.OnEndPage(writer, document);

            iTextSharp.text.pdf.PdfContentByte cb = writer.DirectContent;
            iTextSharp.text.Font footerFont = new iTextSharp.text.Font(bf, 8, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.GRAY);

            // Alt Bilgi Şeridi: OnTrack Raporlama Sistemi (Sol) | Sayfa X (Sağ)
            iTextSharp.text.Phrase leftFooter = new iTextSharp.text.Phrase("OnTrack Raporlama Sistemi", footerFont);
            iTextSharp.text.Phrase rightFooter = new iTextSharp.text.Phrase($"Sayfa {writer.PageNumber}", footerFont);

            iTextSharp.text.pdf.ColumnText.ShowTextAligned(cb, iTextSharp.text.Element.ALIGN_LEFT, leftFooter, document.LeftMargin, 20f, 0);
            iTextSharp.text.pdf.ColumnText.ShowTextAligned(cb, iTextSharp.text.Element.ALIGN_RIGHT, rightFooter, document.PageSize.Width - document.RightMargin, 20f, 0);
        }
    }
}