using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using OnTrack.Helpers;

namespace OnTrack.Forms
{
    public partial class UsersForm : Form
    {
        private int selectedUserId = 0;

        public UsersForm()
        {
            InitializeComponent();
        }

        private void UsersForm_Load(object sender, EventArgs e)
        {
            LoadRolesCombo();
            LoadUsers();
            ClearForm();
        }

        private void LoadRolesCombo()
        {
            try
            {
                string query = "SELECT RoleId, RoleName FROM Roles ORDER BY RoleName";
                DataTable dt = DbHelper.ExecuteQuery(query);

                cmbRoles.DataSource = dt;
                cmbRoles.DisplayMember = "RoleName";
                cmbRoles.ValueMember = "RoleId";
                cmbRoles.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Roller yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadUsers()
        {
            try
            {
                string query = @"SELECT u.UserId, u.FullName, u.Username, u.Password, u.RoleId, r.RoleName, u.IsActive, u.CreatedDate 
                                FROM Users u 
                                LEFT JOIN Roles r ON u.RoleId = r.RoleId 
                                WHERE 1=1";

                string filterText = txtSearch.Text.Trim();
                if (!string.IsNullOrWhiteSpace(filterText))
                {
                    query += " AND (u.FullName LIKE @Filter OR u.Username LIKE @Filter)";
                }

                query += " ORDER BY u.UserId DESC";

                SqlParameter[] parameters = {
                    new SqlParameter("@Filter", $"%{filterText}%")
                };

                DataTable dt = DbHelper.ExecuteQuery(query, parameters);
                dgvUsers.DataSource = dt;

                if (dgvUsers.Columns.Count > 0)
                {
                    if (dgvUsers.Columns["UserId"] != null) dgvUsers.Columns["UserId"].Visible = false;
                    if (dgvUsers.Columns["Password"] != null) dgvUsers.Columns["Password"].Visible = false;
                    if (dgvUsers.Columns["RoleId"] != null) dgvUsers.Columns["RoleId"].Visible = false;

                    if (dgvUsers.Columns["FullName"] != null) dgvUsers.Columns["FullName"].HeaderText = "Ad Soyad";
                    if (dgvUsers.Columns["Username"] != null) dgvUsers.Columns["Username"].HeaderText = "Kullanıcı Adı";
                    if (dgvUsers.Columns["RoleName"] != null) dgvUsers.Columns["RoleName"].HeaderText = "Rolü";
                    if (dgvUsers.Columns["IsActive"] != null) dgvUsers.Columns["IsActive"].HeaderText = "Aktif Mi?";
                    if (dgvUsers.Columns["CreatedDate"] != null)
                    {
                        dgvUsers.Columns["CreatedDate"].HeaderText = "Kayıt Tarihi";
                        dgvUsers.Columns["CreatedDate"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                    }

                    dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcılar yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Lütfen Ad Soyad, Kullanıcı Adı ve Şifre alanlarını doldurunuz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbRoles.SelectedValue == null)
            {
                MessageBox.Show("Lütfen kullanıcı için bir rol seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                SqlParameter[] checkParams = { new SqlParameter("@Username", txtUsername.Text.Trim()) };
                DataTable checkDt = DbHelper.ExecuteQuery(checkQuery, checkParams);

                if (checkDt.Rows.Count > 0 && Convert.ToInt32(checkDt.Rows[0][0]) > 0)
                {
                    MessageBox.Show("Bu kullanıcı adı zaten kullanılıyor!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsername.Focus();
                    return;
                }

                int selectedRoleId = Convert.ToInt32(cmbRoles.SelectedValue);

                string query = @"INSERT INTO Users (FullName, Username, Password, RoleId, IsActive, CreatedDate) 
                                VALUES (@FullName, @Username, @Password, @RoleId, @IsActive, GETDATE());
                                SELECT SCOPE_IDENTITY();";

                SqlParameter[] parameters = {
                    new SqlParameter("@FullName", txtFullName.Text.Trim()),
                    new SqlParameter("@Username", txtUsername.Text.Trim()),
                    new SqlParameter("@Password", txtPassword.Text.Trim()),
                    new SqlParameter("@RoleId", selectedRoleId),
                    new SqlParameter("@IsActive", chkIsActive.Checked)
                };

                DataTable dtResult = DbHelper.ExecuteQuery(query, parameters);

                if (dtResult.Rows.Count > 0)
                {
                    int newUserId = Convert.ToInt32(dtResult.Rows[0][0]);

                    // Eğer seçilen rol Admin ise (RoleId == 1), Bütün Modülleri True Yap
                    if (selectedRoleId == 1)
                    {
                        GrantAllPermissionsToUser(newUserId);
                    }

                    // 🟢 LOG EKLENDİ: Kullanıcı Ekleme
                    Logger.WriteLog(UserSession.CurrentUserID, "Kullanıcı Ekleme", $"'{txtUsername.Text.Trim()}' kullanıcı adlı yeni hesap oluşturuldu. (ID: {newUserId})");

                    MessageBox.Show("Kullanıcı başarıyla oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcı eklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0)
            {
                MessageBox.Show("Lütfen güncellenecek kullanıcıyı listeden seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Ad Soyad ve Kullanıcı Adı alanları boş bırakılamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int selectedRoleId = Convert.ToInt32(cmbRoles.SelectedValue);

                string query = @"UPDATE Users 
                        SET FullName = @FullName, Username = @Username, Password = @Password, RoleId = @RoleId, IsActive = @IsActive 
                        WHERE UserId = @UserId";

                SqlParameter[] parameters = {
                    new SqlParameter("@FullName", txtFullName.Text.Trim()),
                    new SqlParameter("@Username", txtUsername.Text.Trim()),
                    new SqlParameter("@Password", txtPassword.Text.Trim()),
                    new SqlParameter("@RoleId", selectedRoleId),
                    new SqlParameter("@IsActive", chkIsActive.Checked),
                    new SqlParameter("@UserId", selectedUserId)
                };

                int rows = DbHelper.ExecuteNonQuery(query, parameters);
                if (rows > 0)
                {
                    // 1. Eğer kullanıcı Admin yapıldıysa (RoleId == 1), Bütün İzinlerini True Yap
                    if (selectedRoleId == 1)
                    {
                        GrantAllPermissionsToUser(selectedUserId);
                    }
                    // 2. Eğer kullanıcı Normal Kullanıcı yapıldıysa, Admin yetkilerini temizle ve standart yetkileri tanımla
                    else
                    {
                        SetDefaultPermissionsForUser(selectedUserId);
                    }

                    // 🟢 LOG EKLENDİ: Kullanıcı Güncelleme
                    Logger.WriteLog(UserSession.CurrentUserID, "Kullanıcı Güncelleme", $"ID'si {selectedUserId} olan kullanıcı bilgileri ve yetkileri güncellendi. (Kullanıcı Adı: {txtUsername.Text.Trim()})");

                    MessageBox.Show("Kullanıcı bilgileri ve yetkileri başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GrantAllPermissionsToUser(int userId)
        {
            try
            {
                // 1. Önce eski izin kayıtlarını temizle
                string deleteQuery = "DELETE FROM UserPermissions WHERE UserId = @UserId";
                SqlParameter[] delParams = { new SqlParameter("@UserId", userId) };
                DbHelper.ExecuteNonQuery(deleteQuery, delParams);

                // 2. Tüm modülleri Tam Yetki (True/1) olarak yeniden ekle
                string[] modules = new string[] { "Kullanıcı Yönetimi", "Rol Yönetimi", "Geri Bildirim Yönetimi", "Notlar", "Hatırlatmalar" };

                foreach (string module in modules)
                {
                    string insertQuery = @"INSERT INTO UserPermissions (UserId, ModuleName, CanAccess, CanEdit, CanDelete) 
                                           VALUES (@UserId, @ModuleName, 1, 1, 1)";
                    SqlParameter[] insertParams = {
                        new SqlParameter("@UserId", userId),
                        new SqlParameter("@ModuleName", module)
                    };
                    DbHelper.ExecuteNonQuery(insertQuery, insertParams);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("İzinler güncellenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetDefaultPermissionsForUser(int userId)
        {
            try
            {
                // 1. Kullanıcının eski izin kayıtlarını temizle
                string deleteQuery = "DELETE FROM UserPermissions WHERE UserId = @UserId";
                SqlParameter[] delParams = { new SqlParameter("@UserId", userId) };
                DbHelper.ExecuteNonQuery(deleteQuery, delParams);

                // 2. Standart Kullanıcı için varsayılan modül izinleri tanımı
                // Admin modülleri (Kullanıcı Yönetimi, Rol Yönetimi) 'CanAccess = 0' yapılır.
                var defaultPermissions = new (string ModuleName, int CanAccess)[]
                {
                    ("Kullanıcı Yönetimi", 0),
                    ("Rol Yönetimi", 0),
                    ("Geri Bildirim Yönetimi", 1),
                    ("Notlar", 1),
                    ("Hatırlatmalar", 1)
                };

                foreach (var perm in defaultPermissions)
                {
                    string insertQuery = @"INSERT INTO UserPermissions (UserId, ModuleName, CanAccess, CanEdit, CanDelete) 
                                   VALUES (@UserId, @ModuleName, @CanAccess, @CanAccess, @CanAccess)";

                    SqlParameter[] insertParams = {
                        new SqlParameter("@UserId", userId),
                        new SqlParameter("@ModuleName", perm.ModuleName),
                        new SqlParameter("@CanAccess", perm.CanAccess)
                    };
                    DbHelper.ExecuteNonQuery(insertQuery, insertParams);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcı varsayılan izinleri güncellenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0)
            {
                MessageBox.Show("Lütfen silinecek bir kullanıcı seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dr = MessageBox.Show("Bu kullanıcıyı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                try
                {
                    // Önce ilişkili izin kayıtlarını siliyoruz
                    string delPerms = "DELETE FROM UserPermissions WHERE UserId = @UserId";
                    DbHelper.ExecuteNonQuery(delPerms, new SqlParameter[] { new SqlParameter("@UserId", selectedUserId) });

                    string query = "DELETE FROM Users WHERE UserId = @UserId";
                    SqlParameter[] parameters = { new SqlParameter("@UserId", selectedUserId) };

                    DbHelper.ExecuteNonQuery(query, parameters);

                    // 🟢 LOG EKLENDİ: Kullanıcı Silme
                    Logger.WriteLog(UserSession.CurrentUserID, "Kullanıcı Silme", $"ID'si {selectedUserId} olan kullanıcı ve tüm bağlı izin kayıtları silindi.");

                    MessageBox.Show("Kullanıcı silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme işlemi başarısız: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUsers.Rows[e.RowIndex];

                if (row.Cells["UserId"].Value != DBNull.Value)
                {
                    selectedUserId = Convert.ToInt32(row.Cells["UserId"].Value);
                    txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
                    txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? "";
                    txtPassword.Text = row.Cells["Password"].Value?.ToString() ?? "";

                    if (row.Cells["RoleId"].Value != DBNull.Value)
                    {
                        cmbRoles.SelectedValue = Convert.ToInt32(row.Cells["RoleId"].Value);
                    }

                    chkIsActive.Checked = row.Cells["IsActive"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["IsActive"].Value);
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void ClearForm()
        {
            selectedUserId = 0;
            txtFullName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            chkIsActive.Checked = true;
            if (cmbRoles.Items.Count > 0) cmbRoles.SelectedIndex = 0;
        }

        #region EXPORT (EXCEL & PDF) İŞLEMLERİ

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportToExcel(dgvUsers, "Kullanici_Listesi");
        }

        private void btnExportPdf_Click(object sender, EventArgs e)
        {
            ExportToPdf(dgvUsers, "Kullanici_Listesi");
        }

        private void ExportToExcel(DataGridView dgv, string fileName)
        {
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("Aktarılacak kullanıcı bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //  EVET = Tüm Liste, HAYIR = Seçili Kayıt
            bool onlySelected = false;
            if (dgv.SelectedRows.Count > 0 && dgv.SelectedRows.Count < dgv.Rows.Count)
            {
                DialogResult result = MessageBox.Show(
                    "Excel Rapor Türünü Seçin:\n\n" +
                    "• EVET: Tüm kullanıcı listesini toplu tablo olarak aktarır.\n" +
                    "• HAYIR: Seçili olan kullanıcının detaylı raporunu aktarır.\n",
                    "Excel Dışa Aktarma Seçeneği",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Cancel) return;
                if (result == DialogResult.No) onlySelected = true; // HAYIR seçilirse sadece seçiliyi aktar
            }

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Çalışma Kitabı|*.xlsx", FileName = fileName + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (XLWorkbook workbook = new XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("Kullanıcılar");

                            // Başlıklar
                            int colIndex = 1;
                            for (int i = 0; i < dgv.Columns.Count; i++)
                            {
                                if (dgv.Columns[i].Visible)
                                {
                                    var cell = worksheet.Cell(1, colIndex);
                                    cell.Value = dgv.Columns[i].HeaderText;
                                    cell.Style.Font.Bold = true;
                                    cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1E293B"); // Koyu Lacivert
                                    cell.Style.Font.FontColor = XLColor.White;
                                    colIndex++;
                                }
                            }

                            // Aktarılacak Satırları Belirleme
                            List<DataGridViewRow> rowsToExport = new List<DataGridViewRow>();
                            if (onlySelected)
                            {
                                foreach (DataGridViewRow row in dgv.SelectedRows)
                                    rowsToExport.Add(row);

                                rowsToExport.Reverse(); // Seçim sırasını düzeltme
                            }
                            else
                            {
                                foreach (DataGridViewRow row in dgv.Rows)
                                    rowsToExport.Add(row);
                            }

                            // Verileri Yazma
                            int rowIndex = 2;
                            foreach (var row in rowsToExport)
                            {
                                colIndex = 1;
                                for (int j = 0; j < dgv.Columns.Count; j++)
                                {
                                    if (dgv.Columns[j].Visible)
                                    {
                                        worksheet.Cell(rowIndex, colIndex).Value = row.Cells[j].Value?.ToString() ?? "";
                                        colIndex++;
                                    }
                                }
                                rowIndex++;
                            }

                            worksheet.Columns().AdjustToContents();
                            workbook.SaveAs(sfd.FileName);
                        }

                        MessageBox.Show("Kullanıcı listesi Excel dosyası olarak başarıyla oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Excel'e aktarılırken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ExportToPdf(DataGridView dgv, string fileName)
        {
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("Aktarılacak kullanıcı bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // EVET = Tüm Liste, HAYIR = Seçili Kayıt
            bool onlySelected = false;
            if (dgv.SelectedRows.Count > 0 && dgv.SelectedRows.Count < dgv.Rows.Count)
            {
                DialogResult result = MessageBox.Show(
                    "PDF Rapor Türünü Seçin:\n\n" +
                    "• EVET: Tüm kullanıcı listesini toplu tablo olarak aktarır.\n" +
                    "• HAYIR: Seçili olan kullanıcının detaylı raporunu aktarır.\n",
                    "PDF Dışa Aktarma Seçeneği",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Cancel) return;
                if (result == DialogResult.No) onlySelected = true; // HAYIR seçilirse sadece seçiliyi aktar
            }

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "PDF Dosyası|*.pdf", FileName = fileName + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        int visibleColumnCount = 0;
                        foreach (DataGridViewColumn col in dgv.Columns)
                            if (col.Visible) visibleColumnCount++;

                        PdfPTable pdfTable = new PdfPTable(visibleColumnCount);
                        pdfTable.WidthPercentage = 100;

                        string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                        BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                        iTextSharp.text.Font fontTitle = new iTextSharp.text.Font(bf, 10, iTextSharp.text.Font.BOLD, BaseColor.WHITE);
                        iTextSharp.text.Font fontData = new iTextSharp.text.Font(bf, 9, iTextSharp.text.Font.NORMAL);

                        // Başlıklar
                        foreach (DataGridViewColumn column in dgv.Columns)
                        {
                            if (column.Visible)
                            {
                                PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText, fontTitle));
                                cell.BackgroundColor = new BaseColor(30, 41, 59);
                                cell.Padding = 5;
                                pdfTable.AddCell(cell);
                            }
                        }

                        // Aktarılacak Satırları Belirleme
                        List<DataGridViewRow> rowsToExport = new List<DataGridViewRow>();
                        if (onlySelected)
                        {
                            foreach (DataGridViewRow row in dgv.SelectedRows)
                                rowsToExport.Add(row);

                            rowsToExport.Reverse();
                        }
                        else
                        {
                            foreach (DataGridViewRow row in dgv.Rows)
                                rowsToExport.Add(row);
                        }

                        // Verileri Yazma
                        foreach (var row in rowsToExport)
                        {
                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                if (dgv.Columns[cell.ColumnIndex].Visible)
                                {
                                    PdfPCell dataCell = new PdfPCell(new Phrase(cell.Value?.ToString() ?? "", fontData));
                                    dataCell.Padding = 4;
                                    pdfTable.AddCell(dataCell);
                                }
                            }
                        }

                        using (FileStream stream = new FileStream(sfd.FileName, FileMode.Create))
                        {
                            Document pdfDoc = new Document(PageSize.A4.Rotate(), 10f, 10f, 10f, 0f);
                            PdfWriter.GetInstance(pdfDoc, stream);
                            pdfDoc.Open();
                            pdfDoc.Add(pdfTable);
                            pdfDoc.Close();
                            stream.Close();
                        }

                        MessageBox.Show("Kullanıcı listesi PDF dosyası olarak başarıyla oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("PDF'e aktarılırken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        #endregion
    }
}