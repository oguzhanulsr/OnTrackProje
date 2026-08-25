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

        // Çıkış yaparken çift onay penceresi açılmasını engelleyen bayrak
        private bool isLoggingOut = false;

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

        private void MainForm_Load(object sender, EventArgs e)
        {
            SetUserInfoDisplay();
            ApplyUserPermissions();
            LoadFormIntoPanel(new DashboardForm());
        }

        private void SetUserInfoDisplay()
        {
            // Öncelikli olarak Ad Soyad bilgisini alıyoruz, yoksa Kullanıcı Adı gösteriliyor.
            string displayName = !string.IsNullOrEmpty(UserSession.CurrentFullName)
                ? UserSession.CurrentFullName
                : (!string.IsNullOrEmpty(UserSession.CurrentUsername) ? UserSession.CurrentUsername : "Kullanıcı");

            string roleName = !string.IsNullOrEmpty(UserSession.CurrentRoleName)
                ? UserSession.CurrentRoleName
                : (UserSession.CurrentUserID == 1 || UserSession.CurrentRoleID == 1 ? "Yönetici" : "Kullanıcı");

            lblUserName.Text = displayName;
            lblUserRole.Text = $"• {roleName}";
        }

        #region --- GLOBAL HATIRLATICI SİSTEMİ ---

        private void InitReminderSystem()
        {
            reminderTimer = new System.Windows.Forms.Timer
            {
                Interval = 10000 // 10 saniye
            };
            reminderTimer.Tick += ReminderTimer_Tick;
            reminderTimer.Start();
        }

        private void ReminderTimer_Tick(object sender, EventArgs e)
        {
            CheckPendingReminders();
        }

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
                // Arka plan hatası yutulur.
            }
        }

        private void ShowNotification(string title, string note)
        {
            MessageBox.Show(
                $"⏰ HATIRLATMA ZAMANI GELDİ!\n\n📌 Başlık: {title}\n📝 Detay: {note}",
                "OnTrack Hatırlatıcı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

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

        private void ApplyUserPermissions()
        {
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

            btnFeedbacks.Visible = true;
            btnNotes.Visible = true;
            btnReminders.Visible = true;
            btnUsers.Visible = false;
            btnPermissions.Visible = false;
            btnLogs.Visible = false;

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

            AdjustMenuLayout();
        }

        private void AdjustMenuLayout()
        {
            if (flpMenu != null)
            {
                flpMenu.ResumeLayout();
                flpMenu.PerformLayout();
            }

            if (btnLogOut != null && guna2Panel1 != null)
            {
                btnLogOut.Location = new System.Drawing.Point(15, guna2Panel1.Height - btnLogOut.Height - 25);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (isLoggingOut || e.CloseReason == CloseReason.ApplicationExitCall)
            {
                reminderTimer?.Stop();
                reminderTimer?.Dispose();
                return;
            }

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
                isLoggingOut = true;
                reminderTimer?.Stop();
                reminderTimer?.Dispose();

                Environment.Exit(0);
            }
        }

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

        private void btnDashboard_Click(object sender, EventArgs e) => LoadFormIntoPanel(new DashboardForm());
        private void btnFeedbacks_Click(object sender, EventArgs e) => LoadFormIntoPanel(new FeedbacksForm());
        private void btnNotes_Click(object sender, EventArgs e) => LoadFormIntoPanel(new NotesForm());
        private void btnReminders_Click(object sender, EventArgs e) => LoadFormIntoPanel(new RemindersForm());
        private void btnUsers_Click(object sender, EventArgs e) => LoadFormIntoPanel(new UsersForm());
        private void btnPermissions_Click(object sender, EventArgs e) => LoadFormIntoPanel(new PermissionsForm());
        private void btnLogs_Click(object sender, EventArgs e) => LoadFormIntoPanel(new LogsForm());
        private void btnChangePassword_Click(object sender, EventArgs e) => LoadFormIntoPanel(new ChangePasswordForm());

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            if (isLoggingOut) return;

            DialogResult result = MessageBox.Show(
                "Oturumu kapatıp giriş ekranına dönmek istediğinize emin misiniz?",
                "Oturumu Kapat",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                isLoggingOut = true;

                reminderTimer?.Stop();
                reminderTimer?.Dispose();

                UserSession.CurrentUserID = 0;
                UserSession.CurrentUsername = null;
                UserSession.CurrentFullName = null;
                UserSession.CurrentRoleID = 0;
                UserSession.CurrentRoleName = null;

                Application.Restart();
                Environment.Exit(0);
            }
        }

        #endregion
    }
}