using System.Drawing;
using System.Windows.Forms;
using Desktop_Kasir.Data;

namespace Desktop_Kasir.Forms
{
    partial class FormUser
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
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblPasswordHint;
        private Label lblNamaLengkap;
        private TextBox txtNamaLengkap;
        private Label lblRole;
        private ComboBox cboRole;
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
            this.lblUsername = new Label();
            this.txtUsername = new TextBox();
            this.lblPassword = new Label();
            this.txtPassword = new TextBox();
            this.lblPasswordHint = new Label();
            this.lblNamaLengkap = new Label();
            this.txtNamaLengkap = new TextBox();
            this.lblRole = new Label();
            this.cboRole = new ComboBox();
            this.btnSimpan = new Button();
            this.btnHapus = new Button();
            this.btnBatal = new Button();

            this.panelRight = new Panel();
            this.grid = new DataGridView();
            this.lblTotal = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();

            // ===== Form =====
            this.ClientSize = new Size(1100, 700);
            this.Text = "Data User";
            this.BackColor = UIStyle.BackgroundColor;
            this.Font = UIStyle.FontRegular;

            // ===== Top bar =====
            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Height = 70;
            this.panelTop.BackColor = Color.White;

            this.lblTitle.Text = "Data User / Pengguna Aplikasi";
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

            this.lblFormTitle.Text = "Form User";
            this.lblFormTitle.Font = UIStyle.FontBold;
            this.lblFormTitle.ForeColor = UIStyle.TextDark;
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Location = new Point(24, 20);

            this.lblUsername.Text = "Username";
            this.lblUsername.Font = UIStyle.FontBold;
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new Point(24, 58);
            this.txtUsername.Location = new Point(24, 82);
            this.txtUsername.Size = new Size(270, 30);
            UIStyle.StyleTextBox(this.txtUsername);

            this.lblPassword.Text = "Password";
            this.lblPassword.Font = UIStyle.FontBold;
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new Point(24, 122);
            this.txtPassword.Location = new Point(24, 146);
            this.txtPassword.Size = new Size(270, 30);
            this.txtPassword.UseSystemPasswordChar = true;
            UIStyle.StyleTextBox(this.txtPassword);

            this.lblPasswordHint.Text = "*Kosongkan jika tidak ingin mengubah password";
            this.lblPasswordHint.Font = new Font("Segoe UI", 8f, FontStyle.Italic);
            this.lblPasswordHint.ForeColor = UIStyle.TextMuted;
            this.lblPasswordHint.AutoSize = true;
            this.lblPasswordHint.Location = new Point(24, 178);
            this.lblPasswordHint.Visible = false;

            this.lblNamaLengkap.Text = "Nama Lengkap";
            this.lblNamaLengkap.Font = UIStyle.FontBold;
            this.lblNamaLengkap.AutoSize = true;
            this.lblNamaLengkap.Location = new Point(24, 200);
            this.txtNamaLengkap.Location = new Point(24, 224);
            this.txtNamaLengkap.Size = new Size(270, 30);
            UIStyle.StyleTextBox(this.txtNamaLengkap);

            this.lblRole.Text = "Role";
            this.lblRole.Font = UIStyle.FontBold;
            this.lblRole.AutoSize = true;
            this.lblRole.Location = new Point(24, 264);
            this.cboRole.Location = new Point(24, 288);
            this.cboRole.Size = new Size(270, 30);
            this.cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboRole.Font = UIStyle.FontRegular;

            this.btnSimpan.Text = "Simpan User Baru";
            this.btnSimpan.Location = new Point(24, 338);
            this.btnSimpan.Size = new Size(270, 40);
            UIStyle.StyleSuccessButton(this.btnSimpan);
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);

            this.btnHapus.Text = "Hapus User Terpilih";
            this.btnHapus.Location = new Point(24, 386);
            this.btnHapus.Size = new Size(270, 40);
            UIStyle.StyleDangerButton(this.btnHapus);
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);

            this.btnBatal.Text = "Batal / Form Baru";
            this.btnBatal.Location = new Point(24, 434);
            this.btnBatal.Size = new Size(270, 40);
            UIStyle.StyleSecondaryButton(this.btnBatal);
            this.btnBatal.Click += new System.EventHandler(this.btnBatal_Click);

            this.panelLeft.Controls.Add(this.lblFormTitle);
            this.panelLeft.Controls.Add(this.lblUsername);
            this.panelLeft.Controls.Add(this.txtUsername);
            this.panelLeft.Controls.Add(this.lblPassword);
            this.panelLeft.Controls.Add(this.txtPassword);
            this.panelLeft.Controls.Add(this.lblPasswordHint);
            this.panelLeft.Controls.Add(this.lblNamaLengkap);
            this.panelLeft.Controls.Add(this.txtNamaLengkap);
            this.panelLeft.Controls.Add(this.lblRole);
            this.panelLeft.Controls.Add(this.cboRole);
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

            this.lblTotal.Text = "Total user: 0";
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
