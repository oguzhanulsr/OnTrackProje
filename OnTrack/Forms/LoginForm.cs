using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using OnTrack.Helpers;

namespace OnTrack.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.EnableDoubleBuffering();

            // Kapatma butonunu doğrudan forma bağlıyoruz
            Guna.UI2.WinForms.Guna2ControlBox btnClose = new Guna.UI2.WinForms.Guna2ControlBox
            {
                ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.CloseBox,
                Size = new System.Drawing.Size(45, 30),
                Location = new System.Drawing.Point(this.Width - 45, 0),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FillColor = System.Drawing.Color.Transparent,
                IconColor = System.Drawing.Color.FromArgb(100, 116, 139)
            };

            this.Controls.Add(btnClose);
            btnClose.BringToFront();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Kayıtlı "Beni Hatırla" ayarı var mı kontrol et
            if (Properties.Settings.Default.RememberMe)
            {
                txtUsername.Text = Properties.Settings.Default.UserName;
                txtPassword.Text = UnprotectData(Properties.Settings.Default.Password);
                chkRememberMe.Checked = true;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Boş alan kontrolü
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifrenizi giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // SQL Sorgusu
            string query = "SELECT * FROM Users WHERE Username = @User AND Password = @Pass AND IsActive = 1";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@User", username),
                new SqlParameter("@Pass", password)
            };

            DataTable dt = DbHelper.ExecuteQuery(query, parameters);

            if (dt != null && dt.Rows.Count > 0)
            {
                // --- BENİ HATIRLA MANTIĞI ---
                if (chkRememberMe.Checked)
                {
                    Properties.Settings.Default.UserName = username;
                    Properties.Settings.Default.Password = ProtectData(password);
                    Properties.Settings.Default.RememberMe = true;
                }
                else
                {
                    Properties.Settings.Default.UserName = "";
                    Properties.Settings.Default.Password = "";
                    Properties.Settings.Default.RememberMe = false;
                }

                Properties.Settings.Default.Save();

                // --- GİRİŞ BAŞARILI ---
                DataRow userRow = dt.Rows[0];

                int userId = userRow.Table.Columns.Contains("UserId") ? Convert.ToInt32(userRow["UserId"]) : Convert.ToInt32(userRow["ID"]);
                string fullName = userRow.Table.Columns.Contains("FullName") ? userRow["FullName"].ToString() : username;

                int roleId = 0;
                if (userRow.Table.Columns.Contains("RoleId") && userRow["RoleId"] != DBNull.Value)
                    roleId = Convert.ToInt32(userRow["RoleId"]);
                else if (userRow.Table.Columns.Contains("RoleID") && userRow["RoleID"] != DBNull.Value)
                    roleId = Convert.ToInt32(userRow["RoleID"]);

                UserSession.CurrentUserID = userId;
                UserSession.CurrentUsername = username;
                UserSession.CurrentRoleID = roleId;
                UserSession.CurrentRoleName = (roleId == 1) ? "Admin" : "Kullanıcı";

                MessageBox.Show(string.Format("Hoş geldiniz, {0}!", fullName), "Giriş Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                MainForm main = new MainForm();
                main.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı kullanıcı adı veya şifre!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Güvenli Şifreleme (DPAPI) Metotları

        private string ProtectData(string clearText)
        {
            if (string.IsNullOrEmpty(clearText)) return "";
            try
            {
                byte[] clearBytes = Encoding.UTF8.GetBytes(clearText);
                byte[] encryptedBytes = ProtectedData.Protect(clearBytes, null, DataProtectionScope.CurrentUser);
                return Convert.ToBase64String(encryptedBytes);
            }
            catch
            {
                return "";
            }
        }

        private string UnprotectData(string encryptedText)
        {
            if (string.IsNullOrEmpty(encryptedText)) return "";
            try
            {
                byte[] encryptedBytes = Convert.FromBase64String(encryptedText);
                byte[] clearBytes = ProtectedData.Unprotect(encryptedBytes, null, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(clearBytes);
            }
            catch
            {
                return "";
            }
        }

        #endregion
    }
}