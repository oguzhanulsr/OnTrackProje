using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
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

       
    }
}