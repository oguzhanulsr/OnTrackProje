using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OnTrackDB
{
    public partial class PermissionsForm : Form
    {
        private string connectionString = @"Server=DESKTOP-4E1PEIC\SQLEXPRESS;Database=OnTrackDB;Trusted_Connection=True;";
        private bool isLoading = false;

        public PermissionsForm()
        {
            InitializeComponent();
            LoadUsersToComboBox();
        }

        private void PermissionsForm_Load(object sender, EventArgs e)
        {
            if (cmbUsers.DataSource == null)
            {
                LoadUsersToComboBox();
            }
        }

        // 1. KULLANICILARI COMBOBOX'A YÜKLE
        private void LoadUsersToComboBox()
        {
            isLoading = true;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = @"SELECT UserId, RoleId,
                                     CASE 
                                        WHEN FullName IS NOT NULL AND FullName <> '' THEN FullName + ' (' + Username + ')'
                                        ELSE Username 
                                     END AS DisplayName 
                                     FROM Users";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Users tablosunda kayıt bulunamadı!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        isLoading = false;
                        return;
                    }

                    cmbUsers.DataSource = null;
                    cmbUsers.DisplayMember = "DisplayName";
                    cmbUsers.ValueMember = "UserId";
                    cmbUsers.DataSource = dt;

                    cmbUsers.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kullanıcılar çekilirken hata oluştu:\n" + ex.Message, "SQL Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            isLoading = false;
        }

        // 2. KULLANICI SEÇİLDİĞİNDE YETKİLERİ OKU
        private void cmbUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading || cmbUsers.SelectedIndex == -1 || cmbUsers.SelectedValue == null)
            {
                ClearCheckBoxes();
                return;
            }

            if (int.TryParse(cmbUsers.SelectedValue.ToString(), out int selectedUserID))
            {
                GetPermissionsByUserID(selectedUserID);
            }
        }

        private void GetPermissionsByUserID(int userID)
        {
            ClearCheckBoxes();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Kullanıcının Rolünü kontrol edelim
                    string roleQuery = "SELECT RoleId FROM Users WHERE UserId = @UserId";
                    SqlCommand roleCmd = new SqlCommand(roleQuery, conn);
                    roleCmd.Parameters.AddWithValue("@UserId", userID);
                    object roleResult = roleCmd.ExecuteScalar();

                    int roleId = roleResult != DBNull.Value && roleResult != null ? Convert.ToInt32(roleResult) : 0;

                    // Eğer kullanıcı Admin ise (RoleId == 1) hepsini otomatik True yap
                    if (roleId == 1)
                    {
                        chkUserManagement.Checked = true;
                        chkRoleManagement.Checked = true;
                        chkFeedbackManagement.Checked = true;
                        chkNotes.Checked = true;
                        chkReminders.Checked = true;
                        return;
                    }

                    // Admin değilse veritabanındaki özel izinleri oku
                    string query = "SELECT ModuleName, CanAccess FROM UserPermissions WHERE UserId = @UserId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@UserId", userID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string moduleName = reader["ModuleName"].ToString();
                            bool canAccess = Convert.ToBoolean(reader["CanAccess"]);

                            if (moduleName == "Kullanıcı Yönetimi") chkUserManagement.Checked = canAccess;
                            else if (moduleName == "Rol Yönetimi") chkRoleManagement.Checked = canAccess;
                            else if (moduleName == "Geri Bildirim Yönetimi") chkFeedbackManagement.Checked = canAccess;
                            else if (moduleName == "Notlar") chkNotes.Checked = canAccess;
                            else if (moduleName == "Hatırlatmalar") chkReminders.Checked = canAccess;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Yetkiler okunurken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 3. YETKİLERİ KAYDET BUTONU
        private void btnSavePermissions_Click(object sender, EventArgs e)
        {
            if (cmbUsers.SelectedIndex == -1 || cmbUsers.SelectedValue == null || !int.TryParse(cmbUsers.SelectedValue.ToString(), out int selectedUserID))
            {
                MessageBox.Show("Lütfen bir kullanıcı seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // 1. Eski yetkileri sil
                    string deleteQuery = "DELETE FROM UserPermissions WHERE UserId = @UserId";
                    SqlCommand delCmd = new SqlCommand(deleteQuery, conn);
                    delCmd.Parameters.AddWithValue("@UserId", selectedUserID);
                    delCmd.ExecuteNonQuery();

                    // 2. Yeni yetkileri kaydet
                    SaveSinglePermission(conn, selectedUserID, "Kullanıcı Yönetimi", chkUserManagement.Checked);
                    SaveSinglePermission(conn, selectedUserID, "Rol Yönetimi", chkRoleManagement.Checked);
                    SaveSinglePermission(conn, selectedUserID, "Geri Bildirim Yönetimi", chkFeedbackManagement.Checked);
                    SaveSinglePermission(conn, selectedUserID, "Notlar", chkNotes.Checked);
                    SaveSinglePermission(conn, selectedUserID, "Hatırlatmalar", chkReminders.Checked);

                    // 3. Kullanıcıya Adminlik yetkileri verildiğinde RoleID güncellenir (1: Admin, 2: Kullanıcı)
                    bool isFullAdmin = chkUserManagement.Checked && chkRoleManagement.Checked;

                    string updateRoleQuery = "UPDATE Users SET RoleId = @RoleId WHERE UserId = @UserId";
                    SqlCommand roleCmd = new SqlCommand(updateRoleQuery, conn);
                    roleCmd.Parameters.AddWithValue("@RoleId", isFullAdmin ? 1 : 2);
                    roleCmd.Parameters.AddWithValue("@UserId", selectedUserID);
                    roleCmd.ExecuteNonQuery();

                    MessageBox.Show("Yetkiler ve rol başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaveSinglePermission(SqlConnection conn, int userId, string moduleName, bool canAccess)
        {
            string insertQuery = @"INSERT INTO UserPermissions (UserId, ModuleName, CanAccess, CanEdit, CanDelete) 
                                   VALUES (@UserId, @ModuleName, @CanAccess, @CanEdit, @CanDelete)";
            SqlCommand cmd = new SqlCommand(insertQuery, conn);
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@ModuleName", moduleName);
            cmd.Parameters.AddWithValue("@CanAccess", canAccess);
            cmd.Parameters.AddWithValue("@CanEdit", canAccess);
            cmd.Parameters.AddWithValue("@CanDelete", canAccess);
            cmd.ExecuteNonQuery();
        }

        // 4. TEMİZLE BUTONU & YARDIMCI METOTLAR
        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbUsers.SelectedIndex = -1;
            ClearCheckBoxes();
        }

        private void ClearCheckBoxes()
        {
            chkUserManagement.Checked = false;
            chkRoleManagement.Checked = false;
            chkFeedbackManagement.Checked = false;
            chkNotes.Checked = false;
            chkReminders.Checked = false;
        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}