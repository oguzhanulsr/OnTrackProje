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

            // Kapatma butonunu doğrudan forma bağlıyoruz
            Guna.UI2.WinForms.Guna2ControlBox btnClose = new Guna.UI2.WinForms.Guna2ControlBox();
            btnClose.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.CloseBox;

            // Konum ve Boyut Ayarları
            btnClose.Size = new System.Drawing.Size(45, 30);
            btnClose.Location = new System.Drawing.Point(this.Width - 45, 0); // En sağ üst köşe
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;           // Sağ üst köşeye sabitle

            // Görsel Ayarlar
            btnClose.FillColor = System.Drawing.Color.Transparent; // Şeffaf arka plan
            btnClose.IconColor = System.Drawing.Color.Black;       // Siyah çarpı

            // Doğrudan Forma (this) Ekle
            this.Controls.Add(btnClose);
            btnClose.BringToFront(); // Diğer elemanların üstünde dursun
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

            if (dt.Rows.Count > 0)
            {
                // --- BENİ HATIRLA MANTIĞI ---
                if (chkRememberMe.Checked)
                {
                    Properties.Settings.Default.UserName = username;
                    Properties.Settings.Default.Password = ProtectData(password); // Şifreyi şifreleyerek sakla
                    Properties.Settings.Default.RememberMe = true;
                }
                else
                {
                    Properties.Settings.Default.UserName = "";
                    Properties.Settings.Default.Password = "";
                    Properties.Settings.Default.RememberMe = false;
                }

                // Ayarları bilgisayara kaydet
                Properties.Settings.Default.Save();

                // --- GİRİŞ BAŞARILI ---
                DataRow userRow = dt.Rows[0];

                int userId = Convert.ToInt32(userRow["UserId"]);
                string fullName = userRow["FullName"].ToString();
                int roleId = Convert.ToInt32(userRow["RoleId"]);

                // 🌟 EKLENEN KISIM: Giriş yapan kullanıcının bilgilerini Oturuma (Session) Kaydediyoruz!
                UserSession.CurrentUserID = userId;
                UserSession.CurrentUsername = username;

                MessageBox.Show($"Hoş geldiniz, {fullName}!", "Giriş Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Ana Formu Aç ve Giriş Ekranını Gizle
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

        // Şifreyi Windows DPAPI ile güvenli şekilde şifreler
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

        // Şifrelenmiş veriyi güvenli şekilde çözer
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