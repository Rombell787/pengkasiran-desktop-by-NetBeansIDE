using System;
using System.Data;
using System.Windows.Forms;
using Desktop_Kasir.Data;

namespace Desktop_Kasir.Forms
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            this.AcceptButton = btnLogin;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Username dan password wajib diisi.";
                lblError.Visible = true;
                return;
            }

            DataRow user;
            if (DatabaseHelper.ValidateLogin(username, password, out user))
            {
                DatabaseHelper.CurrentUsername = user.Field<string>("Username");
                DatabaseHelper.CurrentNamaLengkap = user.Field<string>("NamaLengkap");
                DatabaseHelper.CurrentRole = user.Field<string>("Role");

                this.Hide();
                var menu = new FormMenuUtama();
                menu.FormClosed += (s2, e2) =>
                {
                    // Kembali ke login setelah logout / aplikasi ditutup
                    txtUsername.Clear();
                    txtPassword.Clear();
                    lblError.Visible = false;
                    this.Show();
                };
                menu.Show();
            }
            else
            {
                lblError.Text = "Username atau password salah.";
                lblError.Visible = true;
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void linkExit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Application.Exit();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnLogin_Click(sender, e);
            }
        }
    }
}
