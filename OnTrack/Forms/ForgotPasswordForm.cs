using OnTrack.Helpers;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OnTrack.Forms
{
    public partial class ForgotPasswordForm : Form
    {
        private int currentUserId = 0;
        private string actualAnswer = string.Empty;

        public ForgotPasswordForm()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Başlangıç Durumu (Adım 1)
            SetStep(1);
        }

        private void SetStep(int step)
        {
            if (step == 1)
            {
                pnlQuestionArea.Visible = false;
                pnlPasswordArea.Visible = false;
                this.Height = 170;
            }
            else if (step == 2)
            {
                pnlQuestionArea.Visible = true;
                pnlPasswordArea.Visible = false;
                this.Height = 290;
            }
            else if (step == 3)
            {
                pnlQuestionArea.Visible = true;
                pnlPasswordArea.Visible = true;
                txtAnswer.Enabled = false;
                btnVerifyAnswer.Enabled = false;
                this.Height = 460;
            }
        }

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
                // DbHelper üzerinden .env destekli sorgu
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
                        MessageBox.Show("Bu hesaba ait tanımlı bir güvenlik sorusu bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    lblQuestion.Text = question;
                    txtUsername.Enabled = false;
                    btnFindUser.Enabled = false;

                    // Adım 2'ye geçiş yap
                    SetStep(2);
                    txtAnswer.Focus();
                }
                else
                {
                    MessageBox.Show("Kullanıcı bulunamadı veya hesabınız pasif durumda.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Soru getirilirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVerifyAnswer_Click(object sender, EventArgs e)
        {
            string userAnswer = txtAnswer.Text.Trim();

            if (string.IsNullOrEmpty(userAnswer))
            {
                MessageBox.Show("Lütfen güvenlik sorusunun cevabını giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!userAnswer.Equals(actualAnswer, StringComparison.Ordinal))
            {
                Logger.WriteLog(currentUserId, "Hatalı Şifre Sıfırlama", "Güvenlik sorusuna yanlış cevap verildi.");
                MessageBox.Show("Güvenlik sorusunun cevabı yanlış!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Adım 3'e geçiş yap (Cevap Doğru)
            SetStep(3);
            txtNewPassword.Focus();
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            string newPassword = txtNewPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();

            if (string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("Lütfen yeni şifre alanlarını doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPassword.Length < 6)
            {
                MessageBox.Show("Şifreniz en az 6 karakter olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Girilen yeni şifreler birbiriyle eşleşmiyor!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string updateQuery = "UPDATE Users SET Password = @Pass WHERE UserId = @Id";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@Pass", newPassword),
                    new SqlParameter("@Id", currentUserId)
                };

                DbHelper.ExecuteNonQuery(updateQuery, parameters);

                Logger.WriteLog(currentUserId, "Şifre Sıfırlandı", "Güvenlik sorusu doğrulanarak şifre başarıyla güncellendi.");
                MessageBox.Show("Şifreniz başarıyla güncellendi! Yeni şifrenizle giriş yapabilirsiniz.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Şifre güncellenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}