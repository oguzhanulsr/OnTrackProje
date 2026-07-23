using OnTrackDB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OnTrack.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            btnDashboard.Checked = true;
            LoadFormIntoPanel(new DashboardForm());

            // Kapatma butonunu oluşturup ekliyoruz
            Guna.UI2.WinForms.Guna2ControlBox btnClose = new Guna.UI2.WinForms.Guna2ControlBox();
            btnClose.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.CloseBox;
            btnClose.Dock = DockStyle.Right;

            guna2Panel2.Controls.Add(btnClose);

            this.WindowState = FormWindowState.Maximized;
        }

        // Form KAPANIRKEN bu metod devreye girer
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
            // Panel içinde önceden açık bir form varsa temizle
            if (guna2Panel3.Controls.Count > 0)
                guna2Panel3.Controls.Clear();

            // Yeni formu panelle uyumlu hale getir
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None; // Kenarlıkları kaldır
            childForm.Dock = DockStyle.Fill;                 // Paneli tamamen kaplasın

            // Panelin içine ekle, öne getir ve göster
            guna2Panel3.Controls.Add(childForm);
            guna2Panel3.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        // --- MENÜ BUTON TIKLAMA OLAYLARI ---

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new DashboardForm());
        }

        // 🎯 DÜZELTİLEN YER: Geri bildirimler butonu artık doğru metoda form gönderiyor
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
                this.Hide();
                LoginForm login = new LoginForm();
                login.Show();
            }
        }
    }
}