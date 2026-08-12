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
using OnTrack.Helpers;

namespace OnTrack.Forms
{
    public partial class MainForm : Form
    {
        private string connectionString = @"Server=DESKTOP-4E1PEIC\SQLEXPRESS;Database=OnTrackDB;Trusted_Connection=True;";
        private System.Windows.Forms.Timer reminderTimer;

        /// <summary>
        /// Main form bileşenlerini ilklendirir, pencere kapatma butonunu ekler ve hatırlatıcı sistemini başlatır.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            btnDashboard.Checked = true;

            Guna.UI2.WinForms.Guna2ControlBox btnClose = new Guna.UI2.WinForms.Guna2ControlBox
            {
                ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.CloseBox,
                Dock = DockStyle.Right
            };

            guna2Panel2.Controls.Add(btnClose);

            this.WindowState = FormWindowState.Maximized;

            InitReminderSystem();
        }

        /// <summary>
        /// Form ilk yüklendiğinde kullanıcı yetkilerini kontrol eder ve varsayılan olarak Dashboard sayfasını açar.
        /// </summary>
        private void MainForm_Load(object sender, EventArgs e)
        {
            ApplyUserPermissions();
            LoadFormIntoPanel(new DashboardForm());
        }

        #region --- GLOBAL HATIRLATICI SİSTEMİ ---

        /// <summary>
        /// Arka planda periyodik kontrol yapacak zamanlayıcıyı (Timer) başlatır.
        /// </summary>
        private void InitReminderSystem()
        {
            reminderTimer = new System.Windows.Forms.Timer
            {
                Interval = 10000 // 10 saniye
            };
            reminderTimer.Tick += ReminderTimer_Tick;
            reminderTimer.Start();
        }

        /// <summary>
        /// Timer her tetiklendiğinde bekleyen hatırlatmaları denetler.
        /// </summary>
        private void ReminderTimer_Tick(object sender, EventArgs e)
        {
            CheckPendingReminders();
        }

        /// <summary>
        /// Veritabanından zamanı geçmiş ve tamamlanmamış hatırlatmaları çekerek kullanıcıya bildirir.
        /// </summary>
        private void CheckPendingReminders()
        {
            if (UserSession.CurrentUserID <= 0) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    string query = @"
                        SELECT ReminderID, Title, Note 
                        FROM Reminders 
                        WHERE UserID = @userId 
                          AND ReminderDate <= GETDATE() 
                          AND (IsCompleted = 0 OR IsCompleted IS NULL)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", UserSession.CurrentUserID);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int reminderId = Convert.ToInt32(reader["ReminderID"]);
                                string title = reader["Title"]?.ToString() ?? "Hatırlatma";
                                string note = reader["Note"]?.ToString() ?? "";

                                ShowNotification(title, note);
                                MarkAsCompleted(reminderId);
                            }
                        }
                    }
                }
            }
            catch
            {
                // Arka plan işlemi çökmesini önlemek için hata yutulur.
            }
        }

        /// <summary>
        /// Hatırlatıcı bildirimini kullanıcıya mesaj kutusu olarak gösterir.
        /// </summary>
        private void ShowNotification(string title, string note)
        {
            MessageBox.Show(
                $"⏰ HATIRLATMA ZAMANI GELDİ!\n\n📌 Başlık: {title}\n📝 Detay: {note}",
                "OnTrack Hatırlatıcı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        /// <summary>
        /// Gösterilen hatırlatmanın veritabanındaki durumunu 'Tamamlandı' olarak günceller.
        /// </summary>
        private void MarkAsCompleted(int reminderId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    string updateQuery = "UPDATE Reminders SET IsCompleted = 1, IsNotified = 1 WHERE ReminderID = @id";
                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", reminderId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }

        #endregion

        /// <summary>
        /// Oturum açan kullanıcının yetki durumuna göre sol menüdeki butonların görünürlüğünü ayarlar.
        /// </summary>
        private void ApplyUserPermissions()
        {
            // 1. Admin yetkisi
            if (UserSession.CurrentUserID == 1 || UserSession.CurrentRoleID == 1)
            {
                btnUsers.Visible = true;
                btnPermissions.Visible = true;
                btnLogs.Visible = true;
                btnFeedbacks.Visible = true;
                btnNotes.Visible = true;
                btnReminders.Visible = true;
                AdjustMenuLayout();
                return;
            }

            // 2. Varsayılan menü durumları
            btnFeedbacks.Visible = true;
            btnNotes.Visible = true;
            btnReminders.Visible = true;
            btnUsers.Visible = false;
            btnPermissions.Visible = false;
            btnLogs.Visible = false;

            // 3. Veritabanı izin kontrolü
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
                            else if (moduleName.Contains("Log") || moduleName.Contains("Sistem"))
                                btnLogs.Visible = canAccess;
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

            // 4. Menü butonlarını dikeyde sırala
            AdjustMenuLayout();
        }

        /// <summary>
        /// Sadece görünür durumdaki menü butonlarını dikey eksende hizalar.
        /// </summary>
        private void AdjustMenuLayout()
        {
            int startY = 120;
            int spacing = 10;

            Guna.UI2.WinForms.Guna2Button[] buttons = {
                btnDashboard,
                btnFeedbacks,
                btnNotes,
                btnReminders,
                btnUsers,
                btnPermissions,
                btnLogs,
                btnChangePassword
            };

            foreach (var btn in buttons)
            {
                if (btn != null && btn.Visible)
                {
                    btn.Location = new System.Drawing.Point(15, startY);
                    startY += btn.Height + spacing;
                }
            }

            btnLogOut.Location = new System.Drawing.Point(15, guna2Panel1.Height - btnLogOut.Height - 25);
        }

        /// <summary>
        /// Form kapatılırken kullanıcı onayını alır ve Timer gibi arka plan kaynaklarını serbest bırakır.
        /// </summary>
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
                if (reminderTimer != null)
                {
                    reminderTimer.Stop();
                    reminderTimer.Dispose();
                }
                Application.ExitThread();
            }

            this.WindowState = FormWindowState.Maximized;
        }

        /// <summary>
        /// Belirtilen alt formu temizleyerek orta panel içerisine yükler.
        /// </summary>
        /// <param name="childForm">Panelde açılacak alt form</param>
        private void LoadFormIntoPanel(Form childForm)
        {
            try
            {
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

                childForm.TopLevel = false;
                childForm.FormBorderStyle = FormBorderStyle.None;
                childForm.Dock = DockStyle.Fill;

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

        #region --- MENÜ BUTON OLAYLARI ---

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
        private void btnLogs_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new LogsForm());
        }
        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new ChangePasswordForm());
        }

       
        //Oturumu kapatır, kullanıcı verilerini temizler ve giriş ekranını açar.
        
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
                reminderTimer?.Stop();

                UserSession.CurrentUserID = 0;
                UserSession.CurrentUsername = null;
                UserSession.CurrentRoleID = 0;
                UserSession.CurrentRoleName = null;

                this.Hide();
                LoginForm login = new LoginForm();
                login.Show();
            }
        }

        #endregion
    }
}