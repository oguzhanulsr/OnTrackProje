using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using OnTrack.Helpers;

namespace OnTrack.Forms
{
    public partial class ForgotPasswordForm : Form
    {
        private int currentUserId = 0;
        private string actualAnswer = string.Empty;

        public ForgotPasswordForm()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        // 1️⃣ Kullanıcı Adına Göre Güvenlik Sorusunu Getir
        private void btnFindUser_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Lütfen kullanıcı adınızı giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = "SELECT UserId, SecurityQuestion, SecurityAnswer FROM Users WHERE Username = @User AND IsActive = 1";
                DataTable dt = DbHelper.ExecuteQuery(query, new SqlParameter[] { new SqlParameter("@User", username) });

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    currentUserId = Convert.ToInt32(row["UserId"]);
                    string question = row["SecurityQuestion"]?.ToString();
                    actualAnswer = row["SecurityAnswer"]?.ToString();

                    if (string.IsNullOrEmpty(question) || string.IsNullOrEmpty(actualAnswer))
                    {
                        MessageBox.Show("Bu hesaba ait tanımlı bir güvenlik sorusu bulunamadı. Lütfen yönetici ile iletişime geçiniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Soru bulundu, ilgili alanları görünür yap
                    lblQuestion.Text = "Soru: " + question;
                    pnlResetArea.Enabled = true; // Şifre yenileme panelini aktif et
                    txtUsername.Enabled = false; // Kullanıcı adını kitle
                    btnFindUser.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Kullanıcı bulunamadı veya hesabınız pasif durumda.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Soru getirilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 2️⃣ Güvenlik Cevabını Doğrula ve Şifreyi Güncelle
        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            string userAnswer = txtAnswer.Text.Trim();
            string newPassword = txtNewPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();

            if (string.IsNullOrEmpty(userAnswer) || string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Yeni şifreler birbiriyle uyuşmuyor!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Güvenlik cevabı kontrolü (Büyük/küçük harf duyarsız)
            if (!userAnswer.Equals(actualAnswer, StringComparison.OrdinalIgnoreCase))
            {
                Logger.WriteLog(currentUserId, "Hatalı Şifre Sıfırlama", "Güvenlik sorusuna yanlış cevap verildi.");
                MessageBox.Show("Güvenlik sorusunun cevabı yanlış!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Şifreyi Güncelle
            try
            {
                string updateQuery = "UPDATE Users SET Password = @Pass WHERE UserId = @Id";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@Pass", newPassword),
                    new SqlParameter("@Id", currentUserId)
                };

                DbHelper.ExecuteNonQuery(updateQuery, parameters);

                Logger.WriteLog(currentUserId, "Şifre Sıfırlandı", "Güvenlik sorusu doğrulanarak şifre başarıyla değiştirildi.");
                MessageBox.Show("Şifreniz başarıyla güncellendi! Yeni şifrenizle giriş yapabilirsiniz.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Şifre güncellenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}