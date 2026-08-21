using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using OnTrack.Helpers;

namespace OnTrack.Forms
{
    public partial class SetSecurityQuestionForm : Form
    {
        public SetSecurityQuestionForm()
        {
            InitializeComponent();
        }

        private void SetSecurityQuestionForm_Load(object sender, EventArgs e)
        {
            // Sorular Designer (Items koleksiyonu) üzerinden geldiği için 
            // kod tarafında tekrar ekleme yapmayıp sadece varsayılan seçimi yapıyoruz.
            if (cmbQuestions.Items.Count > 0)
            {
                cmbQuestions.SelectedIndex = 0; // Varsayılan ilk soruyu seçer
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string selectedQuestion = cmbQuestions.SelectedItem?.ToString();
            string answer = txtAnswer.Text.Trim();

            if (string.IsNullOrEmpty(selectedQuestion) || string.IsNullOrEmpty(answer))
            {
                MessageBox.Show("Lütfen güvenlik sorusunu seçip cevabınızı yazınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string updateQuery = "UPDATE Users SET SecurityQuestion = @Question, SecurityAnswer = @Answer WHERE UserId = @UserId";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@Question", selectedQuestion),
                    new SqlParameter("@Answer", answer),
                    new SqlParameter("@UserId", UserSession.CurrentUserID)
                };

                int affectedRows = DbHelper.ExecuteNonQuery(updateQuery, parameters);

                if (affectedRows > 0)
                {
                    Logger.WriteLog(UserSession.CurrentUserID, "Güvenlik Soru Kaydı", "Kullanıcı ilk girişte güvenlik sorusunu başarıyla belirledi.");
                    MessageBox.Show("Güvenlik sorunuz başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Güvenlik sorusu kaydedilemedi. Kullanıcı oturum bilgisi doğrulanamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kaydetme sırasında bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}