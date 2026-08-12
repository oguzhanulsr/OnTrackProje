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
        // Form başlatıldığında bileşenleri yükler ve özelleştirilmiş kapatma butonunu ekler.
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

        // Form ilk açıldığında çalışır; eğer önceden "Beni Hatırla" seçildiyse kayıtlı bilgileri çözer ve kutulara doldurur.
        private void LoginForm_Load(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.RememberMe)
            {
                txtUsername.Text = Properties.Settings.Default.UserName;
                txtPassword.Text = UnprotectData(Properties.Settings.Default.Password);
                chkRememberMe.Checked = true;
            }
        }

        // Giriş butonuna tıklandığında çalışır; kullanıcıyı doğrular, oturum açar ve duruma göre Info/Warning/Error log kaydı oluşturur.
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Giriş alanlarının boş olup olmadığını kontrol eder.
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifrenizi giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 1️⃣ Önce kullanıcı adını sorgula (UserId var mı görelim)
                string userQuery = "SELECT UserId, Password, FullName, RoleId, IsActive FROM Users WHERE Username = @User";
                DataTable dtUser = DbHelper.ExecuteQuery(userQuery, new SqlParameter[] { new SqlParameter("@User", username) });

                bool userExists = (dtUser != null && dtUser.Rows.Count > 0);

                if (userExists)
                {
                    DataRow row = dtUser.Rows[0];
                    bool isActive = Convert.ToBoolean(row["IsActive"]);
                    string dbPassword = row["Password"].ToString();
                    int userId = Convert.ToInt32(row["UserId"]);
                    string fullName = row["FullName"]?.ToString() ?? username;

                    // Şifre ve hesabın aktiflik durumunu kontrol eder.
                    if (isActive && dbPassword == password)
                    {
                        //  BAŞARILI GİRİŞ: Oturum bilgilerini saklar, Info seviyesinde log atar ve ana forma geçer.
                        UserSession.CurrentUserID = userId;
                        UserSession.CurrentUsername = username;
                        UserSession.CurrentRoleID = row["RoleId"] != DBNull.Value ? Convert.ToInt32(row["RoleId"]) : 0;
                        UserSession.CurrentRoleName = (UserSession.CurrentRoleID == 1) ? "Admin" : "Kullanıcı";

                        // Log: INFO
                        Logger.WriteLog(userId, "Giriş Yapıldı", $"{fullName} kullanıcı adıyla sisteme başarıyla giriş yaptı.");

                        MessageBox.Show($"Hoş geldiniz, {fullName}!", "Giriş Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        MainForm main = new MainForm();
                        main.Show();
                        this.Hide();
                        return;
                    }
                    else
                    {
                        //  KULLANICI VAR AMA ŞİFRE YANLIŞ: Kullanıcının gerçek ID'si ile Warning log atar.
                        Logger.WriteLog(userId, "Hatalı Giriş", $"'{username}' kullanıcısı için yanlış şifre girildi.");
                    }
                }
                else
                {
                    //  KULLANICI ADI SİSTEMDE HİÇ YOK: FK hatası almamak için Varsayılan Sistem/Admin ID (1) ile Warning log atar.
                    Logger.WriteLog(1, "Hatalı Giriş", $"Sistemde bulunamayan '{username}' kullanıcı adıyla hatalı giriş denemesi yapıldı.");
                }

                // Hatalı giriş uyarısı
                MessageBox.Show("Hatalı kullanıcı adı veya şifre!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                //  SİSTEM HATASI: Veritabanı veya kod düzeyindeki çökmeleri Error seviyesinde loglar.
                Logger.WriteLog(1, "Sistem Hatası", "Giriş ekranında hata oluştu: " + ex.Message);
                MessageBox.Show("Giriş sırasında sistemsel bir hata oluştu: " + ex.Message, "Sistem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Güvenli Şifreleme (DPAPI) Metotları

        // "Beni Hatırla" seçildiğinde şifreyi Windows DPAPI mimarisiyle güvenli bir şekilde şifreler.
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

        // Şifrelenmiş "Beni Hatırla" şifre verisini çözerek metin haline getirir.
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