using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Desktop_Kasir.Data;

namespace Desktop_Kasir.Forms
{
    public partial class FormMenuUtama : Form
    {
        private Button _activeButton;

        public FormMenuUtama()
        {
            InitializeComponent();
            this.Load += FormMenuUtama_Load;
        }

        private void FormMenuUtama_Load(object sender, EventArgs e)
        {
            lblUserName.Text = DatabaseHelper.CurrentNamaLengkap;
            lblUserRole.Text = DatabaseHelper.CurrentRole;

            // Sembunyikan menu Data User jika bukan Admin
            bool isAdmin = string.Equals(DatabaseHelper.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase);
            btnDataUser.Visible = isAdmin;

            ShowDashboard();
        }

        private void SetActive(Button b)
        {
            if (_activeButton != null)
                _activeButton.BackColor = UIStyle.SidebarColor;
            b.BackColor = UIStyle.SidebarHover;
            _activeButton = b;
        }

        private void OpenChild(Form child, Button navButton)
        {
            SetActive(navButton);
            foreach (Form f in this.MdiChildren)
                f.Close();

            child.MdiParent = this;
            child.WindowState = FormWindowState.Maximized;
            child.Show();
        }

        private void ShowDashboard()
        {
            SetActive(btnDashboard);
            foreach (Form f in this.MdiChildren)
                f.Close();

            var dash = BuildDashboardForm();
            dash.MdiParent = this;
            dash.WindowState = FormWindowState.Maximized;
            dash.Show();
        }

        private Form BuildDashboardForm()
        {
            var f = new Form();
            f.FormBorderStyle = FormBorderStyle.None;
            f.BackColor = UIStyle.BackgroundColor;
            f.Text = "Beranda";

            var title = new Label
            {
                Text = "Selamat datang, " + DatabaseHelper.CurrentNamaLengkap + "!",
                Font = UIStyle.FontTitle,
                ForeColor = UIStyle.TextDark,
                AutoSize = true,
                Location = new Point(30, 25)
            };
            var subtitle = new Label
            {
                Text = "Ringkasan aktivitas toko Anda hari ini, " + DateTime.Now.ToString("dddd, dd MMMM yyyy"),
                Font = UIStyle.FontRegular,
                ForeColor = UIStyle.TextMuted,
                AutoSize = true,
                Location = new Point(32, 62)
            };
            f.Controls.Add(title);
            f.Controls.Add(subtitle);

            var transaksiTable = DatabaseHelper.Db.Tables["Transaksi"];
            var barangTable = DatabaseHelper.Db.Tables["Barang"];
            var kategoriTable = DatabaseHelper.Db.Tables["Kategori"];

            var today = DateTime.Now.Date;
            int transaksiHariIni = transaksiTable.AsEnumerable()
                .Count(r => r.Field<DateTime>("Tanggal").Date == today);
            decimal pendapatanHariIni = transaksiTable.AsEnumerable()
                .Where(r => r.Field<DateTime>("Tanggal").Date == today)
                .Sum(r => r.Field<decimal>("Total"));
            int totalBarang = barangTable.Rows.Count;
            int totalKategori = kategoriTable.Rows.Count;

            int cardWidth = 250, cardHeight = 130, gap = 24, x = 30, y = 110;
            AddStatCard(f, "Transaksi Hari Ini", transaksiHariIni.ToString(), UIStyle.PrimaryColor, x, y, cardWidth, cardHeight);
            AddStatCard(f, "Pendapatan Hari Ini", "Rp " + pendapatanHariIni.ToString("N0"), UIStyle.SuccessColor, x + (cardWidth + gap), y, cardWidth, cardHeight);
            AddStatCard(f, "Total Barang", totalBarang.ToString(), UIStyle.WarningColor, x + 2 * (cardWidth + gap), y, cardWidth, cardHeight);
            AddStatCard(f, "Total Kategori", totalKategori.ToString(), UIStyle.DangerColor, x + 3 * (cardWidth + gap), y, cardWidth, cardHeight);

            var infoPanel = new Panel
            {
                Location = new Point(30, y + cardHeight + 30),
                Size = new Size(1000, 220),
                BackColor = Color.White
            };
            infoPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(UIStyle.BorderColor))
                    e.Graphics.DrawRectangle(pen, 0, 0, infoPanel.Width - 1, infoPanel.Height - 1);
            };
            var infoTitle = new Label
            {
                Text = "Panduan Cepat",
                Font = UIStyle.FontHeading,
                ForeColor = UIStyle.TextDark,
                AutoSize = true,
                Location = new Point(20, 16)
            };
            var infoBody = new Label
            {
                Text = "1. Kelola data kategori dan barang pada menu Master Data.\n" +
                       "2. Gunakan menu Transaksi Penjualan untuk mencatat penjualan dan mencetak struk.\n" +
                       "3. Pantau seluruh penjualan melalui menu Laporan Penjualan, lengkap dengan fitur cetak laporan.\n" +
                       "4. Menu Data User (khusus Admin) digunakan untuk mengatur akun pengguna aplikasi.",
                Font = UIStyle.FontRegular,
                ForeColor = UIStyle.TextMuted,
                AutoSize = false,
                Location = new Point(20, 50),
                Size = new Size(950, 150)
            };
            infoPanel.Controls.Add(infoTitle);
            infoPanel.Controls.Add(infoBody);
            f.Controls.Add(infoPanel);

            return f;
        }

        private void AddStatCard(Form parent, string label, string value, Color accent, int x, int y, int w, int h)
        {
            var card = new Panel { Location = new Point(x, y), Size = new Size(w, h), BackColor = Color.White };
            card.Paint += (s, e) =>
            {
                using (var pen = new Pen(UIStyle.BorderColor))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                using (var brush = new SolidBrush(accent))
                    e.Graphics.FillRectangle(brush, 0, 0, 6, card.Height);
            };
            var lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = UIStyle.TextDark,
                AutoSize = true,
                Location = new Point(24, 30)
            };
            var lblLabel = new Label
            {
                Text = label,
                Font = UIStyle.FontRegular,
                ForeColor = UIStyle.TextMuted,
                AutoSize = true,
                Location = new Point(24, 78)
            };
            card.Controls.Add(lblValue);
            card.Controls.Add(lblLabel);
            parent.Controls.Add(card);
        }

        private void btnDashboard_Click(object sender, EventArgs e) => ShowDashboard();

        private void btnDataKategori_Click(object sender, EventArgs e) => OpenChild(new FormKategori(), btnDataKategori);

        private void btnDataBarang_Click(object sender, EventArgs e) => OpenChild(new FormBarang(), btnDataBarang);

        private void btnDataUser_Click(object sender, EventArgs e) => OpenChild(new FormUser(), btnDataUser);

        private void btnTransaksi_Click(object sender, EventArgs e) => OpenChild(new FormTransaksi(), btnTransaksi);

        private void btnLaporan_Click(object sender, EventArgs e) => OpenChild(new FormLaporan(), btnLaporan);

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Yakin ingin logout dari aplikasi?", "Konfirmasi Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                DatabaseHelper.CurrentUsername = null;
                DatabaseHelper.CurrentNamaLengkap = null;
                DatabaseHelper.CurrentRole = null;
                this.Close();
            }
        }
    }
}
