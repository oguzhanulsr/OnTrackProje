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

            // Çift tetiklemeyi önleyen ve Designer kopmalarına karşı garantili bağlantı
            this.Load -= LoginForm_Load;
            this.Load += LoginForm_Load;

            this.btnLogin.Click -= btnLogin_Click;
            this.btnLogin.Click += btnLogin_Click;

            // Şifre Göster Butonu Tıklama Bağlantısı ve Ön Pana Getirme
            this.btnSifreGoster.Click -= btnSifreGoster_Click;
            this.btnSifreGoster.Click += btnSifreGoster_Click;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Butonu kesin olarak şifre kutusunun en üst katmanına getir
                btnSifreGoster.BringToFront();

                // Kayıtlı "Beni Hatırla" verilerini yükle
                if (Properties.Settings.Default.RememberMe)
                {
                    txtUsername.Text = Properties.Settings.Default.UserName;

                    string savedPassword = Properties.Settings.Default.Password;
                    if (!string.IsNullOrEmpty(savedPassword))
                    {
                        txtPassword.Text = UnprotectData(savedPassword);
                    }

                    chkRememberMe.Checked = true;
                }
                else
                {
                    txtUsername.Text = string.Empty;
                    txtPassword.Text = string.Empty;
                    chkRememberMe.Checked = false;
                }
            }
            catch
            {
                // Ayarlar okunurken hata oluşursa guard
            }
        }

        private void btnSifreGoster_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifrenizi giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 🔹 SecurityQuestion ve FullName alanı sorguda mevcut
                string userQuery = "SELECT UserId, Password, FullName, RoleId, IsActive, SecurityQuestion FROM Users WHERE Username = @User";
                DataTable dtUser = DbHelper.ExecuteQuery(userQuery, new SqlParameter[] { new SqlParameter("@User", username) });

                bool userExists = (dtUser != null && dtUser.Rows.Count > 0);

                if (userExists)
                {
                    DataRow row = dtUser.Rows[0];
                    bool isActive = Convert.ToBoolean(row["IsActive"]);
                    string dbPassword = row["Password"].ToString();
                    int userId = Convert.ToInt32(row["UserId"]);
                    string fullName = row["FullName"]?.ToString() ?? username;

                    if (isActive && dbPassword == password)
                    {
                        // 1️⃣ Oturum Bilgilerini Kaydet
                        UserSession.CurrentUserID = userId;
                        UserSession.CurrentUsername = username;

                        // 🌟 KRİTİK DÜZELTME: Ad Soyad bilgisini oturuma aktarıyoruz!
                        UserSession.CurrentFullName = string.IsNullOrWhiteSpace(fullName) ? username : fullName;

                        UserSession.CurrentRoleID = row["RoleId"] != DBNull.Value ? Convert.ToInt32(row["RoleId"]) : 0;
                        UserSession.CurrentRoleName = (UserSession.CurrentRoleID == 1) ? "Admin" : "Kullanıcı";

                        // 2️⃣ Beni Hatırla Seçimini Ayarlara Kaydet
                        if (chkRememberMe.Checked)
                        {
                            Properties.Settings.Default.RememberMe = true;
                            Properties.Settings.Default.UserName = username;
                            Properties.Settings.Default.Password = ProtectData(password);
                        }
                        else
                        {
                            Properties.Settings.Default.RememberMe = false;
                            Properties.Settings.Default.UserName = string.Empty;
                            Properties.Settings.Default.Password = string.Empty;
                        }

                        Properties.Settings.Default.Save(); // Disk üzerine kaydet

                        // 3️⃣ Log Kaydı
                        Logger.WriteLog(userId, "Giriş Yapıldı", $"{fullName} kullanıcı adıyla sisteme başarıyla giriş yaptı.");

                        // 4️⃣ GÜVENLİK SORUSU KONTROLÜ (İlk giriş kontrolü)
                        string securityQuestion = row["SecurityQuestion"] != DBNull.Value ? row["SecurityQuestion"].ToString() : string.Empty;

                        if (string.IsNullOrEmpty(securityQuestion))
                        {
                            using (SetSecurityQuestionForm setSecForm = new SetSecurityQuestionForm())
                            {
                                DialogResult dr = setSecForm.ShowDialog();

                                // Kullanıcı soruyu kaydetmeden kapatırsa içeri almayı engelle
                                if (dr != DialogResult.OK)
                                {
                                    MessageBox.Show("Sisteme devam edebilmek için güvenlik sorusu belirlemeniz zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }
                        }

                        // 5️⃣ Ana Forma Geçiş
                        MainForm main = new MainForm();
                        main.Show();
                        this.Hide();
                        return;
                    }
                    else
                    {
                        Logger.WriteLog(userId, "Hatalı Giriş", $"'{username}' kullanıcısı için yanlış şifre girildi.");
                    }
                }
                else
                {
                    Logger.WriteLog(1, "Hatalı Giriş", $"Sistemde bulunamayan '{username}' kullanıcı adıyla hatalı giriş denemesi yapıldı.");
                }

                MessageBox.Show("Hatalı kullanıcı adı veya şifre!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                Logger.WriteLog(1, "Sistem Hatası", "Giriş ekranında hata oluştu: " + ex.Message);
                MessageBox.Show("Giriş sırasında sistemsel bir hata oluştu: " + ex.Message, "Sistem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (ForgotPasswordForm forgotForm = new ForgotPasswordForm())
            {
                forgotForm.ShowDialog();
            }
        }
    }
}