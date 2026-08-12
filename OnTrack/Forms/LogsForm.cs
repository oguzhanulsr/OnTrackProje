using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using OnTrack.Helpers;
using OnTrack.Models;

namespace OnTrack.Forms
{
    public partial class LogsForm : Form
    {
        private List<LogEntry> _allLogs = new List<LogEntry>();

        public LogsForm()
        {
            InitializeComponent();
            SetupFormEvents();
        }

        private void SetupFormEvents()
        {
            this.Load += LogsForm_Load;
            this.btnFilter.Click += BtnFilter_Click;
            this.btnClearFilter.Click += BtnClearFilter_Click;
            this.dgvLogs.CellFormatting += DgvLogs_CellFormatting;

            this.txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    ApplyFilters();
                }
            };
        }

        private void LogsForm_Load(object sender, EventArgs e)
        {
            bool isAdmin = (UserSession.CurrentUserID == 1) ||
                           (UserSession.CurrentRoleID == 1) ||
                           (UserSession.CurrentRoleName?.Equals("Admin", StringComparison.OrdinalIgnoreCase) == true);

            if (!isAdmin)
            {
                MessageBox.Show("Sistem loglarını yalnızca yönetici (Admin) yetkisine sahip kullanıcılar görüntüleyebilir!",
                                "Erişim Engellendi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                this.BeginInvoke(new MethodInvoker(this.Close));
                return;
            }

            InitializeFilters();
            LoadLogsFromDatabase();
            ApplyFilters();
        }

        private void InitializeFilters()
        {
            cmbLogLevel.Items.Clear();
            cmbLogLevel.Items.Add("Tümü");
            cmbLogLevel.Items.Add("Info");
            cmbLogLevel.Items.Add("Warning");
            cmbLogLevel.Items.Add("Error");
            cmbLogLevel.SelectedIndex = 0;

            dtpStartDate.Value = DateTime.Now.AddDays(-30);
            dtpEndDate.Value = DateTime.Now;
        }

        private void LoadLogsFromDatabase()
        {
            _allLogs.Clear();

            try
            {
                string query = @"
                    SELECT 
                        l.LogId,
                        l.UserId,
                        l.ActionType,
                        l.Description,
                        l.CreatedDate,
                        COALESCE(
                            u.Username, 
                            CASE 
                                WHEN l.UserId IS NOT NULL AND l.UserId > 0 THEN 'Kullanıcı #' + CAST(l.UserId AS VARCHAR) 
                                ELSE 'Geçersiz Kullanıcı' 
                            END
                        ) AS Username
                    FROM ActivityLogs l
                    LEFT JOIN Users u ON l.UserId = u.UserId
                    ORDER BY l.CreatedDate DESC";

                DataTable dt = DbHelper.ExecuteQuery(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        string actionType = row["ActionType"]?.ToString() ?? "";
                        string description = row["Description"]?.ToString() ?? "";
                        string username = row["Username"]?.ToString() ?? "Geçersiz Kullanıcı";

                        // 🎯 ANALİZ METNİ (Kullanıcı adı KESİNLİKLE dahil edilmiyor)
                        string logContentToAnalyze = $"{actionType} {description}";

                        string level = "Info";

                        // 🔴 1. SİSTEMSEL HATA (Error) - Yazılımsal Çökme / Kod İstisnası
                        if (ContainsAny(logContentToAnalyze, "Exception", "Critical", "Sistem Hatası", "Çöktü", "DbError", "Fatal"))
                        {
                            level = "Error";
                        }
                        // 🟡 2. KULLANICI UYARISI (Warning) - Yanlış Şifre, Bulunamayan Kullanıcı, Hatalı İşlem vb.
                        else if (ContainsAny(logContentToAnalyze, "Uyarı", "Warning", "Hatalı", "Yanlış", "Başarısız", "Failed", "Bulunamadı", "Engellendi", "Yetkisiz"))
                        {
                            level = "Warning";
                        }

                        _allLogs.Add(new LogEntry
                        {
                            Id = row["UserId"] != DBNull.Value ? Convert.ToInt32(row["UserId"]) : 0,
                            Timestamp = Convert.ToDateTime(row["CreatedDate"]),
                            LogLevel = level,
                            User = username,
                            Module = string.IsNullOrWhiteSpace(actionType) ? "Sistem" : actionType,
                            Message = description
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanından loglar çekilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ContainsAny(string text, params string[] keywords)
        {
            if (string.IsNullOrEmpty(text)) return false;

            foreach (var keyword in keywords)
            {
                if (text.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }
            return false;
        }

        private void BtnFilter_Click(object sender, EventArgs e)
        {
            LoadLogsFromDatabase();
            ApplyFilters();
        }

        private void BtnClearFilter_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbLogLevel.SelectedIndex = 0;
            dtpStartDate.Value = DateTime.Now.AddDays(-30);
            dtpEndDate.Value = DateTime.Now;
            LoadLogsFromDatabase();
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var filtered = _allLogs.AsEnumerable();

            string searchKeyword = txtSearch.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(searchKeyword))
            {
                filtered = filtered.Where(l =>
                    (l.Message != null && l.Message.ToLower().Contains(searchKeyword)) ||
                    (l.User != null && l.User.ToLower().Contains(searchKeyword)) ||
                    (l.Module != null && l.Module.ToLower().Contains(searchKeyword)));
            }

            string selectedLevel = cmbLogLevel.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(selectedLevel) && selectedLevel != "Tümü")
            {
                filtered = filtered.Where(l => l.LogLevel.Equals(selectedLevel, StringComparison.OrdinalIgnoreCase));
            }

            DateTime start = dtpStartDate.Value.Date;
            DateTime end = dtpEndDate.Value.Date.AddDays(1).AddTicks(-1);
            filtered = filtered.Where(l => l.Timestamp >= start && l.Timestamp <= end);

            var resultList = filtered.OrderByDescending(l => l.Timestamp).ToList();
            dgvLogs.DataSource = resultList;

            ConfigureGridColumns();

            lblStatus.Text = $"Toplam Kayıt: {resultList.Count} log bulundu.";
        }

        private void ConfigureGridColumns()
        {
            if (dgvLogs.Columns["Id"] != null) dgvLogs.Columns["Id"].HeaderText = "Kullanıcı ID";
            if (dgvLogs.Columns["Timestamp"] != null) dgvLogs.Columns["Timestamp"].HeaderText = "Tarih / Saat";
            if (dgvLogs.Columns["LogLevel"] != null) dgvLogs.Columns["LogLevel"].HeaderText = "Seviye";
            if (dgvLogs.Columns["Module"] != null) dgvLogs.Columns["Module"].HeaderText = "Modül";
            if (dgvLogs.Columns["User"] != null) dgvLogs.Columns["User"].HeaderText = "Kullanıcı";
            if (dgvLogs.Columns["Message"] != null) dgvLogs.Columns["Message"].HeaderText = "Açıklama / Mesaj";
        }

        private void DgvLogs_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvLogs.Columns[e.ColumnIndex].Name == "LogLevel" && e.Value != null)
            {
                string level = e.Value.ToString();
                if (level.Equals("Error", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = Color.DarkRed;
                    e.CellStyle.Font = new Font(dgvLogs.Font, FontStyle.Bold);
                }
                else if (level.Equals("Warning", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = Color.DarkOrange;
                    e.CellStyle.Font = new Font(dgvLogs.Font, FontStyle.Bold);
                }
                else if (level.Equals("Info", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = Color.DarkBlue;
                }
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (dgvLogs.Rows.Count == 0)
            {
                MessageBox.Show("Dışa aktarılacak log verisi bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dialogResult = MessageBox.Show(
                "Excel Rapor Türünü Seçin:\n\n" +
                "• EVET: Tüm sistem logları listesini toplu tablo olarak aktarır.\n" +
                "• HAYIR: Seçili olan log kaydının detaylı raporunu aktarır.",
                "Excel Dışa Aktarma Seçeneği",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Cancel)
                return;

            List<DataGridViewRow> rowsToExport = new List<DataGridViewRow>();

            if (dialogResult == DialogResult.Yes)
            {
                rowsToExport = dgvLogs.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow).ToList();
            }
            else if (dialogResult == DialogResult.No)
            {
                if (dgvLogs.CurrentRow == null || dgvLogs.CurrentRow.IsNewRow)
                {
                    MessageBox.Show("Lütfen dışa aktarmak istediğiniz log satırını listeden seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                rowsToExport.Add(dgvLogs.CurrentRow);
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Dosyası (*.xlsx)|*.xlsx";
                sfd.FileName = $"Sistem_Loglari_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var workbook = new ClosedXML.Excel.XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("Sistem Logları");

                            for (int i = 0; i < dgvLogs.Columns.Count; i++)
                            {
                                worksheet.Cell(1, i + 1).Value = dgvLogs.Columns[i].HeaderText;
                                worksheet.Cell(1, i + 1).Style.Font.Bold = true;
                                worksheet.Cell(1, i + 1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#1E293B");
                                worksheet.Cell(1, i + 1).Style.Font.FontColor = ClosedXML.Excel.XLColor.White;
                            }

                            for (int r = 0; r < rowsToExport.Count; r++)
                            {
                                for (int c = 0; c < dgvLogs.Columns.Count; c++)
                                {
                                    var cellValue = rowsToExport[r].Cells[c].Value;
                                    worksheet.Cell(r + 2, c + 1).Value = cellValue != null ? cellValue.ToString() : "";
                                }
                            }

                            worksheet.Columns().AdjustToContents();
                            workbook.SaveAs(sfd.FileName);
                        }

                        MessageBox.Show("Loglar başarıyla Excel dosyasına aktarıldı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Excel aktarımı sırasında bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnExportPdf_Click(object sender, EventArgs e)
        {
            if (dgvLogs.Rows.Count == 0)
            {
                MessageBox.Show("Dışa aktarılacak log verisi bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dialogResult = MessageBox.Show(
                "PDF Rapor Türünü Seçin:\n\n" +
                "• EVET: Tüm sistem logları listesini toplu tablo olarak aktarır.\n" +
                "• HAYIR: Seçili olan log kaydının detaylı raporunu aktarır.",
                "PDF Dışa Aktarma Seçeneği",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Cancel)
                return;

            List<DataGridViewRow> rowsToExport = new List<DataGridViewRow>();

            if (dialogResult == DialogResult.Yes)
            {
                rowsToExport = dgvLogs.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow).ToList();
            }
            else if (dialogResult == DialogResult.No)
            {
                if (dgvLogs.CurrentRow == null || dgvLogs.CurrentRow.IsNewRow)
                {
                    MessageBox.Show("Lütfen dışa aktarmak istediğiniz log satırını listeden seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                rowsToExport.Add(dgvLogs.CurrentRow);
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF Dosyası (*.pdf)|*.pdf";
                sfd.FileName = $"Sistem_Loglari_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4.Rotate(), 10f, 10f, 10f, 10f);

                        using (FileStream stream = new FileStream(sfd.FileName, FileMode.Create))
                        {
                            iTextSharp.text.pdf.PdfWriter.GetInstance(pdfDoc, stream);
                            pdfDoc.Open();

                            string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                            iTextSharp.text.pdf.BaseFont bf = iTextSharp.text.pdf.BaseFont.CreateFont(fontPath, iTextSharp.text.pdf.BaseFont.IDENTITY_H, iTextSharp.text.pdf.BaseFont.EMBEDDED);
                            iTextSharp.text.Font titleFont = new iTextSharp.text.Font(bf, 14, iTextSharp.text.Font.BOLD);
                            iTextSharp.text.Font headerFont = new iTextSharp.text.Font(bf, 9, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.WHITE);
                            iTextSharp.text.Font cellFont = new iTextSharp.text.Font(bf, 8, iTextSharp.text.Font.NORMAL);

                            string titleText = (dialogResult == DialogResult.Yes)
                                ? "ONTRACK - SİSTEM HAREKET LOGLARI TOPLU RAPORU\n\n"
                                : "ONTRACK - SİSTEM HAREKET LOGU DETAY RAPORU\n\n";

                            iTextSharp.text.Paragraph title = new iTextSharp.text.Paragraph(titleText, titleFont);
                            title.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                            pdfDoc.Add(title);

                            iTextSharp.text.pdf.PdfPTable pdfTable = new iTextSharp.text.pdf.PdfPTable(dgvLogs.Columns.Count);
                            pdfTable.WidthPercentage = 100;

                            foreach (DataGridViewColumn column in dgvLogs.Columns)
                            {
                                iTextSharp.text.pdf.PdfPCell cell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(column.HeaderText, headerFont));
                                cell.BackgroundColor = new iTextSharp.text.BaseColor(30, 41, 59);
                                cell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                                cell.Padding = 5;
                                pdfTable.AddCell(cell);
                            }

                            foreach (DataGridViewRow row in rowsToExport)
                            {
                                foreach (DataGridViewCell cell in row.Cells)
                                {
                                    string cellText = cell.Value != null ? cell.Value.ToString() : "";
                                    iTextSharp.text.pdf.PdfPCell pdfCell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(cellText, cellFont));
                                    pdfCell.Padding = 4;
                                    pdfTable.AddCell(pdfCell);
                                }
                            }

                            pdfDoc.Add(pdfTable);
                            pdfDoc.Close();
                            stream.Close();
                        }

                        MessageBox.Show("Loglar başarıyla PDF dosyasına aktarıldı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"PDF aktarımı sırasında bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}