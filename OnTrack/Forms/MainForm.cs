using OnTrackDB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OnTrack.Forms
{
    public partial class MainForm : Form
    {
        private string connectionString = @"Server=DESKTOP-4E1PEIC\SQLEXPRESS;Database=OnTrackDB;Trusted_Connection=True;";

        public MainForm()
        {
            InitializeComponent();

            btnDashboard.Checked = true;

            // Kapatma butonunu oluşturup ekliyoruz
            Guna.UI2.WinForms.Guna2ControlBox btnClose = new Guna.UI2.WinForms.Guna2ControlBox();
            btnClose.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.CloseBox;
            btnClose.Dock = DockStyle.Right;

            guna2Panel2.Controls.Add(btnClose);

            this.WindowState = FormWindowState.Maximized;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // 1. Giriş yapan kullanıcının dinamik yetkilerini veritabanından çek ve menüyü ayarla
            ApplyUserPermissions();

            // 2. İlk açılışta Dashboard'ı yükle
            LoadFormIntoPanel(new DashboardForm());
        }

        /// <summary>
        /// Giriş yapan kullanıcının veritabanındaki izinlerine (UserPermissions) göre 
        /// sol menü butonlarını gösterir/gizler ve hizalar.
        /// </summary>
        private void ApplyUserPermissions()
        {
            // 1. Admin Kontrolü (UserId == 1 VEYA RoleID == 1 ise BÜTÜN MENÜLER AÇIK)
            if (UserSession.CurrentUserID == 1 || UserSession.CurrentRoleID == 1)
            {
                btnUsers.Visible = true;
                btnPermissions.Visible = true;
                btnFeedbacks.Visible = true;
                btnNotes.Visible = true;
                btnReminders.Visible = true;
                AdjustMenuLayout();
                return;
            }

            // 2. Normal Kullanıcılar İçin Varsayılan Görünürlük Ayarları
            btnFeedbacks.Visible = true;
            btnNotes.Visible = true;
            btnReminders.Visible = true;
            btnUsers.Visible = false;
            btnPermissions.Visible = false;

            // 3. Veritabanından İzin Kayıtlarını Oku
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT ModuleName, CanAccess FROM UserPermissions WHERE UserId = @UserId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@UserId", UserSession.CurrentUserID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string moduleName = reader["ModuleName"].ToString().Trim();
                            bool canAccess = Convert.ToBoolean(reader["CanAccess"]);

                            if (moduleName.Contains("Kullanıcı"))
                                btnUsers.Visible = canAccess;
                            else if (moduleName.Contains("Rol") || moduleName.Contains("Yetki"))
                                btnPermissions.Visible = canAccess;
                            else if (moduleName.Contains("Geri Bildirim"))
                                btnFeedbacks.Visible = canAccess;
                            else if (moduleName.Contains("Not"))
                                btnNotes.Visible = canAccess;
                            else if (moduleName.Contains("Hatırlatma"))
                                btnReminders.Visible = canAccess;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Menü yetkileri yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            // 4. Düzeni Hizala
            AdjustMenuLayout();
        }

        private void AdjustMenuLayout()
        {
            int panelHeight = guna2Panel1.Height;
            btnLogOut.Location = new Point(btnLogOut.Location.X, panelHeight - btnLogOut.Height - 20);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Uygulamadan çıkmak istediğinize emin misiniz?",
                "Çıkış Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
            else
            {
                Application.ExitThread();
            }

            this.WindowState = FormWindowState.Maximized;
        }

        // Sağ taraftaki panele (guna2Panel3) dinamik olarak Form yükleyen metod
        private void LoadFormIntoPanel(Form childForm)
        {
            try
            {
                // 1. Önceki formları temizle ve bellekten düşür
                if (guna2Panel3.Controls.Count > 0)
                {
                    foreach (Control c in guna2Panel3.Controls)
                    {
                        if (c is Form f)
                        {
                            f.Close();
                            f.Dispose();
                        }
                    }
                    guna2Panel3.Controls.Clear();
                }

                // 2. Yeni formu panele girmeye hazırla
                childForm.TopLevel = false;
                childForm.FormBorderStyle = FormBorderStyle.None;
                childForm.Dock = DockStyle.Fill;

                // 3. Panele ekle ve ön plana çıkar
                guna2Panel3.Controls.Add(childForm);
                guna2Panel3.Tag = childForm;

                childForm.Show();
                childForm.BringToFront();
                guna2Panel3.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sayfa yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- MENÜ BUTON TIKLAMA OLAYLARI ---

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new DashboardForm());
        }

        private void btnFeedbacks_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new FeedbacksForm());
        }

        private void btnNotes_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new NotesForm());
        }

        private void btnReminders_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new RemindersForm());
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new UsersForm());
        }

        private void btnPermissions_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new PermissionsForm());
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new ChangePasswordForm());
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Oturumu kapatıp giriş ekranına dönmek istediğinize emin misiniz?",
                "Oturumu Kapat",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                UserSession.CurrentUserID = 0;
                UserSession.CurrentUsername = null;
                UserSession.CurrentRoleID = 0;
                UserSession.CurrentRoleName = null;

                this.Hide();
                LoginForm login = new LoginForm();
                login.Show();
            }
        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}