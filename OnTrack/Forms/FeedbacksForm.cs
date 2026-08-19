using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ClosedXML.Excel;
using OnTrack;
using OnTrack.Helpers;

namespace OnTrackDB
{
    public partial class FeedbacksForm : Form
    {
        #region --- WINAPI & DEĞİŞKENLER ---

        [DllImport("user32.dll")]
        private static extern bool ShowScrollBar(IntPtr hWnd, int wBar, bool bShow);
        private const int SB_VERT = 1;

        private string connectionString = @"Server=DESKTOP-4E1PEIC\SQLEXPRESS;Database=OnTrackDB;Trusted_Connection=True;";
        private List<string> selectedImagePaths = new List<string>();
        private List<byte[]> selectedImageBytesList = new List<byte[]>();
        private int selectedFeedbackID = 0;

        private FlowLayoutPanel flpThumbnails; // Sağ alttaki minyatür galerisi

        #endregion

        public FeedbacksForm()
        {
            InitializeComponent();
        }

        private void FeedbacksForm_Load(object sender, EventArgs e)
        {
            InitMiniPreviewPanelEvents();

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

            InitThumbnailPanel();
            SetCurrentUserInfo();
            ListFeedbacks();
            ClearForm();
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
            if (pnlRightBottom != null && flpThumbnails == null)
            {
                flpThumbnails = new FlowLayoutPanel
                {
                    Dock = DockStyle.Bottom,
                    Height = 65,
                    AutoScroll = true,
                    BackColor = Color.FromArgb(241, 245, 249),
                    Padding = new Padding(4)
                };
                pnlRightBottom.Controls.Add(flpThumbnails);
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

        #region --- DİNAMİK SOL GALERİ VE SİLME BUTONU ---

        private void AddImageToSolPreview(string filePath, Image loadedImg = null, byte[] imgBytes = null)
        {
            if (loadedImg == null && !File.Exists(filePath)) return;

            Panel itemPanel = new Panel
            {
                Size = new Size(75, 75),
                Margin = new Padding(4),
                Tag = filePath,
                BackColor = Color.FromArgb(240, 240, 240)
            };

            PictureBox pbMini = new PictureBox
            {
                Size = new Size(75, 75),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                Dock = DockStyle.Fill,
                Cursor = Cursors.Hand
            };

            if (loadedImg != null)
            {
                pbMini.Image = new Bitmap(loadedImg);
            }
            else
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

            Button btnRemove = new Button
            {
                Text = "✕",
                Size = new Size(20, 20),
                Location = new Point(53, 2),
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

            pbMini.Click += (s, e) => ShowMaximizedImage(pbMini);

            btnRemove.Click += (s, e) =>
            {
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

                if (flpMiniPreviews != null)
                {
                    flpMiniPreviews.Controls.Remove(itemPanel);
                    itemPanel.Dispose();
                }

                int totalCount = selectedImagePaths.Count + selectedImageBytesList.Count;
                if (lblImagePath != null)
                    lblImagePath.Text = totalCount > 0 ? $"{totalCount} görsel yüklü" : "Dosya Seçilmedi";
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

        private void ClearImagePreviews()
        {
            if (flpMiniPreviews != null)
            {
                foreach (Control ctrl in flpMiniPreviews.Controls)
                {
                    ctrl.Dispose();
                }
                flpMiniPreviews.Controls.Clear();
            }

            if (flpThumbnails != null)
            {
                foreach (Control ctrl in flpThumbnails.Controls)
                {
                    ctrl.Dispose();
                }
                flpThumbnails.Controls.Clear();
            }

            if (pbPreview != null && pbPreview.Image != null)
            {
                pbPreview.Image.Dispose();
                pbPreview.Image = null;
            }

            if (lblImagePath != null)
                lblImagePath.Text = "Dosya Seçilmedi";
        }

        private void ClearForm()
        {
            selectedFeedbackID = 0;
            txtTitle.Text = "";
            txtDescription.Text = "";
            cmbType.SelectedIndex = -1;
            cmbStatus.SelectedIndex = 0;
            txtDetailDescription.Text = "";

            selectedImagePaths.Clear();
            selectedImageBytesList.Clear();
            ClearImagePreviews();

            if (btnSave != null) btnSave.Enabled = true;
        }

        #endregion

        #region --- VERİTABANI & CRUD İŞLEMLERİ ---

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

        private void ListFeedbacks()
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
                                     FROM Feedbacks F 
                                     ORDER BY F.CreatedAt DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvFeedbacks.DataSource = dt;

                    if (dgvFeedbacks.Columns["FeedbackID"] != null) dgvFeedbacks.Columns["FeedbackID"].Visible = false;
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

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = @"INSERT INTO Feedbacks (Title, Type, Status, Description, ImagePath, CreatedBy) 
                                     OUTPUT INSERTED.FeedbackID
                                     VALUES (@Title, @Type, @Status, @Description, @ImagePath, @CreatedBy)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Title", txtTitle.Text.Trim());
                    cmd.Parameters.AddWithValue("@Type", cmbType.SelectedItem != null ? cmbType.SelectedItem.ToString() : "");
                    string selectedStatus = (cmbStatus != null && cmbStatus.SelectedItem != null) ? cmbStatus.SelectedItem.ToString() : "Yeni";
                    cmd.Parameters.AddWithValue("@Status", selectedStatus);
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@ImagePath", DBNull.Value);

                    string createdByText = !string.IsNullOrWhiteSpace(txtCreatedBy.Text) ? txtCreatedBy.Text.Trim() : "Anonim";
                    cmd.Parameters.AddWithValue("@CreatedBy", createdByText);

                    int newFeedbackID = Convert.ToInt32(cmd.ExecuteScalar());

                    SaveImagesToDatabase(newFeedbackID, conn);

                    Logger.WriteLog(UserSession.CurrentUserID, "Geri Bildirim Ekleme", $"'{txtTitle.Text.Trim()}' başlıklı yeni geri bildirim oluşturuldu. (ID: {newFeedbackID})");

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
                    cmd.Parameters.AddWithValue("@ImagePath", DBNull.Value);
                    cmd.Parameters.AddWithValue("@ID", selectedFeedbackID);

                    cmd.ExecuteNonQuery();

                    string deleteQuery = "DELETE FROM Images WHERE FeedbackID = @FeedbackID";
                    SqlCommand delCmd = new SqlCommand(deleteQuery, conn);
                    delCmd.Parameters.AddWithValue("@FeedbackID", selectedFeedbackID);
                    delCmd.ExecuteNonQuery();

                    SaveImagesToDatabase(selectedFeedbackID, conn);

                    Logger.WriteLog(UserSession.CurrentUserID, "Geri Bildirim Güncelleme", $"ID'si {selectedFeedbackID} olan geri bildirim güncellendi. Başlık: '{txtTitle.Text.Trim()}'");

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

                        string deleteImgQuery = "DELETE FROM Images WHERE FeedbackID = @ID";
                        SqlCommand cmdImg = new SqlCommand(deleteImgQuery, conn);
                        cmdImg.Parameters.AddWithValue("@ID", selectedFeedbackID);
                        cmdImg.ExecuteNonQuery();

                        string query = "DELETE FROM Feedbacks WHERE FeedbackID = @ID";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@ID", selectedFeedbackID);

                        cmd.ExecuteNonQuery();

                        Logger.WriteLog(UserSession.CurrentUserID, "Geri Bildirim Silme", $"ID'si {selectedFeedbackID} olan geri bildirim ve bağlı tüm görseller silindi.");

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

        private void btnClear_Click(object sender, EventArgs e) => ClearForm();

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

                    int totalCount = selectedImagePaths.Count + selectedImageBytesList.Count;
                    if (lblImagePath != null)
                    {
                        lblImagePath.Text = $"{totalCount} adet görsel yüklü";
                    }
                }
            }
        }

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

                if (btnSave != null) btnSave.Enabled = false;
            }
        }

        private void LoadFeedbackImages(int feedbackID)
        {
            ClearImagePreviews();
            selectedImagePaths.Clear();
            selectedImageBytesList.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT ImageData, ISNULL(ImagePath, '') AS ImagePath FROM Images WHERE FeedbackID = @FeedbackID ORDER BY ImageID ASC";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@FeedbackID", feedbackID);

                    List<Image> loadedImages = new List<Image>();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string imgPath = dr["ImagePath"].ToString();

                            if (dr["ImageData"] != DBNull.Value)
                            {
                                byte[] imgBytes = (byte[])dr["ImageData"];
                                using (MemoryStream ms = new MemoryStream(imgBytes))
                                {
                                    Image img = Image.FromStream(ms);
                                    loadedImages.Add(new Bitmap(img));
                                    selectedImageBytesList.Add(imgBytes);

                                    if (!string.IsNullOrEmpty(imgPath) && File.Exists(imgPath))
                                    {
                                        selectedImagePaths.Add(imgPath);
                                    }

                                    AddImageToSolPreview(imgPath, img, imgBytes);
                                }
                            }
                        }
                    }

                    if (loadedImages.Count > 0)
                    {
                        if (lblImagePath != null)
                            lblImagePath.Text = $"{loadedImages.Count} görsel yüklü";

                        if (pbPreview != null)
                        {
                            pbPreview.Image = new Bitmap(loadedImages[0]);
                            pbPreview.SizeMode = PictureBoxSizeMode.Zoom;
                        }

                        if (flpThumbnails != null)
                        {
                            flpThumbnails.Controls.Clear();

                            foreach (Image img in loadedImages)
                            {
                                PictureBox thumb = new PictureBox
                                {
                                    Size = new Size(60, 50),
                                    SizeMode = PictureBoxSizeMode.Zoom,
                                    Cursor = Cursors.Hand,
                                    Margin = new Padding(3),
                                    BorderStyle = BorderStyle.FixedSingle,
                                    Image = new Bitmap(img)
                                };

                                thumb.Click += (s, e) =>
                                {
                                    if (pbPreview != null && thumb.Image != null)
                                    {
                                        if (pbPreview.Image != null) pbPreview.Image.Dispose();
                                        pbPreview.Image = new Bitmap(thumb.Image);
                                        pbPreview.SizeMode = PictureBoxSizeMode.Zoom;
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
                    MessageBox.Show("Resimler yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaveImagesToDatabase(int feedbackID, SqlConnection conn)
        {
            foreach (string path in selectedImagePaths)
            {
                if (string.IsNullOrEmpty(path) || !File.Exists(path)) continue;

                byte[] imageBytes = File.ReadAllBytes(path);

                string query = "INSERT INTO Images (FeedbackID, ImageData, ImagePath) VALUES (@FeedbackID, @ImageData, @ImagePath)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FeedbackID", feedbackID);
                    cmd.Parameters.AddWithValue("@ImageData", imageBytes);
                    cmd.Parameters.AddWithValue("@ImagePath", path);
                    cmd.ExecuteNonQuery();
                }
            }

            foreach (byte[] bytes in selectedImageBytesList)
            {
                string query = "INSERT INTO Images (FeedbackID, ImageData, ImagePath) VALUES (@FeedbackID, @ImageData, @ImagePath)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FeedbackID", feedbackID);
                    cmd.Parameters.AddWithValue("@ImageData", bytes);
                    cmd.Parameters.AddWithValue("@ImagePath", DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        #endregion

        #region --- FİLTRELEME & ARAMA ---

        private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilter();

        private void btnFilter_Click(object sender, EventArgs e) => ApplyFilter();

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            if (txtSearch != null) txtSearch.Text = "";
            if (cmbFilterType != null) cmbFilterType.SelectedIndex = 0;
            if (cmbFilterStatus != null) cmbFilterStatus.SelectedIndex = 0;
            ListFeedbacks();
        }

        private void ApplyFilter()
        {
            if (dgvFeedbacks.DataSource is DataTable dt)
            {
                string search = txtSearch != null ? txtSearch.Text.Trim().Replace("'", "''") : "";
                string type = (cmbFilterType != null && cmbFilterType.SelectedIndex > 0) ? cmbFilterType.SelectedItem.ToString() : "";
                string status = (cmbFilterStatus != null && cmbFilterStatus.SelectedIndex > 0) ? cmbFilterStatus.SelectedItem.ToString() : "";

                List<string> filters = new List<string>();

                if (!string.IsNullOrEmpty(search))
                    filters.Add($"(Başlık LIKE '%{search}%' OR Açıklama LIKE '%{search}%' OR Ekleyen LIKE '%{search}%')");

                if (!string.IsNullOrEmpty(type))
                    filters.Add($"Tür = '{type}'");

                if (!string.IsNullOrEmpty(status))
                    filters.Add($"Durum = '{status}'");

                dt.DefaultView.RowFilter = string.Join(" AND ", filters);
            }
        }

        #endregion

        #region --- EXCEL DIŞA AKTARIM ---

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

        #endregion

        #region --- PDF DIŞA AKTARIM ---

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
                    "• EVET: Tüm geri bildirim listesini toplu tablo olarak aktarır.\n" +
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

                        float[] widths = new float[] { 14f, 7f, 8f, 32f, 12f, 12f, 15f };
                        pdfTable.SetWidths(widths);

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

                                    List<byte[]> imageBytesList = new List<byte[]>();
                                    if (dgvFeedbacks.Columns.Contains("FeedbackID") && row.Cells["FeedbackID"].Value != null)
                                    {
                                        int fId = Convert.ToInt32(row.Cells["FeedbackID"].Value);
                                        string imgQuery = "SELECT ImageData FROM Images WHERE FeedbackID = @fId ORDER BY ImageID ASC";
                                        using (SqlCommand cmdImg = new SqlCommand(imgQuery, conn))
                                        {
                                            cmdImg.Parameters.AddWithValue("@fId", fId);
                                            using (SqlDataReader reader = cmdImg.ExecuteReader())
                                            {
                                                while (reader.Read())
                                                {
                                                    if (reader["ImageData"] != DBNull.Value)
                                                    {
                                                        imageBytesList.Add((byte[])reader["ImageData"]);
                                                    }
                                                }
                                            }
                                        }
                                    }

                                    if (imageBytesList.Count > 0)
                                    {
                                        int maxAllowed = 6;
                                        int totalCount = imageBytesList.Count;

                                        iTextSharp.text.pdf.PdfPTable imgSubTable = new iTextSharp.text.pdf.PdfPTable(3);
                                        imgSubTable.WidthPercentage = 100;

                                        for (int i = 0; i < Math.Min(totalCount, maxAllowed); i++)
                                        {
                                            try
                                            {
                                                iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(imageBytesList[i]);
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

        private void ExportSingleFeedbackToPdf()
        {
            if (dgvFeedbacks.CurrentRow == null || dgvFeedbacks.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Lütfen önce tablodan bir geri bildirim seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dgvFeedbacks.CurrentRow;

            string GetRowVal(string colName) => dgvFeedbacks.Columns.Contains(colName) && row.Cells[colName].Value != null ? row.Cells[colName].Value.ToString() : "";

            string feedbackId = GetRowVal("FeedbackID");
            string titleVal = GetRowVal("Başlık");
            string typeVal = GetRowVal("Tür");
            string statusVal = GetRowVal("Durum");
            string descVal = GetRowVal("Açıklama");
            string senderVal = GetRowVal("Ekleyen");
            string dateVal = GetRowVal("Tarih");

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "PDF Dosyası|*.pdf", FileName = $"Geri_Bildirim_{feedbackId}_Detay.pdf" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                    iTextSharp.text.pdf.BaseFont bf = iTextSharp.text.pdf.BaseFont.CreateFont(fontPath, iTextSharp.text.pdf.BaseFont.IDENTITY_H, iTextSharp.text.pdf.BaseFont.EMBEDDED);

                    iTextSharp.text.Font titleFont = new iTextSharp.text.Font(bf, 16, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.BLACK);
                    iTextSharp.text.Font headerFont = new iTextSharp.text.Font(bf, 11, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.BLACK);
                    iTextSharp.text.Font bodyFont = new iTextSharp.text.Font(bf, 10, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);

                    iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 25f, 25f, 25f, 25f);

                    using (FileStream stream = new FileStream(sfd.FileName, FileMode.Create))
                    {
                        iTextSharp.text.pdf.PdfWriter.GetInstance(pdfDoc, stream);
                        pdfDoc.Open();

                        iTextSharp.text.Paragraph title = new iTextSharp.text.Paragraph("Geri Bildirim Detay Raporu\n\n", titleFont)
                        {
                            Alignment = iTextSharp.text.Element.ALIGN_CENTER
                        };
                        pdfDoc.Add(title);

                        iTextSharp.text.pdf.PdfPTable infoTable = new iTextSharp.text.pdf.PdfPTable(2) { WidthPercentage = 100 };
                        infoTable.SetWidths(new float[] { 30f, 70f });

                        void AddInfoRow(string label, string val)
                        {
                            iTextSharp.text.pdf.PdfPCell lblCell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(label, headerFont))
                            {
                                BackgroundColor = new iTextSharp.text.BaseColor(240, 243, 246),
                                Padding = 6
                            };
                            iTextSharp.text.pdf.PdfPCell valCell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(val, bodyFont))
                            {
                                Padding = 6
                            };
                            infoTable.AddCell(lblCell);
                            infoTable.AddCell(valCell);
                        }

                        AddInfoRow("Geri Bildirim ID", feedbackId);
                        AddInfoRow("Başlık", titleVal);
                        AddInfoRow("Tür", typeVal);
                        AddInfoRow("Durum", statusVal);
                        AddInfoRow("Ekleyen", senderVal);
                        AddInfoRow("Tarih", dateVal);
                        AddInfoRow("Açıklama", descVal);

                        pdfDoc.Add(infoTable);

                        if (int.TryParse(feedbackId, out int fId))
                        {
                            List<byte[]> images = new List<byte[]>();
                            using (SqlConnection conn = new SqlConnection(connectionString))
                            {
                                conn.Open();
                                string query = "SELECT ImageData FROM Images WHERE FeedbackID = @fId ORDER BY ImageID ASC";
                                using (SqlCommand cmd = new SqlCommand(query, conn))
                                {
                                    cmd.Parameters.AddWithValue("@fId", fId);
                                    using (SqlDataReader reader = cmd.ExecuteReader())
                                    {
                                        while (reader.Read())
                                        {
                                            if (reader["ImageData"] != DBNull.Value)
                                                images.Add((byte[])reader["ImageData"]);
                                        }
                                    }
                                }
                            }

                            if (images.Count > 0)
                            {
                                iTextSharp.text.Paragraph imgHeader = new iTextSharp.text.Paragraph("\nEkteki Görseller:\n\n", headerFont);
                                pdfDoc.Add(imgHeader);

                                foreach (byte[] imgBytes in images)
                                {
                                    try
                                    {
                                        iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(imgBytes);
                                        img.ScaleToFit(500f, 350f);
                                        img.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                                        pdfDoc.Add(img);
                                        pdfDoc.Add(new iTextSharp.text.Paragraph("\n"));
                                    }
                                    catch { }
                                }
                            }
                        }

                        pdfDoc.Close();
                        stream.Close();
                    }

                    MessageBox.Show("Seçili geri bildirim detay raporu PDF olarak başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        #endregion
    }
}