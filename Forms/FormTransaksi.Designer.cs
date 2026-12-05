using System.Drawing;
using System.Windows.Forms;
using Desktop_Kasir.Data;

namespace Desktop_Kasir.Forms
{
    partial class FormTransaksi
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private Panel panelTop;
        private Label lblTitle;

        private Panel panelLeft;
        private Label lblBarangTitle;
        private TextBox txtSearchBarang;
        private DataGridView gridBarang;
        private Label lblQty;
        private NumericUpDown numQty;
        private Button btnTambahKeranjang;

        private Panel panelRight;
        private Label lblCartTitle;
        private DataGridView gridCart;
        private Button btnHapusItem;
        private Button btnKosongkan;
        private Panel panelSummary;
        private Label lblTotalLabel;
        private Label lblTotalValue;
        private Label lblBayarLabel;
        private TextBox txtBayar;
        private Label lblKembalianLabel;
        private Label lblKembalianValue;
        private Button btnProsesCetak;

        private void InitializeComponent()
        {
            this.panelTop = new Panel();
            this.lblTitle = new Label();

            this.panelLeft = new Panel();
            this.lblBarangTitle = new Label();
            this.txtSearchBarang = new TextBox();
            this.gridBarang = new DataGridView();
            this.lblQty = new Label();
            this.numQty = new NumericUpDown();
            this.btnTambahKeranjang = new Button();

            this.panelRight = new Panel();
            this.lblCartTitle = new Label();
            this.gridCart = new DataGridView();
            this.btnHapusItem = new Button();
            this.btnKosongkan = new Button();
            this.panelSummary = new Panel();
            this.lblTotalLabel = new Label();
            this.lblTotalValue = new Label();
            this.lblBayarLabel = new Label();
            this.txtBayar = new TextBox();
            this.lblKembalianLabel = new Label();
            this.lblKembalianValue = new Label();
            this.btnProsesCetak = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.gridBarang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridCart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).BeginInit();

            // ===== Form =====
            this.ClientSize = new Size(1300, 760);
            this.Text = "Transaksi Penjualan";
            this.BackColor = UIStyle.BackgroundColor;
            this.Font = UIStyle.FontRegular;

            // ===== Top =====
            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Height = 60;
            this.panelTop.BackColor = Color.White;
            this.lblTitle.Text = "Transaksi Penjualan (Kasir)";
            this.lblTitle.Font = UIStyle.FontHeading;
            this.lblTitle.ForeColor = UIStyle.TextDark;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(24, 18);
            this.panelTop.Controls.Add(this.lblTitle);

            // ===== Left: daftar barang =====
            this.panelLeft.Dock = DockStyle.Left;
            this.panelLeft.Width = 680;
            this.panelLeft.BackColor = UIStyle.BackgroundColor;
            this.panelLeft.Padding = new Padding(20);

            this.lblBarangTitle.Text = "Daftar Barang";
            this.lblBarangTitle.Font = UIStyle.FontBold;
            this.lblBarangTitle.ForeColor = UIStyle.TextDark;
            this.lblBarangTitle.AutoSize = true;
            this.lblBarangTitle.Location = new Point(20, 16);

            var lblSearchBarangHint = new Label
            {
                Text = "Cari nama atau kode barang:",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = UIStyle.TextMuted,
                AutoSize = true,
                Location = new Point(20, 44)
            };

            this.txtSearchBarang.Location = new Point(20, 62);
            this.txtSearchBarang.Size = new Size(620, 30);
            UIStyle.StyleTextBox(this.txtSearchBarang);
            this.txtSearchBarang.TextChanged += new System.EventHandler(this.txtSearchBarang_TextChanged);

            this.gridBarang.Location = new Point(20, 104);
            this.gridBarang.Size = new Size(620, 500);
            this.gridBarang.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            UIStyle.StyleGrid(this.gridBarang);

            this.lblQty.Text = "Qty:";
            this.lblQty.Font = UIStyle.FontBold;
            this.lblQty.AutoSize = true;
            this.lblQty.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.lblQty.Location = new Point(20, 600);

            this.numQty.Location = new Point(60, 596);
            this.numQty.Size = new Size(80, 30);
            this.numQty.Minimum = 1;
            this.numQty.Maximum = 10000;
            this.numQty.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.numQty.Font = UIStyle.FontRegular;

            this.btnTambahKeranjang.Text = "+ Tambah ke Keranjang";
            this.btnTambahKeranjang.Location = new Point(160, 594);
            this.btnTambahKeranjang.Size = new Size(250, 38);
            this.btnTambahKeranjang.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            UIStyle.StylePrimaryButton(this.btnTambahKeranjang);
            this.btnTambahKeranjang.Click += new System.EventHandler(this.btnTambahKeranjang_Click);

            this.panelLeft.Controls.Add(this.lblBarangTitle);
            this.panelLeft.Controls.Add(lblSearchBarangHint);
            this.panelLeft.Controls.Add(this.txtSearchBarang);
            this.panelLeft.Controls.Add(this.gridBarang);
            this.panelLeft.Controls.Add(this.lblQty);
            this.panelLeft.Controls.Add(this.numQty);
            this.panelLeft.Controls.Add(this.btnTambahKeranjang);
            this.panelLeft.Resize += (s, e) =>
            {
                int w = this.panelLeft.Width - 40;
                this.txtSearchBarang.Width = w;
                this.gridBarang.Size = new Size(w, this.panelLeft.Height - 176);
                this.lblQty.Location = new Point(20, this.panelLeft.Height - 66);
                this.numQty.Location = new Point(60, this.panelLeft.Height - 70);
                this.btnTambahKeranjang.Location = new Point(160, this.panelLeft.Height - 72);
            };

            // ===== Right: keranjang & pembayaran =====
            this.panelRight.Dock = DockStyle.Fill;
            this.panelRight.BackColor = Color.White;
            this.panelRight.Padding = new Padding(20);

            this.lblCartTitle.Text = "Keranjang Belanja";
            this.lblCartTitle.Font = UIStyle.FontBold;
            this.lblCartTitle.ForeColor = UIStyle.TextDark;
            this.lblCartTitle.AutoSize = true;
            this.lblCartTitle.Location = new Point(20, 16);

            this.gridCart.Location = new Point(20, 48);
            this.gridCart.Size = new Size(560, 260);
            this.gridCart.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            UIStyle.StyleGrid(this.gridCart);

            this.btnHapusItem.Text = "Hapus Item";
            this.btnHapusItem.Location = new Point(20, 318);
            this.btnHapusItem.Size = new Size(180, 36);
            this.btnHapusItem.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            UIStyle.StyleDangerButton(this.btnHapusItem);
            this.btnHapusItem.Click += new System.EventHandler(this.btnHapusItem_Click);

            this.btnKosongkan.Text = "Kosongkan Keranjang";
            this.btnKosongkan.Location = new Point(210, 318);
            this.btnKosongkan.Size = new Size(200, 36);
            this.btnKosongkan.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            UIStyle.StyleSecondaryButton(this.btnKosongkan);
            this.btnKosongkan.Click += new System.EventHandler(this.btnKosongkan_Click);

            this.panelSummary.Location = new Point(20, 370);
            this.panelSummary.Size = new Size(560, 260);
            this.panelSummary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.panelSummary.BackColor = UIStyle.BackgroundColor;
            this.panelSummary.Paint += (s, e) =>
            {
                using (var pen = new Pen(UIStyle.BorderColor))
                    e.Graphics.DrawRectangle(pen, 0, 0, panelSummary.Width - 1, panelSummary.Height - 1);
            };

            this.lblTotalLabel.Text = "TOTAL BELANJA";
            this.lblTotalLabel.Font = UIStyle.FontBold;
            this.lblTotalLabel.ForeColor = UIStyle.TextMuted;
            this.lblTotalLabel.AutoSize = true;
            this.lblTotalLabel.Location = new Point(20, 18);

            this.lblTotalValue.Text = "Rp 0";
            this.lblTotalValue.Font = new Font("Segoe UI", 22f, FontStyle.Bold);
            this.lblTotalValue.ForeColor = UIStyle.PrimaryColor;
            this.lblTotalValue.AutoSize = true;
            this.lblTotalValue.Location = new Point(20, 40);

            this.lblBayarLabel.Text = "Jumlah Bayar (Rp)";
            this.lblBayarLabel.Font = UIStyle.FontBold;
            this.lblBayarLabel.ForeColor = UIStyle.TextDark;
            this.lblBayarLabel.AutoSize = true;
            this.lblBayarLabel.Location = new Point(20, 100);

            this.txtBayar.Location = new Point(20, 124);
            this.txtBayar.Size = new Size(300, 34);
            this.txtBayar.Font = new Font("Segoe UI", 13f);
            UIStyle.StyleTextBox(this.txtBayar);
            this.txtBayar.TextChanged += new System.EventHandler(this.txtBayar_TextChanged);

            this.lblKembalianLabel.Text = "KEMBALIAN";
            this.lblKembalianLabel.Font = UIStyle.FontBold;
            this.lblKembalianLabel.ForeColor = UIStyle.TextMuted;
            this.lblKembalianLabel.AutoSize = true;
            this.lblKembalianLabel.Location = new Point(20, 172);

            this.lblKembalianValue.Text = "Rp 0";
            this.lblKembalianValue.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            this.lblKembalianValue.ForeColor = UIStyle.SuccessColor;
            this.lblKembalianValue.AutoSize = true;
            this.lblKembalianValue.Location = new Point(20, 194);

            this.btnProsesCetak.Text = "PROSES & CETAK STRUK";
            this.btnProsesCetak.Location = new Point(340, 124);
            this.btnProsesCetak.Size = new Size(200, 90);
            UIStyle.StyleSuccessButton(this.btnProsesCetak);
            this.btnProsesCetak.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            this.btnProsesCetak.Click += new System.EventHandler(this.btnProsesCetak_Click);

            this.panelSummary.Controls.Add(this.lblTotalLabel);
            this.panelSummary.Controls.Add(this.lblTotalValue);
            this.panelSummary.Controls.Add(this.lblBayarLabel);
            this.panelSummary.Controls.Add(this.txtBayar);
            this.panelSummary.Controls.Add(this.lblKembalianLabel);
            this.panelSummary.Controls.Add(this.lblKembalianValue);
            this.panelSummary.Controls.Add(this.btnProsesCetak);

            this.panelRight.Controls.Add(this.lblCartTitle);
            this.panelRight.Controls.Add(this.gridCart);
            this.panelRight.Controls.Add(this.btnHapusItem);
            this.panelRight.Controls.Add(this.btnKosongkan);
            this.panelRight.Controls.Add(this.panelSummary);

            this.panelRight.Resize += (s, e) =>
            {
                int w = this.panelRight.Width - 40;
                this.gridCart.Width = w;
                this.panelSummary.Width = w;
            };

            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelTop);

            ((System.ComponentModel.ISupportInitialize)(this.gridBarang)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridCart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).EndInit();
        }
    }
}
