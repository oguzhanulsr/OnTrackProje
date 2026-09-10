using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using OnTrack.Helpers;

namespace OnTrack.Forms
{
    public partial class OvertimeForm : Form
    {
        private int overtimeSeconds = 0;
        private int breakSeconds = 0;
        private int targetBreakSeconds = 0;

        private int currentOvertimeId = 0;
        private int currentBreakId = 0;

        private string currentActiveDateFilter = "today";

        private int currentUserId = UserSession.CurrentUserID > 0 ? UserSession.CurrentUserID : 1;
        private bool isAdmin = UserSession.CurrentRoleID == 1;

        public OvertimeForm()
        {
            InitializeComponent();

            this.Load += OvertimeForm_Load;

            // Timer Bağlantıları
            timerOvertime.Tick += TimerOvertime_Tick;
            timerBreak.Tick += TimerBreak_Tick;

            // Buton Bağlantıları
            btnStartOvertime.Click += btnStartOvertime_Click;
            btnStartBreak.Click += btnStartBreak_Click;
            btnEndBreak.Click += btnEndBreak_Click;
            btnEndOvertime.Click += btnEndOvertime_Click;

            // Filtreleme Bağlantıları
            btnFilterToday.Click += (s, e) => ApplyDateFilter("today");
            btnFilterWeek.Click += (s, e) => ApplyDateFilter("week");
            btnFilterMonth.Click += (s, e) => ApplyDateFilter("month");
            dtpFilterDate.ValueChanged += (s, e) => ApplyDateFilter("date");

            // Arama ve Gelişmiş Filtreleme
            btnApplyFilter.Click += (s, e) => ExecuteAdvancedFilter();
            btnClearFilter.Click += (s, e) => ResetFilters();
            txtSearch.TextChanged += (s, e) => ExecuteAdvancedFilter();

            // Dışa Aktar Butonları
            btnExportExcel.Click += btnExportExcel_Click;
            btnExportPdf.Click += btnExportPdf_Click;

            // Grid Olayları (CellFormatting ve Seçim Değişimi)
            dgvOvertimeSummary.SelectionChanged += DgvOvertimeSummary_SelectionChanged;
            dgvOvertimeSummary.CellFormatting += dgvOvertimeSummary_CellFormatting;
            dgvBreakHistory.CellFormatting += dgvBreakHistory_CellFormatting;

            // Header Responsive Event
            if (flpGridHeader != null)
            {
                flpGridHeader.Resize += flpGridHeader_Resize;
            }
        }

        private void OvertimeForm_Load(object sender, EventArgs e)
        {
            ResetUI();

            lblTitle.Text = isAdmin ? "Mesai & Mola İzleme (Admin)" : "Mesai ve Mola Takibi";

            ApplyDateFilter("today");
        }

        #region --- Grid Tıklama ve Seçim Olayı (Master-Detail) ---

        private void DgvOvertimeSummary_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvOvertimeSummary.CurrentRow == null) return;

            if (dgvOvertimeSummary.Columns.Contains("OvertimeLogId") && dgvOvertimeSummary.CurrentRow.Cells["OvertimeLogId"].Value != null)
            {
                int selectedId = Convert.ToInt32(dgvOvertimeSummary.CurrentRow.Cells["OvertimeLogId"].Value);
                LoadBreakDetailsForOvertime(selectedId);
            }
            else if (dgvOvertimeSummary.Columns.Contains("Id") && dgvOvertimeSummary.CurrentRow.Cells["Id"].Value != null)
            {
                int selectedId = Convert.ToInt32(dgvOvertimeSummary.CurrentRow.Cells["Id"].Value);
                LoadBreakDetailsForOvertime(selectedId);
            }
        }

        private void LoadBreakDetailsForOvertime(int overtimeLogId)
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT 
                                        BreakType AS [Mola Türü],
                                        CONVERT(VARCHAR(5), BreakStartTime, 108) AS [Başlangıç],
                                        ISNULL(CONVERT(VARCHAR(5), BreakEndTime, 108), '-') AS [Bitiş],
                                        CAST(ISNULL(ActualDuration, DATEDIFF(MINUTE, BreakStartTime, GETDATE())) AS VARCHAR) + ' Dk' AS [Süre],
                                        CASE WHEN IsOverdue = 1 THEN 'Aşıldı' ELSE 'Normal' END AS [İhlal Durumu],
                                        ISNULL(Description, '-') AS [Açıklama]
                                     FROM dbo.BreakLogs
                                     WHERE OvertimeLogId = @OvertimeLogId
                                     ORDER BY BreakStartTime DESC";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@OvertimeLogId", overtimeLogId);
                        using (var adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvBreakHistory.DataSource = dt;

                            // Kolonları otomatik olarak ekrana yayma
                            dgvBreakHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        }
                    }
                }
            }
            catch
            {
                // Sessiz geçilebilir
            }
        }

        #endregion

        #region --- FlowLayoutPanel Responsive İşlemi ---

        private void flpGridHeader_Resize(object sender, EventArgs e)
        {
            int totalControls = flpGridHeader.Controls.Count;
            if (totalControls == 0) return;

            int availableWidth = flpGridHeader.ClientSize.Width - flpGridHeader.Padding.Horizontal;
            int targetWidth = (availableWidth / totalControls) - 5;

            flpGridHeader.SuspendLayout();
            foreach (Control ctrl in flpGridHeader.Controls)
            {
                if (targetWidth > ctrl.MinimumSize.Width)
                {
                    ctrl.Width = targetWidth;
                }
                else
                {
                    ctrl.Width = ctrl.MinimumSize.Width;
                }
            }
            flpGridHeader.ResumeLayout();
        }

        #endregion

        #region --- DataGrid Cell Formatting ---

        private void dgvOvertimeSummary_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvOvertimeSummary.Columns[e.ColumnIndex].Name == "Durum" && e.Value != null)
            {
                string val = e.Value.ToString();
                if (val == "Devam Ediyor" || val == "Mesaide" || val == "Active" || val == "Completed")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(16, 185, 129);
                    e.CellStyle.Font = new Font(dgvOvertimeSummary.Font, FontStyle.Bold);
                }
                else if (val == "Molada")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(245, 158, 11);
                    e.CellStyle.Font = new Font(dgvOvertimeSummary.Font, FontStyle.Bold);
                }
            }
        }

        private void dgvBreakHistory_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((dgvBreakHistory.Columns[e.ColumnIndex].Name == "İhlal Durumu" || dgvBreakHistory.Columns[e.ColumnIndex].Name == "Durum") && e.Value != null)
            {
                string status = e.Value.ToString();
                if (status == "Aşıldı" || status == "Aşımda")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(239, 68, 68);
                    e.CellStyle.Font = new Font(dgvBreakHistory.Font, FontStyle.Bold);
                }
                else if (status == "Normal")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(16, 185, 129);
                    e.CellStyle.Font = new Font(dgvBreakHistory.Font, FontStyle.Bold);
                }
            }
        }

        #endregion

        #region --- Zamanlayıcı (Timer) Olayları ---

        private void TimerOvertime_Tick(object sender, EventArgs e)
        {
            overtimeSeconds++;
            TimeSpan ts = TimeSpan.FromSeconds(overtimeSeconds);
            lblWorkTimer.Text = ts.ToString(@"hh\:mm\:ss");
        }

        private void TimerBreak_Tick(object sender, EventArgs e)
        {
            breakSeconds++;
            TimeSpan ts = TimeSpan.FromSeconds(breakSeconds);
            lblBreakTimer.Text = $"Mola Süresi: {ts:mm\\:ss}";

            if (targetBreakSeconds > 0 && breakSeconds > targetBreakSeconds)
            {
                lblBreakTimer.ForeColor = Color.FromArgb(239, 68, 68);
            }
        }

        #endregion

        #region --- Buton Tıklama Olayları ---

        private void btnStartOvertime_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO dbo.OvertimeLogs (UserId, WorkDate, CheckInTime, Status, Description) 
                                    VALUES (@userId, CAST(GETDATE() AS DATE), @startTime, 'Active', @description);
                                    SELECT SCOPE_IDENTITY();";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", currentUserId);
                        cmd.Parameters.AddWithValue("@startTime", DateTime.Now);
                        cmd.Parameters.AddWithValue("@description", string.IsNullOrWhiteSpace(txtNote.Text) ? (object)DBNull.Value : txtNote.Text.Trim());
                        currentOvertimeId = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }

                overtimeSeconds = 0;
                timerOvertime.Start();

                chipStatus.Text = "Mesai Devam Ediyor";
                chipStatus.FillColor = Color.FromArgb(16, 185, 129);

                btnStartOvertime.Enabled = false;
                btnStartBreak.Enabled = true;
                btnEndBreak.Enabled = false;
                btnEndOvertime.Enabled = true;
                cmbBreakType.Enabled = true;
                txtNote.Clear();

                ExecuteAdvancedFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mesai başlatılırken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStartBreak_Click(object sender, EventArgs e)
        {
            if (cmbBreakType.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir mola türü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedBreak = cmbBreakType.SelectedItem.ToString();
            if (selectedBreak.Contains("30 dk")) targetBreakSeconds = 30 * 60;
            else if (selectedBreak.Contains("15 dk")) targetBreakSeconds = 15 * 60;
            else if (selectedBreak.Contains("10 dk")) targetBreakSeconds = 10 * 60;
            else targetBreakSeconds = 0;

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO dbo.BreakLogs (OvertimeLogId, BreakType, PlannedDuration, BreakStartTime, Description) 
                                    VALUES (@overtimeId, @breakType, @plannedDuration, @startTime, @description);
                                    SELECT SCOPE_IDENTITY();";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@overtimeId", currentOvertimeId);
                        cmd.Parameters.AddWithValue("@breakType", selectedBreak);
                        cmd.Parameters.AddWithValue("@plannedDuration", targetBreakSeconds / 60);
                        cmd.Parameters.AddWithValue("@startTime", DateTime.Now);
                        cmd.Parameters.AddWithValue("@description", string.IsNullOrWhiteSpace(txtNote.Text) ? (object)DBNull.Value : txtNote.Text.Trim());
                        currentBreakId = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }

                timerOvertime.Stop();
                breakSeconds = 0;
                lblBreakTimer.ForeColor = Color.FromArgb(245, 158, 11);
                timerBreak.Start();

                chipStatus.Text = "Molada";
                chipStatus.FillColor = Color.FromArgb(245, 158, 11);

                btnStartBreak.Enabled = false;
                btnEndBreak.Enabled = true;
                btnEndOvertime.Enabled = false;
                cmbBreakType.Enabled = false;
                txtNote.Clear();

                ExecuteAdvancedFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mola başlatılırken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEndBreak_Click(object sender, EventArgs e)
        {
            try
            {
                bool isOverdue = targetBreakSeconds > 0 && breakSeconds > targetBreakSeconds;

                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE dbo.BreakLogs 
                                    SET BreakEndTime = @endTime, 
                                        ActualDuration = @duration, 
                                        IsOverdue = @isOverdue 
                                    WHERE Id = @breakId";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@endTime", DateTime.Now);
                        cmd.Parameters.AddWithValue("@duration", (int)Math.Round(breakSeconds / 60.0));
                        cmd.Parameters.AddWithValue("@isOverdue", isOverdue ? 1 : 0);
                        cmd.Parameters.AddWithValue("@breakId", currentBreakId);
                        cmd.ExecuteNonQuery();
                    }
                }

                timerBreak.Stop();
                timerOvertime.Start();

                chipStatus.Text = "Mesai Devam Ediyor";
                chipStatus.FillColor = Color.FromArgb(16, 185, 129);

                btnStartBreak.Enabled = true;
                btnEndBreak.Enabled = false;
                btnEndOvertime.Enabled = true;
                cmbBreakType.Enabled = true;

                ExecuteAdvancedFilter();
                UpdateSummaryCards();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mola sonlandırılırken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEndOvertime_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Mesaiyi sonlandırmak istediğinize emin misiniz?", "Mesai Bitişi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE dbo.OvertimeLogs 
                                    SET CheckOutTime = @endTime, 
                                        NetWorkMinutes = @workMinutes, 
                                        Status = 'Completed' 
                                    WHERE Id = @overtimeId";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@endTime", DateTime.Now);
                        cmd.Parameters.AddWithValue("@workMinutes", (int)Math.Round(overtimeSeconds / 60.0));
                        cmd.Parameters.AddWithValue("@overtimeId", currentOvertimeId);
                        cmd.ExecuteNonQuery();
                    }
                }

                timerOvertime.Stop();
                timerBreak.Stop();

                MessageBox.Show("Mesai başarıyla tamamlandı ve kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ResetUI();
                ExecuteAdvancedFilter();
                UpdateSummaryCards();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mesai sonlandırılırken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region --- Veri Yükleme ve Filtreleme ---

        private void ApplyDateFilter(string filterType)
        {
            currentActiveDateFilter = filterType;
            ExecuteAdvancedFilter();
            UpdateSummaryCards();
        }

        private void ResetFilters()
        {
            txtSearch.Clear();
            if (cmbFilterBreakType.Items.Count > 0) cmbFilterBreakType.SelectedIndex = 0;
            if (cmbFilterStatus.Items.Count > 0) cmbFilterStatus.SelectedIndex = 0;
            ApplyDateFilter("today");
        }

        private void ExecuteAdvancedFilter()
        {
            StringBuilder filterQuery = new StringBuilder();
            string formattedSelectedDate = dtpFilterDate.Value.ToString("yyyy-MM-dd");

            switch (currentActiveDateFilter)
            {
                case "today":
                    filterQuery.Append(" AND CAST(Tarih AS DATE) = CAST(GETDATE() AS DATE)");
                    break;
                case "week":
                    filterQuery.Append(" AND CAST(Tarih AS DATE) >= DATEADD(day, -7, GETDATE())");
                    break;
                case "month":
                    filterQuery.Append(" AND CAST(Tarih AS DATE) >= DATEADD(month, -1, GETDATE())");
                    break;
                case "date":
                    filterQuery.Append($" AND CAST(Tarih AS DATE) = '{formattedSelectedDate}'");
                    break;
            }

            string searchText = txtSearch.Text.Trim().Replace("'", "''");
            if (!string.IsNullOrEmpty(searchText))
            {
                filterQuery.Append($" AND (Personel LIKE '%{searchText}%' OR MesaiAçıklaması LIKE '%{searchText}%')");
            }

            LoadOvertimeSummaryGrid(filterQuery.ToString());
        }

        private void LoadOvertimeSummaryGrid(string customFilter = "")
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();

                    string query = $@"SELECT 
                                o.Id AS OvertimeLogId,
                                ISNULL(u.FullName, 'Bilinmiyor') AS [Personel],
                                CONVERT(VARCHAR(10), o.WorkDate, 104) AS [Tarih],
                                CONVERT(VARCHAR(5), o.CheckInTime, 108) AS [Başlangıç],
                                ISNULL(CONVERT(VARCHAR(5), o.CheckOutTime, 108), '-') AS [Bitiş],
                                CAST(ISNULL(o.NetWorkMinutes, 0) AS VARCHAR) + ' Dk' AS [Net Çalışma],
                                CAST(ISNULL(o.TotalBreakMinutes, 0) AS VARCHAR) + ' Dk' AS [Toplam Mola],
                                'Tamamlandı' AS [Durum],
                                ISNULL(o.Description, '-') AS [Açıklama]
                             FROM dbo.OvertimeLogs o
                             LEFT JOIN dbo.Users u ON o.UserId = u.UserId
                             WHERE 1=1";

                    if (!string.IsNullOrEmpty(customFilter))
                    {
                        string adjustedFilter = customFilter
                            .Replace("Tarih", "o.WorkDate")
                            .Replace("Personel", "u.FullName");

                        query += " " + adjustedFilter;
                    }

                    if (!isAdmin)
                    {
                        query += $" AND o.UserId = {currentUserId}";
                    }

                    query += " ORDER BY o.WorkDate DESC, o.CheckInTime DESC";

                    using (var adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvOvertimeSummary.DataSource = dt;

                        if (dgvOvertimeSummary.Columns.Contains("OvertimeLogId"))
                        {
                            dgvOvertimeSummary.Columns["OvertimeLogId"].Visible = false;
                        }

                        dgvOvertimeSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mesai özeti yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region --- Dışa Aktarım (Excel & PDF) ---

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (dgvOvertimeSummary.Rows.Count == 0)
            {
                MessageBox.Show("Dışa aktarılacak veri bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV Dosyası (*.csv)|*.csv",
                FileName = $"Mesai_Mola_Raporu_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();

                for (int i = 0; i < dgvOvertimeSummary.Columns.Count; i++)
                {
                    if (dgvOvertimeSummary.Columns[i].Visible)
                    {
                        sb.Append(dgvOvertimeSummary.Columns[i].HeaderText + (i == dgvOvertimeSummary.Columns.Count - 1 ? "" : ","));
                    }
                }
                sb.AppendLine();

                foreach (DataGridViewRow row in dgvOvertimeSummary.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        for (int i = 0; i < dgvOvertimeSummary.Columns.Count; i++)
                        {
                            if (dgvOvertimeSummary.Columns[i].Visible)
                            {
                                sb.Append(row.Cells[i].Value?.ToString() + (i == dgvOvertimeSummary.Columns.Count - 1 ? "" : ","));
                            }
                        }
                        sb.AppendLine();
                    }
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Veriler başarıyla Excel formatında dışa aktarıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnExportPdf_Click(object sender, EventArgs e)
        {
            if (dgvOvertimeSummary.Rows.Count == 0)
            {
                MessageBox.Show("Dışa aktarılacak veri bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kullanıcıya dialog sorusu çıkarıyoruz
            DialogResult dialogResult = MessageBox.Show(
                "Tüm listeyi mi dışa aktarmak istersiniz?\n\n" +
                "[Evet] : Tüm Mesai Listesini Al (Özet Rapor)\n" +
                "[Hayır] : Seçili Personelin Detaylı Raporunu Al ",
                "PDF Rapor Türü Seçimi",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
                // 1. TÜM LİSTE (Fotoğraf 1'deki Tablo)
                PdfReporter.ExportGridToPdf(
                    dgvOvertimeSummary,
                    "MESAİ VE MOLA TAKİP RAPORU",
                    $"Mesai_Mola_Raporu_{DateTime.Now:yyyyMMdd}.pdf"
                );
            }
            else if (dialogResult == DialogResult.No)
            {
                // 2. SEÇİLİ KİŞİNİN DETAYLI RAPORU (Fotoğraf 2'deki Alt Mola Detayları Dahil)
                if (dgvOvertimeSummary.CurrentRow == null || dgvOvertimeSummary.CurrentRow.IsNewRow)
                {
                    MessageBox.Show("Lütfen önce tablodan bir personel kaydı seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ExportSelectedPersonDetailedPdf();
            }
        }

        /// <summary>
        /// Seçili personelin mesai ve mola detaylarını tablo formatında toplu PDF olarak aktarır.
        /// </summary>
        private void ExportSelectedPersonDetailedPdf()
        {
            if (dgvOvertimeSummary.CurrentRow == null || dgvOvertimeSummary.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Lütfen önce tablodan bir personel kaydı seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = dgvOvertimeSummary.CurrentRow;

            string personName = selectedRow.Cells["Personel"].Value?.ToString() ?? "Personel";
            string workDate = selectedRow.Cells["Tarih"].Value?.ToString() ?? "";

            using (DataGridView dgvDetail = new DataGridView())
            {
                // Yalnızca ihtiyacımız olan 2 kolonu tanımlıyoruz
                dgvDetail.Columns.Add("Kategori", "Kategori / Tür");
                dgvDetail.Columns.Add("Detay", "Detay / Açıklama");

                // --- MESAİ GENEL BİLGİLERİ ---
                dgvDetail.Rows.Add("Personel Adı", personName);
                dgvDetail.Rows.Add("Tarih", workDate);
                dgvDetail.Rows.Add("Mesai Başlangıç", selectedRow.Cells["Başlangıç"].Value?.ToString() ?? "-");
                dgvDetail.Rows.Add("Mesai Bitiş", selectedRow.Cells["Bitiş"].Value?.ToString() ?? "-");
                dgvDetail.Rows.Add("Net Çalışma", selectedRow.Cells["Net Çalışma"].Value?.ToString() ?? "-");
                dgvDetail.Rows.Add("Toplam Mola Süresi", selectedRow.Cells["Toplam Mola"].Value?.ToString() ?? "-");
                dgvDetail.Rows.Add("Durum", selectedRow.Cells["Durum"].Value?.ToString() ?? "-");
                dgvDetail.Rows.Add("Mesai Açıklaması", selectedRow.Cells["Açıklama"].Value?.ToString() ?? "-");

                // --- AYRAÇ SATIRI ---
                dgvDetail.Rows.Add("MOLA DETAYLARI", "------------------------------------------");

                // --- MOLA DETAYLARI ---
                if (dgvBreakHistory.Rows.Count > 0)
                {
                    int breakIndex = 1;
                    foreach (DataGridViewRow bRow in dgvBreakHistory.Rows)
                    {
                        if (!bRow.IsNewRow)
                        {
                            string molaTur = bRow.Cells["Mola Türü"].Value?.ToString() ?? "-";
                            string baslangic = bRow.Cells["Başlangıç"].Value?.ToString() ?? "-";
                            string bitis = bRow.Cells["Bitiş"].Value?.ToString() ?? "-";
                            string sure = bRow.Cells["Süre"].Value?.ToString() ?? "-";
                            string ihlal = bRow.Cells["İhlal Durumu"].Value?.ToString() ?? "-";
                            string aciklama = bRow.Cells["Açıklama"].Value?.ToString() ?? "-";

                            // Parantez formatlaması düzeltildi: "Tür (Başlangıç - Bitiş)"
                            dgvDetail.Rows.Add($"Mola {breakIndex} - Tür & Zaman", $"{molaTur} ({baslangic} - {bitis})");
                            dgvDetail.Rows.Add($"Mola {breakIndex} - Süre & İhlal", $"{sure} | İhlal: {ihlal}");

                            if (!string.IsNullOrEmpty(aciklama) && aciklama != "-")
                            {
                                dgvDetail.Rows.Add($"Mola {breakIndex} - Açıklama", aciklama);
                            }
                            breakIndex++;
                        }
                    }
                }
                else
                {
                    dgvDetail.Rows.Add("Mola Detayı", "Bu mesaiye ait kayıtlı mola bulunmamaktadır.");
                }

                PdfReporter.ExportGridToPdf(
                    dgvDetail,
                    $"{personName.ToUpper()} - MESAİ VE MOLA DETAY RAPORU",
                    $"{personName}_Mesai_Detay_{DateTime.Now:yyyyMMdd}.pdf"
                );
            }
        }

        #endregion

        #region --- Ekran Sıfırlama ve Kart Güncellemeleri ---

        private void ResetUI()
        {
            overtimeSeconds = 0;
            breakSeconds = 0;
            currentOvertimeId = 0;
            currentBreakId = 0;

            lblWorkTimer.Text = "00:00:00";
            lblBreakTimer.Text = "Mola Süresi: 00:00";
            lblBreakTimer.ForeColor = Color.FromArgb(245, 158, 11);

            chipStatus.Text = "Mesai Başlamadı";
            chipStatus.FillColor = Color.FromArgb(100, 116, 139);

            btnStartOvertime.Enabled = true;
            btnStartBreak.Enabled = false;
            btnEndBreak.Enabled = false;
            btnEndOvertime.Enabled = false;
            cmbBreakType.Enabled = true;
            txtNote.Clear();
        }

        private void UpdateSummaryCards()
        {
            try
            {
                string dateCondition = "";
                string formattedSelectedDate = dtpFilterDate.Value.ToString("yyyy-MM-dd");

                switch (currentActiveDateFilter)
                {
                    case "today":
                        dateCondition = "AND WorkDate = CAST(GETDATE() AS DATE)";
                        break;
                    case "week":
                        dateCondition = "AND WorkDate >= DATEADD(day, -7, GETDATE())";
                        break;
                    case "month":
                        dateCondition = "AND WorkDate >= DATEADD(month, -1, GETDATE())";
                        break;
                    case "date":
                        dateCondition = $"AND WorkDate = '{formattedSelectedDate}'";
                        break;
                }

                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();

                    string userFilter = isAdmin ? $"WHERE 1=1 {dateCondition}" : $"WHERE UserId = @userId {dateCondition}";
                    string breakUserFilter = isAdmin ? $"WHERE OvertimeLogId IN (SELECT Id FROM dbo.OvertimeLogs WHERE 1=1 {dateCondition})" : $"WHERE OvertimeLogId IN (SELECT Id FROM dbo.OvertimeLogs WHERE UserId = @userId {dateCondition})";

                    string query = $@"SELECT 
                                        ISNULL(SUM(NetWorkMinutes), 0) AS TotalWork,
                                        (SELECT ISNULL(SUM(ActualDuration), 0) FROM dbo.BreakLogs {breakUserFilter}) AS TotalBreak,
                                        (SELECT COUNT(*) FROM dbo.BreakLogs WHERE IsOverdue = 1 AND OvertimeLogId IN (SELECT Id FROM dbo.OvertimeLogs WHERE 1=1 {(isAdmin ? "" : "AND UserId = @userId")} {dateCondition})) AS OverdueCount
                                     FROM dbo.OvertimeLogs 
                                     {userFilter}";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        if (!isAdmin)
                            cmd.Parameters.AddWithValue("@userId", currentUserId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblCardWorkVal.Text = $"{Convert.ToDouble(reader["TotalWork"]):N0} Dk";
                                lblCardBreakVal.Text = $"{Convert.ToDouble(reader["TotalBreak"]):N0} Dk";
                                lblCardOverdueVal.Text = reader["OverdueCount"].ToString();
                            }
                        }
                    }
                }
            }
            catch
            {
                lblCardWorkVal.Text = "0 Dk";
                lblCardBreakVal.Text = "0 Dk";
                lblCardOverdueVal.Text = "0";
            }
        }

        #endregion
    }
}