using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace OnTrack.Helpers
{
    public static class UIHelper
    {
        // Modern Dashboard Renk Paleti (Flat & Soft Dark/Light)
        public static readonly Color ColorPrimary = Color.FromArgb(79, 70, 229);       // Indigo 600
        public static readonly Color ColorSecondary = Color.FromArgb(100, 116, 139);   // Slate 500
        public static readonly Color ColorBackground = Color.FromArgb(248, 250, 252);  // Slate 50
        public static readonly Color ColorSurface = Color.White;
        public static readonly Color ColorTextPrimary = Color.FromArgb(15, 23, 42);   // Slate 900
        public static readonly Color ColorTextSecondary = Color.FromArgb(100, 116, 139);

        // Durum Renkleri
        public static readonly Color ColorSuccess = Color.FromArgb(16, 185, 129);   // Emerald 500
        public static readonly Color ColorWarning = Color.FromArgb(245, 158, 11);   // Amber 500
        public static readonly Color ColorDanger = Color.FromArgb(239, 68, 68);     // Red 500
        public static readonly Color ColorInfo = Color.FromArgb(59, 130, 246);      // Blue 500

        /// <summary>
        /// DataGrid veya herhangi bir Control nesnesi için DoubleBuffering özelliğini aktifleştirerek titremeleri (flickering) önler.
        /// </summary>
        public static void EnableDoubleBuffering(this Control control)
        {
            if (control == null) return;

            PropertyInfo property = typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            if (property != null)
            {
                property.SetValue(control, true, null);
            }
        }

        /// <summary>
        /// Guna2DataGridView kontrolüne modern Dashboard teması, renk şeması, font ve yükseklik ayarlarını uygular.
        /// </summary>
        public static void ApplyModernGridStyle(Guna2DataGridView dgv)
        {
            if (dgv == null) return;

            // Titremeyi önle
            dgv.EnableDoubleBuffering();

            // Genel Izgara Ayarları
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(241, 245, 249); // Slate 100

            // Header (Başlık) Ayarları
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(79, 70, 229); // Modern Indigo Header
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);

            // Satır Ayarları
            dgv.RowTemplate.Height = 38;
            dgv.RowsDefaultCellStyle.BackColor = Color.White;
            dgv.RowsDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85); // Slate 700
            dgv.RowsDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dgv.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 242, 255); // Light Indigo Selection
            dgv.RowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(67, 56, 202);   // Indigo 700 Selection Text
            dgv.RowsDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            // Alternatif Satır Rengi
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252); // Slate 50
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 242, 255);
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(67, 56, 202);

            // Guna2 Theme Override
            dgv.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(79, 70, 229);
            dgv.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgv.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            dgv.ThemeStyle.HeaderStyle.Height = 40;
            dgv.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgv.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgv.ThemeStyle.RowsStyle.Height = 38;
            dgv.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(238, 242, 255);
            dgv.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(67, 56, 202);
            dgv.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(248, 250, 252);

            dgv.RowHeadersVisible = false;
        }

        /// <summary>
        /// Standart DataGridView kontrolüne modern stil uygular.
        /// </summary>
        public static void ApplyModernGridStyle(DataGridView dgv)
        {
            if (dgv == null) return;

            dgv.EnableDoubleBuffering();

            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(241, 245, 249);
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(79, 70, 229);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            dgv.RowTemplate.Height = 38;
            dgv.RowsDefaultCellStyle.BackColor = Color.White;
            dgv.RowsDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgv.RowsDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dgv.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 242, 255);
            dgv.RowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(67, 56, 202);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 242, 255);
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(67, 56, 202);

            dgv.RowHeadersVisible = false;
        }
    }
}
