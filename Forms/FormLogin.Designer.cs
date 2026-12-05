using System.Drawing;
using System.Windows.Forms;
using Desktop_Kasir.Data;

namespace Desktop_Kasir.Forms
{
    partial class FormLogin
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

        private Panel panelBrand;
        private Label lblBrandTitle;
        private Label lblBrandSubtitle;
        private Panel panelBrandAccent;
        private Label lblBrandFooter;

        private Panel panelForm;
        private Label lblWelcome;
        private Label lblWelcomeSub;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblError;
        private LinkLabel linkExit;
        private Label lblHintAkun;

        private void InitializeComponent()
        {
            this.panelBrand = new Panel();
            this.panelBrandAccent = new Panel();
            this.lblBrandTitle = new Label();
            this.lblBrandSubtitle = new Label();
            this.lblBrandFooter = new Label();

            this.panelForm = new Panel();
            this.lblWelcome = new Label();
            this.lblWelcomeSub = new Label();
            this.lblUsername = new Label();
            this.txtUsername = new TextBox();
            this.lblPassword = new Label();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.lblError = new Label();
            this.linkExit = new LinkLabel();
            this.lblHintAkun = new Label();

            // ===== Form =====
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(900, 520);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Login - Desktop Kasir";
            this.BackColor = Color.White;
            this.Font = UIStyle.FontRegular;

            // ===== panelBrand =====
            this.panelBrand.Dock = DockStyle.Left;
            this.panelBrand.Width = 380;
            this.panelBrand.BackColor = UIStyle.SidebarColor;

            this.panelBrandAccent.BackColor = UIStyle.SidebarActive;
            this.panelBrandAccent.Location = new Point(60, 150);
            this.panelBrandAccent.Size = new Size(56, 6);

            this.lblBrandTitle.AutoSize = true;
            this.lblBrandTitle.ForeColor = Color.White;
            this.lblBrandTitle.Font = new Font("Segoe UI", 26f, FontStyle.Bold);
            this.lblBrandTitle.Text = "Desktop Kasir";
            this.lblBrandTitle.Location = new Point(58, 185);

            this.lblBrandSubtitle.ForeColor = Color.FromArgb(200, 208, 224);
            this.lblBrandSubtitle.Font = UIStyle.FontRegular;
            this.lblBrandSubtitle.Text = "Aplikasi Kasir & Manajemen Toko\r\nCepat, mudah, dan rapi dalam satu tempat.";
            this.lblBrandSubtitle.Location = new Point(60, 240);
            this.lblBrandSubtitle.Size = new Size(280, 60);

            this.lblBrandFooter.ForeColor = Color.FromArgb(140, 150, 175);
            this.lblBrandFooter.Font = UIStyle.FontRegular;
            this.lblBrandFooter.Text = "© 2026 Desktop Kasir";
            this.lblBrandFooter.Location = new Point(60, 470);
            this.lblBrandFooter.AutoSize = true;

            this.panelBrand.Controls.Add(this.panelBrandAccent);
            this.panelBrand.Controls.Add(this.lblBrandTitle);
            this.panelBrand.Controls.Add(this.lblBrandSubtitle);
            this.panelBrand.Controls.Add(this.lblBrandFooter);

            // ===== panelForm =====
            this.panelForm.Dock = DockStyle.Fill;
            this.panelForm.BackColor = Color.White;
            this.panelForm.Padding = new Padding(70, 60, 70, 40);

            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = UIStyle.FontTitle;
            this.lblWelcome.ForeColor = UIStyle.TextDark;
            this.lblWelcome.Text = "Selamat Datang";
            this.lblWelcome.Location = new Point(70, 70);

            this.lblWelcomeSub.AutoSize = true;
            this.lblWelcomeSub.Font = UIStyle.FontRegular;
            this.lblWelcomeSub.ForeColor = UIStyle.TextMuted;
            this.lblWelcomeSub.Text = "Masuk untuk mulai bertransaksi";
            this.lblWelcomeSub.Location = new Point(72, 108);

            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = UIStyle.FontBold;
            this.lblUsername.ForeColor = UIStyle.TextDark;
            this.lblUsername.Text = "Username";
            this.lblUsername.Location = new Point(72, 165);

            this.txtUsername.Location = new Point(72, 190);
            this.txtUsername.Size = new Size(360, 30);
            UIStyle.StyleTextBox(this.txtUsername);

            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = UIStyle.FontBold;
            this.lblPassword.ForeColor = UIStyle.TextDark;
            this.lblPassword.Text = "Password";
            this.lblPassword.Location = new Point(72, 235);

            this.txtPassword.Location = new Point(72, 260);
            this.txtPassword.Size = new Size(360, 30);
            this.txtPassword.UseSystemPasswordChar = true;
            UIStyle.StyleTextBox(this.txtPassword);
            this.txtPassword.KeyDown += new KeyEventHandler(this.txtPassword_KeyDown);

            this.lblError.AutoSize = true;
            this.lblError.Font = UIStyle.FontRegular;
            this.lblError.ForeColor = UIStyle.DangerColor;
            this.lblError.Location = new Point(72, 298);
            this.lblError.Size = new Size(360, 20);
            this.lblError.Visible = false;

            this.btnLogin.Location = new Point(72, 330);
            this.btnLogin.Size = new Size(360, 42);
            this.btnLogin.Text = "MASUK";
            UIStyle.StylePrimaryButton(this.btnLogin);
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.lblHintAkun.AutoSize = true;
            this.lblHintAkun.Font = new Font("Segoe UI", 8.5f, FontStyle.Italic);
            this.lblHintAkun.ForeColor = UIStyle.TextMuted;
            this.lblHintAkun.Text = "Akun contoh: admin / admin123  atau  kasir / kasir123";
            this.lblHintAkun.Location = new Point(72, 385);

            this.linkExit.AutoSize = true;
            this.linkExit.Font = UIStyle.FontRegular;
            this.linkExit.Text = "Keluar Aplikasi";
            this.linkExit.Location = new Point(72, 420);
            this.linkExit.LinkColor = UIStyle.TextMuted;
            this.linkExit.LinkClicked += new LinkLabelLinkClickedEventHandler(this.linkExit_LinkClicked);

            this.panelForm.Controls.Add(this.lblWelcome);
            this.panelForm.Controls.Add(this.lblWelcomeSub);
            this.panelForm.Controls.Add(this.lblUsername);
            this.panelForm.Controls.Add(this.txtUsername);
            this.panelForm.Controls.Add(this.lblPassword);
            this.panelForm.Controls.Add(this.txtPassword);
            this.panelForm.Controls.Add(this.lblError);
            this.panelForm.Controls.Add(this.btnLogin);
            this.panelForm.Controls.Add(this.lblHintAkun);
            this.panelForm.Controls.Add(this.linkExit);

            this.Controls.Add(this.panelForm);
            this.Controls.Add(this.panelBrand);
        }
    }
}
