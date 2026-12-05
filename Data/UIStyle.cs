using System.Drawing;
using System.Windows.Forms;

namespace Desktop_Kasir.Data
{
    /// <summary>
    /// Kumpulan warna dan helper styling agar tampilan seluruh form
    /// pada aplikasi Desktop Kasir konsisten dan enak dilihat.
    /// </summary>
    public static class UIStyle
    {
        public static readonly Color SidebarColor = ColorTranslator.FromHtml("#1F2A40");
        public static readonly Color SidebarActive = ColorTranslator.FromHtml("#2F80ED");
        public static readonly Color SidebarHover = ColorTranslator.FromHtml("#2A3A5C");
        public static readonly Color HeaderColor = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color BackgroundColor = ColorTranslator.FromHtml("#F2F4F8");
        public static readonly Color PrimaryColor = ColorTranslator.FromHtml("#2F80ED");
        public static readonly Color SuccessColor = ColorTranslator.FromHtml("#27AE60");
        public static readonly Color DangerColor = ColorTranslator.FromHtml("#EB5757");
        public static readonly Color WarningColor = ColorTranslator.FromHtml("#F2994A");
        public static readonly Color TextDark = ColorTranslator.FromHtml("#1F2A40");
        public static readonly Color TextMuted = ColorTranslator.FromHtml("#7C8698");
        public static readonly Color BorderColor = ColorTranslator.FromHtml("#E1E5EC");

        public static readonly Font FontRegular = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        public static readonly Font FontBold = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        public static readonly Font FontTitle = new Font("Segoe UI", 16f, FontStyle.Bold);
        public static readonly Font FontHeading = new Font("Segoe UI", 12f, FontStyle.Bold);

        public static void StylePrimaryButton(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = PrimaryColor;
            b.ForeColor = Color.White;
            b.Font = FontBold;
            b.Cursor = Cursors.Hand;
            b.Height = 38;
        }

        public static void StyleSuccessButton(Button b)
        {
            StylePrimaryButton(b);
            b.BackColor = SuccessColor;
        }

        public static void StyleDangerButton(Button b)
        {
            StylePrimaryButton(b);
            b.BackColor = DangerColor;
        }

        public static void StyleSecondaryButton(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = BorderColor;
            b.BackColor = Color.White;
            b.ForeColor = TextDark;
            b.Font = FontBold;
            b.Cursor = Cursors.Hand;
            b.Height = 38;
        }

        public static void StyleSidebarButton(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = SidebarColor;
            b.ForeColor = Color.White;
            b.Font = FontBold;
            b.TextAlign = ContentAlignment.MiddleLeft;
            b.Padding = new Padding(24, 0, 0, 0);
            b.Cursor = Cursors.Hand;
            b.Height = 46;
            b.FlatAppearance.MouseOverBackColor = SidebarHover;
        }

        public static void StyleTextBox(TextBox t)
        {
            t.BorderStyle = BorderStyle.FixedSingle;
            t.Font = FontRegular;
        }

        public static void StyleGrid(DataGridView g)
        {
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Color.White;
            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.ReadOnly = true;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.GridColor = BorderColor;
            g.Font = FontRegular;
            g.ColumnHeadersDefaultCellStyle.BackColor = SidebarColor;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = FontBold;
            g.ColumnHeadersHeight = 36;
            g.EnableHeadersVisualStyles = false;
            g.RowTemplate.Height = 30;
            g.DefaultCellStyle.SelectionBackColor = PrimaryColor;
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
