using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using OnTrack.Helpers;

namespace OnTrack.Forms
{
    public partial class ChangePasswordForm : Form
    {
        // Çift tetiklenmeyi engellemek için kontrol bayrağı
        private bool isUpdating = false;

        public ChangePasswordForm()
        {
            InitializeComponent();

            // Çift event aboneliğini önlemek için önce çıkarıp sonra ekliyoruz
            this.btnUpdatePassword.Click -= this.btnUpdatePassword_Click;
            this.btnUpdatePassword.Click += this.btnUpdatePassword_Click;
        }

        private void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            // Eğer işlem zaten başlatıldıysa ikinci tetiklenmeyi anında kes!
            if (isUpdating) return;

            string currentPassword = txtCurrentPassword.Text.Trim();
            string newPassword = txtNewPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();

            // 1. Boş Alan Kontrolü
            if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Yeni Şifre Tekrar Kontrolü
            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Yeni şifreler birbiriyle uyuşmuyor!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. Yeni Şifre Eski Şifreyle Aynı Olamaz
            if (currentPassword == newPassword)
            {
                MessageBox.Show("Yeni şifreniz mevcut şifrenizle aynı olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                isUpdating = true; // İşlemi kilitliyoruz (ikinci tık veya event çalışmasın)

                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    // Mevcut Şifreyi Kontrol Et
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE UserID = @UserId AND Password = @CurrentPassword";

                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@UserId", UserSession.CurrentUserID);
                        checkCmd.Parameters.AddWithValue("@CurrentPassword", currentPassword);

                        int userCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (userCount == 0)
                        {
                            MessageBox.Show("Mevcut şifrenizi yanlış girdiniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            isUpdating = false; // Hata durumunda kilidi aç
                            return;
                        }
                    }

                    // Şifreyi Güncelle
                    string updateQuery = "UPDATE Users SET Password = @NewPassword WHERE UserID = @UserId";
                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@UserId", UserSession.CurrentUserID);
                        updateCmd.Parameters.AddWithValue("@NewPassword", newPassword);

                        int rowsAffected = updateCmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            // 🟢 LOG EKLENDİ: Şifre Değiştirme
                            Logger.WriteLog(UserSession.CurrentUserID, "Şifre Değiştirme", "Kullanıcı hesabının şifresini başarıyla değiştirdi.");

                            MessageBox.Show("Şifreniz başarıyla değiştirildi! Güvenlik nedeniyle oturumunuz kapatılıyor. Lütfen yeni şifrenizle tekrar giriş yapınız.",
                                            "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // 1. Önce Session Temizliği Yapıyoruz
                            UserSession.CurrentUserID = 0;

                            // 2. Giriş Ekranını Açıyoruz
                            LoginForm loginForm = new LoginForm();
                            loginForm.Show();

                            // 3. Ana Formu Gizliyoruz/Kapatıyoruz
                            Form mainForm = Application.OpenForms["MainForm"];
                            if (mainForm != null)
                            {
                                mainForm.Hide();
                            }
                        }
                        else
                        {
                            MessageBox.Show("Şifre güncellenirken bir hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            isUpdating = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("SQL Hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isUpdating = false;
            }
        }

        private void ChangePasswordForm_Load(object sender, EventArgs e)
        {

        }
    }
}