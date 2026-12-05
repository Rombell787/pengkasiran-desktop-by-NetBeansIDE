using System.Drawing;
using System.Windows.Forms;
using Desktop_Kasir.Data;

namespace Desktop_Kasir.Forms
{
    partial class FormBarang
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private Panel panelTop;
        private Label lblTitle;
        private TextBox txtSearch;

        private Panel panelLeft;
        private Label lblFormTitle;
        private Label lblKode;
        private TextBox txtKode;
        private Label lblNama;
        private TextBox txtNama;
        private Label lblKategori;
        private ComboBox cboKategori;
        private Label lblHarga;
        private NumericUpDown numHarga;
        private Label lblStok;
        private NumericUpDown numStok;
        private Button btnSimpan;
        private Button btnHapus;
        private Button btnBatal;

        private Panel panelRight;
        private DataGridView grid;
        private Label lblTotal;

        private void InitializeComponent()
        {
            this.panelTop = new Panel();
            this.lblTitle = new Label();
            this.txtSearch = new TextBox();

            this.panelLeft = new Panel();
            this.lblFormTitle = new Label();
            this.lblKode = new Label();
            this.txtKode = new TextBox();
            this.lblNama = new Label();
            this.txtNama = new TextBox();
            this.lblKategori = new Label();
            this.cboKategori = new ComboBox();
            this.lblHarga = new Label();
            this.numHarga = new NumericUpDown();
            this.lblStok = new Label();
            this.numStok = new NumericUpDown();
            this.btnSimpan = new Button();
            this.btnHapus = new Button();
            this.btnBatal = new Button();

            this.panelRight = new Panel();
            this.grid = new DataGridView();
            this.lblTotal = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.numHarga)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();

            // ===== Form =====
            this.ClientSize = new Size(1100, 700);
            this.Text = "Data Barang";
            this.BackColor = UIStyle.BackgroundColor;
            this.Font = UIStyle.FontRegular;

            // ===== Top bar =====
            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Height = 70;
            this.panelTop.BackColor = Color.White;

            this.lblTitle.Text = "Data Barang";
            this.lblTitle.Font = UIStyle.FontHeading;
            this.lblTitle.ForeColor = UIStyle.TextDark;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(24, 22);

            var lblSearchHint = new Label
            {
                Text = "Cari:",
                Location = new Point(770, 26),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                ForeColor = UIStyle.TextMuted
            };
            this.txtSearch.Location = new Point(810, 20);
            this.txtSearch.Size = new Size(260, 30);
            this.txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            UIStyle.StyleTextBox(this.txtSearch);
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(lblSearchHint);
            this.panelTop.Controls.Add(this.txtSearch);

            // ===== Left form panel =====
            this.panelLeft.Dock = DockStyle.Left;
            this.panelLeft.Width = 320;
            this.panelLeft.BackColor = Color.White;

            this.lblFormTitle.Text = "Form Barang";
            this.lblFormTitle.Font = UIStyle.FontBold;
            this.lblFormTitle.ForeColor = UIStyle.TextDark;
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Location = new Point(24, 20);

            this.lblKode.Text = "Kode Barang";
            this.lblKode.Font = UIStyle.FontBold;
            this.lblKode.AutoSize = true;
            this.lblKode.Location = new Point(24, 58);
            this.txtKode.Location = new Point(24, 82);
            this.txtKode.Size = new Size(270, 30);
            UIStyle.StyleTextBox(this.txtKode);

            this.lblNama.Text = "Nama Barang";
            this.lblNama.Font = UIStyle.FontBold;
            this.lblNama.AutoSize = true;
            this.lblNama.Location = new Point(24, 122);
            this.txtNama.Location = new Point(24, 146);
            this.txtNama.Size = new Size(270, 30);
            UIStyle.StyleTextBox(this.txtNama);

            this.lblKategori.Text = "Kategori";
            this.lblKategori.Font = UIStyle.FontBold;
            this.lblKategori.AutoSize = true;
            this.lblKategori.Location = new Point(24, 186);
            this.cboKategori.Location = new Point(24, 210);
            this.cboKategori.Size = new Size(270, 30);
            this.cboKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboKategori.Font = UIStyle.FontRegular;

            this.lblHarga.Text = "Harga (Rp)";
            this.lblHarga.Font = UIStyle.FontBold;
            this.lblHarga.AutoSize = true;
            this.lblHarga.Location = new Point(24, 250);
            this.numHarga.Location = new Point(24, 274);
            this.numHarga.Size = new Size(270, 30);
            this.numHarga.Maximum = 100000000;
            this.numHarga.ThousandsSeparator = true;
            this.numHarga.Font = UIStyle.FontRegular;

            this.lblStok.Text = "Stok";
            this.lblStok.Font = UIStyle.FontBold;
            this.lblStok.AutoSize = true;
            this.lblStok.Location = new Point(24, 314);
            this.numStok.Location = new Point(24, 338);
            this.numStok.Size = new Size(270, 30);
            this.numStok.Maximum = 1000000;
            this.numStok.Font = UIStyle.FontRegular;

            this.btnSimpan.Text = "Simpan Barang Baru";
            this.btnSimpan.Location = new Point(24, 388);
            this.btnSimpan.Size = new Size(270, 40);
            UIStyle.StyleSuccessButton(this.btnSimpan);
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);

            this.btnHapus.Text = "Hapus Barang Terpilih";
            this.btnHapus.Location = new Point(24, 436);
            this.btnHapus.Size = new Size(270, 40);
            UIStyle.StyleDangerButton(this.btnHapus);
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);

            this.btnBatal.Text = "Batal / Form Baru";
            this.btnBatal.Location = new Point(24, 484);
            this.btnBatal.Size = new Size(270, 40);
            UIStyle.StyleSecondaryButton(this.btnBatal);
            this.btnBatal.Click += new System.EventHandler(this.btnBatal_Click);

            this.panelLeft.Controls.Add(this.lblFormTitle);
            this.panelLeft.Controls.Add(this.lblKode);
            this.panelLeft.Controls.Add(this.txtKode);
            this.panelLeft.Controls.Add(this.lblNama);
            this.panelLeft.Controls.Add(this.txtNama);
            this.panelLeft.Controls.Add(this.lblKategori);
            this.panelLeft.Controls.Add(this.cboKategori);
            this.panelLeft.Controls.Add(this.lblHarga);
            this.panelLeft.Controls.Add(this.numHarga);
            this.panelLeft.Controls.Add(this.lblStok);
            this.panelLeft.Controls.Add(this.numStok);
            this.panelLeft.Controls.Add(this.btnSimpan);
            this.panelLeft.Controls.Add(this.btnHapus);
            this.panelLeft.Controls.Add(this.btnBatal);

            // ===== Right grid panel =====
            this.panelRight.Dock = DockStyle.Fill;
            this.panelRight.BackColor = UIStyle.BackgroundColor;

            this.grid.Location = new Point(24, 24);
            this.grid.Size = new Size(700, 560);
            this.grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            UIStyle.StyleGrid(this.grid);
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);

            this.lblTotal.Text = "Total barang: 0";
            this.lblTotal.ForeColor = UIStyle.TextMuted;
            this.lblTotal.AutoSize = true;
            this.lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.lblTotal.Location = new Point(24, 594);

            this.panelRight.Controls.Add(this.grid);
            this.panelRight.Controls.Add(this.lblTotal);
            this.panelRight.Resize += (s, e) =>
            {
                this.grid.Size = new Size(this.panelRight.Width - 48, this.panelRight.Height - 80);
                this.lblTotal.Location = new Point(24, this.panelRight.Height - 34);
            };

            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelTop);

            ((System.ComponentModel.ISupportInitialize)(this.numHarga)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
        }
    }
}
