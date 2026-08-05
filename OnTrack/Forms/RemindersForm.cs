using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using OnTrack.Helpers;
using OnTrack.Models;

namespace OnTrack.Forms
{
    public partial class RemindersForm : Form
    {
        private int selectedReminderId = 0;

        public RemindersForm()
        {
            InitializeComponent();

            if (txtSearch != null)
                txtSearch.TextChanged += txtSearch_TextChanged;

            if (cmbFilterStatus != null)
                cmbFilterStatus.SelectedIndexChanged += cmbFilterStatus_SelectedIndexChanged;
        }

        private void RemindersForm_Load(object sender, EventArgs e)
        {
            // Sol kutu: Sadece Tarih (dd.MM.yyyy)
            dtpReminderDate.Format = DateTimePickerFormat.Custom;
            dtpReminderDate.CustomFormat = "dd.MM.yyyy";

            // Sağ kutu: Sadece Saat (HH:mm) - Açılır kutu kapalı, UpDown okları aktif
            if (dtpReminderTime != null)
            {
                dtpReminderTime.Format = DateTimePickerFormat.Custom;
                dtpReminderTime.CustomFormat = "HH:mm";
                dtpReminderTime.ShowUpDown = true;
            }

            if (cmbFilterStatus != null && cmbFilterStatus.Items.Count > 0 && cmbFilterStatus.SelectedIndex == -1)
            {
                cmbFilterStatus.SelectedIndex = 0;
            }

            LoadReminders();
            ClearForm();
        }

        /// <summary>
        /// Giriş yapan aktif kullanıcının ID'sini alır.
        /// </summary>
        private int GetCurrentUserId()
        {
            return UserSession.CurrentUserID > 0 ? UserSession.CurrentUserID : 1;
        }

        /// <summary>
        /// Senaryo A: Sadece giriş yapan kullanıcıya ait hatırlatmaları yükler.
        /// </summary>
        private void LoadReminders()
        {
            try
            {
                string query = @"SELECT ReminderId, Title, Note, ReminderDate, IsCompleted, CreatedDate 
                                FROM Reminders 
                                WHERE UserId = @UserId";

                string filterText = txtSearch != null ? txtSearch.Text.Trim() : "";
                if (!string.IsNullOrWhiteSpace(filterText))
                {
                    query += " AND (Title LIKE @Filter OR Note LIKE @Filter)";
                }

                string selectedStatus = cmbFilterStatus != null && cmbFilterStatus.SelectedItem != null
                    ? cmbFilterStatus.SelectedItem.ToString()
                    : "Tüm Hatırlatmalar";

                if (selectedStatus == "Bekleyenler")
                {
                    query += " AND IsCompleted = 0";
                }
                else if (selectedStatus == "Tamamlananlar")
                {
                    query += " AND IsCompleted = 1";
                }

                query += " ORDER BY ReminderDate ASC";

                var paramList = new List<SqlParameter>
                {
                    new SqlParameter("@UserId", GetCurrentUserId())
                };

                if (!string.IsNullOrWhiteSpace(filterText))
                {
                    paramList.Add(new SqlParameter("@Filter", $"%{filterText}%"));
                }

                DataTable dt = DbHelper.ExecuteQuery(query, paramList.ToArray());
                dgvReminders.DataSource = dt;

                if (dgvReminders.Columns.Count > 0)
                {
                    if (dgvReminders.Columns["ReminderId"] != null)
                        dgvReminders.Columns["ReminderId"].Visible = false;

                    if (dgvReminders.Columns["Title"] != null)
                        dgvReminders.Columns["Title"].HeaderText = "Başlık";

                    if (dgvReminders.Columns["Note"] != null)
                        dgvReminders.Columns["Note"].HeaderText = "Not / Açıklama";

                    if (dgvReminders.Columns["ReminderDate"] != null)
                    {
                        dgvReminders.Columns["ReminderDate"].HeaderText = "Hatırlatma Tarihi";
                        dgvReminders.Columns["ReminderDate"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                    }

                    if (dgvReminders.Columns["IsCompleted"] != null)
                        dgvReminders.Columns["IsCompleted"].HeaderText = "Tamamlandı";

                    if (dgvReminders.Columns["CreatedDate"] != null)
                    {
                        dgvReminders.Columns["CreatedDate"].HeaderText = "Oluşturulma Tarihi";
                        dgvReminders.Columns["CreatedDate"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                    }

                    dgvReminders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hatırlatmalar yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadReminders();
        }

        private void cmbFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadReminders();
        }

        /// <summary>
        /// Sol taraftaki Tarih ile sağ taraftaki Saati birleştirir.
        /// </summary>
        private DateTime GetSelectedDateTime()
        {
            DateTime selectedDate = dtpReminderDate.Value;
            DateTime selectedTime = (dtpReminderTime != null) ? dtpReminderTime.Value : DateTime.Now;

            return new DateTime(
                selectedDate.Year,
                selectedDate.Month,
                selectedDate.Day,
                selectedTime.Hour,
                selectedTime.Minute,
                0
            );
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Lütfen bir başlık giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            try
            {
                string query = @"INSERT INTO Reminders (Title, Note, ReminderDate, UserId, IsCompleted, CreatedDate) 
                                VALUES (@Title, @Note, @ReminderDate, @UserId, @IsCompleted, GETDATE())";

                SqlParameter[] parameters = {
                    new SqlParameter("@Title", txtTitle.Text.Trim()),
                    new SqlParameter("@Note", txtNote.Text.Trim()),
                    new SqlParameter("@ReminderDate", GetSelectedDateTime()),
                    new SqlParameter("@UserId", GetCurrentUserId()),
                    new SqlParameter("@IsCompleted", chkIsCompleted.Checked)
                };

                int rowsAffected = DbHelper.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Hatırlatma başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadReminders();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedReminderId == 0)
            {
                MessageBox.Show("Lütfen güncellenecek bir hatırlatma seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Başlık alanı boş bırakılamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            try
            {
                string query = @"UPDATE Reminders 
                                SET Title = @Title, Note = @Note, ReminderDate = @ReminderDate, IsCompleted = @IsCompleted 
                                WHERE ReminderId = @ReminderId AND UserId = @UserId";

                SqlParameter[] parameters = {
                    new SqlParameter("@Title", txtTitle.Text.Trim()),
                    new SqlParameter("@Note", txtNote.Text.Trim()),
                    new SqlParameter("@ReminderDate", GetSelectedDateTime()),
                    new SqlParameter("@IsCompleted", chkIsCompleted.Checked),
                    new SqlParameter("@ReminderId", selectedReminderId),
                    new SqlParameter("@UserId", GetCurrentUserId())
                };

                int rowsAffected = DbHelper.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Hatırlatma güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadReminders();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedReminderId == 0)
            {
                MessageBox.Show("Lütfen silinecek bir kayıt seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dr = MessageBox.Show("Bu hatırlatmayı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                try
                {
                    string query = "DELETE FROM Reminders WHERE ReminderId = @ReminderId AND UserId = @UserId";
                    SqlParameter[] parameters = {
                        new SqlParameter("@ReminderId", selectedReminderId),
                        new SqlParameter("@UserId", GetCurrentUserId())
                    };

                    DbHelper.ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Hatırlatma silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadReminders();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void dgvReminders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvReminders.Rows[e.RowIndex];

                if (row.Cells["ReminderId"].Value != null && row.Cells["ReminderId"].Value != DBNull.Value)
                {
                    selectedReminderId = Convert.ToInt32(row.Cells["ReminderId"].Value);
                    txtTitle.Text = row.Cells["Title"].Value?.ToString() ?? "";
                    txtNote.Text = row.Cells["Note"].Value?.ToString() ?? "";

                    if (row.Cells["ReminderDate"].Value != DBNull.Value)
                    {
                        DateTime reminderDate = Convert.ToDateTime(row.Cells["ReminderDate"].Value);
                        dtpReminderDate.Value = reminderDate.Date;
                        if (dtpReminderTime != null)
                            dtpReminderTime.Value = reminderDate;
                    }

                    chkIsCompleted.Checked = row.Cells["IsCompleted"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["IsCompleted"].Value);
                }
            }
        }

        private void timerReminderCheck_Tick(object sender, EventArgs e)
        {
            try
            {
                string query = @"SELECT ReminderId, Title, Note FROM Reminders 
                                WHERE UserId = @UserId 
                                AND IsCompleted = 0 
                                AND ReminderDate <= GETDATE()";

                SqlParameter[] parameters = {
                    new SqlParameter("@UserId", GetCurrentUserId())
                };

                DataTable dt = DbHelper.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        int reminderId = Convert.ToInt32(row["ReminderId"]);
                        string title = row["Title"].ToString();
                        string note = row["Note"].ToString();

                        MessageBox.Show($"🔔 HATIRLATMA ZAMANI GELDİ!\n\n📌 {title}\n📝 {note}",
                                        "OnTrack Bildirim Sistemi",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);

                        string updateQuery = "UPDATE Reminders SET IsCompleted = 1 WHERE ReminderId = @ReminderId AND UserId = @UserId";
                        SqlParameter[] updateParams = {
                            new SqlParameter("@ReminderId", reminderId),
                            new SqlParameter("@UserId", GetCurrentUserId())
                        };
                        DbHelper.ExecuteNonQuery(updateQuery, updateParams);
                    }

                    LoadReminders();
                }
            }
            catch
            {
            }
        }

        private void ClearForm()
        {
            selectedReminderId = 0;
            txtTitle.Clear();
            txtNote.Clear();

            dtpReminderDate.Value = DateTime.Now.Date;
            if (dtpReminderTime != null)
            {
                dtpReminderTime.Value = DateTime.Now;
            }

            chkIsCompleted.Checked = false;
        }

        private void pnlLeft_Paint(object sender, PaintEventArgs e) { }
        private void pnlLeft_Paint_1(object sender, PaintEventArgs e) { }
        private void pnlLeft_Paint_2(object sender, PaintEventArgs e) { }
    }
}