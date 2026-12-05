using System.Drawing;
using System.Windows.Forms;
using Desktop_Kasir.Data;

namespace Desktop_Kasir.Forms
{
    partial class FormMenuUtama
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private Panel panelSidebar;
        private Label lblLogo;
        private Label lblLogoSub;
        private Button btnDashboard;
        private Button btnDataKategori;
        private Button btnDataBarang;
        private Button btnDataUser;
        private Button btnTransaksi;
        private Button btnLaporan;

        private Panel panelHeader;
        private Label lblPageTitle;
        private Label lblUserName;
        private Label lblUserRole;
        private Panel panelAvatar;
        private Label lblAvatarInitial;
        private Button btnLogout;

        private void InitializeComponent()
        {
            this.panelSidebar = new Panel();
            this.lblLogo = new Label();
            this.lblLogoSub = new Label();
            this.btnDashboard = new Button();
            this.btnDataKategori = new Button();
            this.btnDataBarang = new Button();
            this.btnDataUser = new Button();
            this.btnTransaksi = new Button();
            this.btnLaporan = new Button();

            this.panelHeader = new Panel();
            this.lblPageTitle = new Label();
            this.lblUserName = new Label();
            this.lblUserRole = new Label();
            this.panelAvatar = new Panel();
            this.lblAvatarInitial = new Label();
            this.btnLogout = new Button();

            // ===== Form =====
            this.IsMdiContainer = true;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(1280, 760);
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Desktop Kasir - Menu Utama";
            this.Font = UIStyle.FontRegular;
            this.BackColor = UIStyle.BackgroundColor;

            // ===== Sidebar =====
            this.panelSidebar.Dock = DockStyle.Left;
            this.panelSidebar.Width = 230;
            this.panelSidebar.BackColor = UIStyle.SidebarColor;

            this.lblLogo.Text = "Desktop Kasir";
            this.lblLogo.ForeColor = Color.White;
            this.lblLogo.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new Point(24, 24);

            this.lblLogoSub.Text = "Point of Sale System";
            this.lblLogoSub.ForeColor = Color.FromArgb(160, 170, 195);
            this.lblLogoSub.Font = new Font("Segoe UI", 8.5f);
            this.lblLogoSub.AutoSize = true;
            this.lblLogoSub.Location = new Point(25, 52);

            int navY = 100;
            ConfigNavButton(this.btnDashboard, "🏠   Beranda", navY); navY += 46;
            ConfigNavButton(this.btnDataKategori, "🏷️   Data Kategori", navY); navY += 46;
            ConfigNavButton(this.btnDataBarang, "📦   Data Barang", navY); navY += 46;
            ConfigNavButton(this.btnDataUser, "👤   Data User", navY); navY += 46;
            ConfigNavButton(this.btnTransaksi, "🛒   Transaksi Penjualan", navY); navY += 46;
            ConfigNavButton(this.btnLaporan, "📊   Laporan Penjualan", navY); navY += 46;

            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            this.btnDataKategori.Click += new System.EventHandler(this.btnDataKategori_Click);
            this.btnDataBarang.Click += new System.EventHandler(this.btnDataBarang_Click);
            this.btnDataUser.Click += new System.EventHandler(this.btnDataUser_Click);
            this.btnTransaksi.Click += new System.EventHandler(this.btnTransaksi_Click);
            this.btnLaporan.Click += new System.EventHandler(this.btnLaporan_Click);

            this.panelSidebar.Controls.Add(this.lblLogo);
            this.panelSidebar.Controls.Add(this.lblLogoSub);
            this.panelSidebar.Controls.Add(this.btnDashboard);
            this.panelSidebar.Controls.Add(this.btnDataKategori);
            this.panelSidebar.Controls.Add(this.btnDataBarang);
            this.panelSidebar.Controls.Add(this.btnDataUser);
            this.panelSidebar.Controls.Add(this.btnTransaksi);
            this.panelSidebar.Controls.Add(this.btnLaporan);

            // ===== Header =====
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Height = 64;
            this.panelHeader.BackColor = Color.White;
            this.panelHeader.Paint += (s, e) =>
            {
                using (var pen = new Pen(UIStyle.BorderColor))
                    e.Graphics.DrawLine(pen, 0, this.panelHeader.Height - 1, this.panelHeader.Width, this.panelHeader.Height - 1);
            };

            this.lblPageTitle.Text = "Aplikasi Kasir Toko";
            this.lblPageTitle.Font = UIStyle.FontHeading;
            this.lblPageTitle.ForeColor = UIStyle.TextDark;
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Location = new Point(24, 18);

            this.panelAvatar.Size = new Size(38, 38);
            this.panelAvatar.BackColor = UIStyle.PrimaryColor;
            this.panelAvatar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.panelAvatar.Paint += (s, e) =>
            {
                using (var brush = new SolidBrush(UIStyle.PrimaryColor))
                    e.Graphics.FillEllipse(brush, 0, 0, panelAvatar.Width, panelAvatar.Height);
            };
            this.lblAvatarInitial.ForeColor = Color.White;
            this.lblAvatarInitial.Font = UIStyle.FontBold;
            this.lblAvatarInitial.Text = "U";
            this.lblAvatarInitial.AutoSize = false;
            this.lblAvatarInitial.TextAlign = ContentAlignment.MiddleCenter;
            this.lblAvatarInitial.Dock = DockStyle.Fill;
            this.panelAvatar.Controls.Add(this.lblAvatarInitial);

            this.lblUserName.Font = UIStyle.FontBold;
            this.lblUserName.ForeColor = UIStyle.TextDark;
            this.lblUserName.AutoSize = true;
            this.lblUserName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblUserName.Text = "Nama Pengguna";

            this.lblUserRole.Font = new Font("Segoe UI", 8.5f);
            this.lblUserRole.ForeColor = UIStyle.TextMuted;
            this.lblUserRole.AutoSize = true;
            this.lblUserRole.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblUserRole.Text = "Role";

            this.btnLogout.Text = "Logout";
            this.btnLogout.Size = new Size(90, 34);
            this.btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            UIStyle.StyleDangerButton(this.btnLogout);
            this.btnLogout.Height = 34;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            this.panelHeader.Controls.Add(this.lblPageTitle);
            this.panelHeader.Controls.Add(this.panelAvatar);
            this.panelHeader.Controls.Add(this.lblUserName);
            this.panelHeader.Controls.Add(this.lblUserRole);
            this.panelHeader.Controls.Add(this.btnLogout);

            this.panelHeader.Resize += (s, e) => PositionHeaderRight();
            this.Shown += (s, e) => PositionHeaderRight();

            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelSidebar);
        }

        private void PositionHeaderRight()
        {
            int right = panelHeader.Width - 24;
            btnLogout.Location = new Point(right - btnLogout.Width, 15);
            right = btnLogout.Left - 16;
            panelAvatar.Location = new Point(right - panelAvatar.Width, 13);
            right = panelAvatar.Left - 12;
            lblUserName.Location = new Point(right - lblUserName.Width, 12);
            lblUserRole.Location = new Point(right - lblUserRole.Width, 32);
        }

        private void ConfigNavButton(Button b, string text, int y)
        {
            b.Text = text;
            b.Location = new Point(0, y);
            b.Size = new Size(230, 46);
            UIStyle.StyleSidebarButton(b);
        }
    }
}
