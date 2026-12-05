using System.Drawing;
using System.Windows.Forms;
using Desktop_Kasir.Data;

namespace Desktop_Kasir.Forms
{
    partial class FormKategori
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
        private Label lblNama;
        private TextBox txtNama;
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
            this.lblNama = new Label();
            this.txtNama = new TextBox();
            this.btnSimpan = new Button();
            this.btnHapus = new Button();
            this.btnBatal = new Button();

            this.panelRight = new Panel();
            this.grid = new DataGridView();
            this.lblTotal = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();

            // ===== Form =====
            this.ClientSize = new Size(1050, 680);
            this.Text = "Data Kategori";
            this.BackColor = UIStyle.BackgroundColor;
            this.Font = UIStyle.FontRegular;

            // ===== Top bar =====
            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Height = 70;
            this.panelTop.BackColor = Color.White;
            this.panelTop.Padding = new Padding(24, 0, 24, 0);

            this.lblTitle.Text = "Data Kategori Barang";
            this.lblTitle.Font = UIStyle.FontHeading;
            this.lblTitle.ForeColor = UIStyle.TextDark;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(24, 22);

            this.txtSearch.Location = new Point(760, 20);
            this.txtSearch.Size = new Size(260, 30);
            this.txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            UIStyle.StyleTextBox(this.txtSearch);
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            var lblSearchHint = new Label
            {
                Text = "Cari:",
                Location = new Point(720, 26),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                ForeColor = UIStyle.TextMuted
            };

            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(lblSearchHint);
            this.panelTop.Controls.Add(this.txtSearch);

            // ===== Left form panel =====
            this.panelLeft.Dock = DockStyle.Left;
            this.panelLeft.Width = 320;
            this.panelLeft.BackColor = Color.White;
            this.panelLeft.Padding = new Padding(24, 24, 24, 24);

            this.lblFormTitle.Text = "Form Kategori";
            this.lblFormTitle.Font = UIStyle.FontBold;
            this.lblFormTitle.ForeColor = UIStyle.TextDark;
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Location = new Point(24, 20);

            this.lblNama.Text = "Nama Kategori";
            this.lblNama.Font = UIStyle.FontBold;
            this.lblNama.ForeColor = UIStyle.TextDark;
            this.lblNama.AutoSize = true;
            this.lblNama.Location = new Point(24, 60);

            this.txtNama.Location = new Point(24, 84);
            this.txtNama.Size = new Size(270, 30);
            UIStyle.StyleTextBox(this.txtNama);

            this.btnSimpan.Text = "Simpan Kategori Baru";
            this.btnSimpan.Location = new Point(24, 134);
            this.btnSimpan.Size = new Size(270, 40);
            UIStyle.StyleSuccessButton(this.btnSimpan);
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);

            this.btnHapus.Text = "Hapus Kategori Terpilih";
            this.btnHapus.Location = new Point(24, 182);
            this.btnHapus.Size = new Size(270, 40);
            UIStyle.StyleDangerButton(this.btnHapus);
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);

            this.btnBatal.Text = "Batal / Form Baru";
            this.btnBatal.Location = new Point(24, 230);
            this.btnBatal.Size = new Size(270, 40);
            UIStyle.StyleSecondaryButton(this.btnBatal);
            this.btnBatal.Click += new System.EventHandler(this.btnBatal_Click);

            this.panelLeft.Controls.Add(this.lblFormTitle);
            this.panelLeft.Controls.Add(this.lblNama);
            this.panelLeft.Controls.Add(this.txtNama);
            this.panelLeft.Controls.Add(this.btnSimpan);
            this.panelLeft.Controls.Add(this.btnHapus);
            this.panelLeft.Controls.Add(this.btnBatal);

            // ===== Right grid panel =====
            this.panelRight.Dock = DockStyle.Fill;
            this.panelRight.BackColor = UIStyle.BackgroundColor;
            this.panelRight.Padding = new Padding(24);

            this.grid.Location = new Point(24, 24);
            this.grid.Size = new Size(660, 560);
            this.grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            UIStyle.StyleGrid(this.grid);
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);

            this.lblTotal.Text = "Total kategori: 0";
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

            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
        }
    }
}
