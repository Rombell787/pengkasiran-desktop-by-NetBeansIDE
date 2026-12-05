using System.Drawing;
using System.Windows.Forms;
using Desktop_Kasir.Data;

namespace Desktop_Kasir.Forms
{
    partial class FormLaporan
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private Panel panelTop;
        private Label lblTitle;
        private Label lblDari;
        private DateTimePicker dtpDari;
        private Label lblSampai;
        private DateTimePicker dtpSampai;
        private Button btnTampilkan;
        private Button btnCetak;

        private Panel panelBody;
        private DataGridView grid;
        private Label lblRingkasan;
        private Button btnDetail;

        private void InitializeComponent()
        {
            this.panelTop = new Panel();
            this.lblTitle = new Label();
            this.lblDari = new Label();
            this.dtpDari = new DateTimePicker();
            this.lblSampai = new Label();
            this.dtpSampai = new DateTimePicker();
            this.btnTampilkan = new Button();
            this.btnCetak = new Button();

            this.panelBody = new Panel();
            this.grid = new DataGridView();
            this.lblRingkasan = new Label();
            this.btnDetail = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();

            // ===== Form =====
            this.ClientSize = new Size(1150, 700);
            this.Text = "Laporan Penjualan";
            this.BackColor = UIStyle.BackgroundColor;
            this.Font = UIStyle.FontRegular;

            // ===== Top =====
            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Height = 110;
            this.panelTop.BackColor = Color.White;

            this.lblTitle.Text = "Laporan Penjualan";
            this.lblTitle.Font = UIStyle.FontHeading;
            this.lblTitle.ForeColor = UIStyle.TextDark;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(24, 16);

            this.lblDari.Text = "Dari Tanggal";
            this.lblDari.Font = UIStyle.FontBold;
            this.lblDari.AutoSize = true;
            this.lblDari.Location = new Point(24, 56);
            this.dtpDari.Location = new Point(24, 78);
            this.dtpDari.Size = new Size(170, 30);
            this.dtpDari.Format = DateTimePickerFormat.Short;
            this.dtpDari.Font = UIStyle.FontRegular;

            this.lblSampai.Text = "Sampai Tanggal";
            this.lblSampai.Font = UIStyle.FontBold;
            this.lblSampai.AutoSize = true;
            this.lblSampai.Location = new Point(214, 56);
            this.dtpSampai.Location = new Point(214, 78);
            this.dtpSampai.Size = new Size(170, 30);
            this.dtpSampai.Format = DateTimePickerFormat.Short;
            this.dtpSampai.Font = UIStyle.FontRegular;

            this.btnTampilkan.Text = "Tampilkan";
            this.btnTampilkan.Location = new Point(404, 76);
            this.btnTampilkan.Size = new Size(130, 36);
            UIStyle.StylePrimaryButton(this.btnTampilkan);
            this.btnTampilkan.Click += new System.EventHandler(this.btnTampilkan_Click);

            this.btnCetak.Text = "🖨  Cetak Laporan";
            this.btnCetak.Location = new Point(950, 76);
            this.btnCetak.Size = new Size(176, 36);
            this.btnCetak.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            UIStyle.StyleSuccessButton(this.btnCetak);
            this.btnCetak.Click += new System.EventHandler(this.btnCetak_Click);

            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.lblDari);
            this.panelTop.Controls.Add(this.dtpDari);
            this.panelTop.Controls.Add(this.lblSampai);
            this.panelTop.Controls.Add(this.dtpSampai);
            this.panelTop.Controls.Add(this.btnTampilkan);
            this.panelTop.Controls.Add(this.btnCetak);

            // ===== Body =====
            this.panelBody.Dock = DockStyle.Fill;
            this.panelBody.BackColor = UIStyle.BackgroundColor;
            this.panelBody.Padding = new Padding(24);

            this.grid.Location = new Point(24, 24);
            this.grid.Size = new Size(1100, 500);
            this.grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            UIStyle.StyleGrid(this.grid);

            this.lblRingkasan.Text = "Jumlah Transaksi: 0   |   Total Pendapatan: Rp 0";
            this.lblRingkasan.Font = UIStyle.FontBold;
            this.lblRingkasan.ForeColor = UIStyle.TextDark;
            this.lblRingkasan.AutoSize = true;
            this.lblRingkasan.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.lblRingkasan.Location = new Point(24, 536);

            this.btnDetail.Text = "Lihat Detail Transaksi";
            this.btnDetail.Size = new Size(190, 38);
            this.btnDetail.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            UIStyle.StyleSecondaryButton(this.btnDetail);
            this.btnDetail.Click += new System.EventHandler(this.btnDetail_Click);

            this.panelBody.Controls.Add(this.grid);
            this.panelBody.Controls.Add(this.lblRingkasan);
            this.panelBody.Controls.Add(this.btnDetail);

            this.panelBody.Resize += (s, e) =>
            {
                this.grid.Size = new Size(this.panelBody.Width - 48, this.panelBody.Height - 128);
                this.lblRingkasan.Location = new Point(24, this.panelBody.Height - 84);
                this.btnDetail.Location = new Point(this.panelBody.Width - 24 - this.btnDetail.Width, this.panelBody.Height - 88);
            };

            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelTop);

            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
        }
    }
}
