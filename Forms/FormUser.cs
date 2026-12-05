using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Desktop_Kasir.Data;

namespace Desktop_Kasir.Forms
{
    public partial class FormUser : Form
    {
        private DataTable _users;
        private int? _editingId = null;

        public FormUser()
        {
            InitializeComponent();
            this.Load += FormUser_Load;
        }

        private void FormUser_Load(object sender, EventArgs e)
        {
            _users = DatabaseHelper.Db.Tables["Users"];
            cboRole.Items.Clear();
            cboRole.Items.Add("Admin");
            cboRole.Items.Add("Kasir");
            cboRole.SelectedIndex = 1;

            RefreshGrid();
            SetFormMode(false);
        }

        private void RefreshGrid(string keyword = "")
        {
            var view = new DataView(_users);
            view.Sort = "Username ASC";
            if (!string.IsNullOrWhiteSpace(keyword))
                view.RowFilter = string.Format("Username LIKE '%{0}%' OR NamaLengkap LIKE '%{0}%'", keyword.Replace("'", "''"));

            var display = new DataTable();
            display.Columns.Add("Id", typeof(int));
            display.Columns.Add("Username", typeof(string));
            display.Columns.Add("Nama Lengkap", typeof(string));
            display.Columns.Add("Role", typeof(string));

            foreach (DataRowView rv in view)
            {
                var row = rv.Row;
                display.Rows.Add(row.Field<int>("Id"), row.Field<string>("Username"),
                    row.Field<string>("NamaLengkap"), row.Field<string>("Role"));
            }

            grid.DataSource = display;
            if (grid.Columns.Count > 0)
                grid.Columns["Id"].Visible = false;

            lblTotal.Text = "Total user: " + _users.Rows.Count;
        }

        private void SetFormMode(bool editing)
        {
            _editingId = null;
            txtUsername.Clear();
            txtPassword.Clear();
            txtNamaLengkap.Clear();
            cboRole.SelectedIndex = 1;
            txtUsername.Enabled = true;
            lblPasswordHint.Visible = false;
            btnSimpan.Text = "Simpan User Baru";
            grid.ClearSelection();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => RefreshGrid(txtSearch.Text);

        private void grid_SelectionChanged(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null || grid.CurrentRow.DataBoundItem == null) return;
            var row = ((DataRowView)grid.CurrentRow.DataBoundItem).Row;
            int id = row.Field<int>("Id");
            var src = _users.Rows.Find(id);
            if (src == null) return;

            _editingId = id;
            txtUsername.Text = src.Field<string>("Username");
            txtUsername.Enabled = false;
            txtPassword.Clear();
            lblPasswordHint.Visible = true;
            txtNamaLengkap.Text = src.Field<string>("NamaLengkap");
            cboRole.SelectedItem = src.Field<string>("Role");
            btnSimpan.Text = "Update User";
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string nama = txtNamaLengkap.Text.Trim();
            string role = cboRole.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(nama) || role == null)
            {
                MessageBox.Show("Username, nama lengkap, dan role wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!_editingId.HasValue && string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Password wajib diisi untuk user baru.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool duplicate = _users.AsEnumerable().Any(r =>
                string.Equals(r.Field<string>("Username"), username, StringComparison.OrdinalIgnoreCase) &&
                (!_editingId.HasValue || r.Field<int>("Id") != _editingId.Value));
            if (duplicate)
            {
                MessageBox.Show("Username sudah digunakan.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_editingId.HasValue)
            {
                var row = _users.Rows.Find(_editingId.Value);
                row["NamaLengkap"] = nama;
                row["Role"] = role;
                if (!string.IsNullOrEmpty(password))
                    row["PasswordHash"] = DatabaseHelper.HashPassword(password);
            }
            else
            {
                int id = DatabaseHelper.GetNextId("Users");
                _users.Rows.Add(id, username, DatabaseHelper.HashPassword(password), nama, role);
            }

            DatabaseHelper.Save();
            RefreshGrid(txtSearch.Text);
            SetFormMode(false);
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (!_editingId.HasValue)
            {
                MessageBox.Show("Pilih user pada tabel terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var target = _users.Rows.Find(_editingId.Value);
            if (target != null && string.Equals(target.Field<string>("Username"), DatabaseHelper.CurrentUsername, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Anda tidak dapat menghapus akun yang sedang digunakan.", "Tidak Diizinkan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Hapus user terpilih?", "Konfirmasi",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                target.Delete();
                DatabaseHelper.Save();
                RefreshGrid(txtSearch.Text);
                SetFormMode(false);
            }
        }

        private void btnBatal_Click(object sender, EventArgs e) => SetFormMode(false);
    }
}
