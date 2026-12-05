using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Desktop_Kasir.Data;

namespace Desktop_Kasir.Forms
{
    public partial class FormKategori : Form
    {
        private DataTable _kategori;
        private int? _editingId = null;

        public FormKategori()
        {
            InitializeComponent();
            this.Load += FormKategori_Load;
        }

        private void FormKategori_Load(object sender, EventArgs e)
        {
            _kategori = DatabaseHelper.Db.Tables["Kategori"];
            RefreshGrid();
            SetFormMode(false);
        }

        private void RefreshGrid(string keyword = "")
        {
            DataView view = _kategori.DefaultView;
            view.Sort = "NamaKategori ASC";
            if (!string.IsNullOrWhiteSpace(keyword))
                view.RowFilter = string.Format("NamaKategori LIKE '%{0}%'", keyword.Replace("'", "''"));
            else
                view.RowFilter = "";

            grid.DataSource = view;
            if (grid.Columns.Count > 0)
            {
                grid.Columns["Id"].Visible = false;
                grid.Columns["NamaKategori"].HeaderText = "Nama Kategori";
            }
            lblTotal.Text = "Total kategori: " + _kategori.Rows.Count;
        }

        private void SetFormMode(bool editing)
        {
            _editingId = null;
            txtNama.Clear();
            btnSimpan.Text = "Simpan Kategori Baru";
            grid.ClearSelection();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshGrid(txtSearch.Text);
        }

        private void grid_SelectionChanged(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null || grid.CurrentRow.DataBoundItem == null) return;
            var row = ((DataRowView)grid.CurrentRow.DataBoundItem).Row;
            _editingId = row.Field<int>("Id");
            txtNama.Text = row.Field<string>("NamaKategori");
            btnSimpan.Text = "Update Kategori";
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            string nama = txtNama.Text.Trim();
            if (string.IsNullOrEmpty(nama))
            {
                MessageBox.Show("Nama kategori tidak boleh kosong.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool duplicate = _kategori.AsEnumerable().Any(r =>
                string.Equals(r.Field<string>("NamaKategori"), nama, StringComparison.OrdinalIgnoreCase) &&
                (!_editingId.HasValue || r.Field<int>("Id") != _editingId.Value));
            if (duplicate)
            {
                MessageBox.Show("Nama kategori sudah ada.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_editingId.HasValue)
            {
                var row = _kategori.Rows.Find(_editingId.Value);
                row["NamaKategori"] = nama;
            }
            else
            {
                int id = DatabaseHelper.GetNextId("Kategori");
                _kategori.Rows.Add(id, nama);
            }

            DatabaseHelper.Save();
            RefreshGrid(txtSearch.Text);
            SetFormMode(false);
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (!_editingId.HasValue)
            {
                MessageBox.Show("Pilih kategori pada tabel terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool dipakai = DatabaseHelper.Db.Tables["Barang"].AsEnumerable()
                .Any(r => r.Field<int>("KategoriId") == _editingId.Value);
            if (dipakai)
            {
                MessageBox.Show("Kategori tidak dapat dihapus karena masih digunakan oleh data barang.",
                    "Tidak Diizinkan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Hapus kategori terpilih?", "Konfirmasi",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                var row = _kategori.Rows.Find(_editingId.Value);
                row.Delete();
                DatabaseHelper.Save();
                RefreshGrid(txtSearch.Text);
                SetFormMode(false);
            }
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            SetFormMode(false);
        }
    }
}
