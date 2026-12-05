using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Desktop_Kasir.Data;

namespace Desktop_Kasir.Forms
{
    public partial class FormBarang : Form
    {
        private DataTable _barang;
        private DataTable _kategori;
        private int? _editingId = null;

        public FormBarang()
        {
            InitializeComponent();
            this.Load += FormBarang_Load;
        }

        private void FormBarang_Load(object sender, EventArgs e)
        {
            _barang = DatabaseHelper.Db.Tables["Barang"];
            _kategori = DatabaseHelper.Db.Tables["Kategori"];

            cboKategori.DisplayMember = "NamaKategori";
            cboKategori.ValueMember = "Id";
            cboKategori.DataSource = _kategori.Copy().DefaultView;

            RefreshGrid();
            SetFormMode(false);
        }

        private void RefreshGrid(string keyword = "")
        {
            var view = new DataView(_barang);
            view.Sort = "NamaBarang ASC";
            if (!string.IsNullOrWhiteSpace(keyword))
                view.RowFilter = string.Format("NamaBarang LIKE '%{0}%' OR Kode LIKE '%{0}%'", keyword.Replace("'", "''"));

            // Buat tabel tampilan gabungan dengan nama kategori
            var display = new DataTable();
            display.Columns.Add("Id", typeof(int));
            display.Columns.Add("Kode", typeof(string));
            display.Columns.Add("Nama Barang", typeof(string));
            display.Columns.Add("Kategori", typeof(string));
            display.Columns.Add("Harga", typeof(string));
            display.Columns.Add("Stok", typeof(int));

            foreach (DataRowView rv in view)
            {
                var row = rv.Row;
                int kategoriId = row.Field<int>("KategoriId");
                var kat = _kategori.AsEnumerable().FirstOrDefault(k => k.Field<int>("Id") == kategoriId);
                string namaKategori = kat != null ? kat.Field<string>("NamaKategori") : "-";
                display.Rows.Add(
                    row.Field<int>("Id"),
                    row.Field<string>("Kode"),
                    row.Field<string>("NamaBarang"),
                    namaKategori,
                    "Rp " + row.Field<decimal>("Harga").ToString("N0"),
                    row.Field<int>("Stok"));
            }

            grid.DataSource = display;
            if (grid.Columns.Count > 0)
                grid.Columns["Id"].Visible = false;

            lblTotal.Text = "Total barang: " + _barang.Rows.Count;
        }

        private void SetFormMode(bool editing)
        {
            _editingId = null;
            txtKode.Clear();
            txtNama.Clear();
            numHarga.Value = 0;
            numStok.Value = 0;
            if (cboKategori.Items.Count > 0) cboKategori.SelectedIndex = 0;
            btnSimpan.Text = "Simpan Barang Baru";
            grid.ClearSelection();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => RefreshGrid(txtSearch.Text);

        private void grid_SelectionChanged(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null || grid.CurrentRow.DataBoundItem == null) return;
            var row = ((DataRowView)grid.CurrentRow.DataBoundItem).Row;
            int id = row.Field<int>("Id");
            var src = _barang.Rows.Find(id);
            if (src == null) return;

            _editingId = id;
            txtKode.Text = src.Field<string>("Kode");
            txtNama.Text = src.Field<string>("NamaBarang");
            numHarga.Value = src.Field<decimal>("Harga");
            numStok.Value = src.Field<int>("Stok");
            cboKategori.SelectedValue = src.Field<int>("KategoriId");
            btnSimpan.Text = "Update Barang";
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            string kode = txtKode.Text.Trim();
            string nama = txtNama.Text.Trim();

            if (string.IsNullOrEmpty(kode) || string.IsNullOrEmpty(nama))
            {
                MessageBox.Show("Kode dan nama barang wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboKategori.SelectedValue == null)
            {
                MessageBox.Show("Silakan pilih kategori terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool duplicate = _barang.AsEnumerable().Any(r =>
                string.Equals(r.Field<string>("Kode"), kode, StringComparison.OrdinalIgnoreCase) &&
                (!_editingId.HasValue || r.Field<int>("Id") != _editingId.Value));
            if (duplicate)
            {
                MessageBox.Show("Kode barang sudah digunakan.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int kategoriId = (int)cboKategori.SelectedValue;

            if (_editingId.HasValue)
            {
                var row = _barang.Rows.Find(_editingId.Value);
                row["Kode"] = kode;
                row["NamaBarang"] = nama;
                row["KategoriId"] = kategoriId;
                row["Harga"] = numHarga.Value;
                row["Stok"] = (int)numStok.Value;
            }
            else
            {
                int id = DatabaseHelper.GetNextId("Barang");
                _barang.Rows.Add(id, kategoriId, kode, nama, numHarga.Value, (int)numStok.Value);
            }

            DatabaseHelper.Save();
            RefreshGrid(txtSearch.Text);
            SetFormMode(false);
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (!_editingId.HasValue)
            {
                MessageBox.Show("Pilih barang pada tabel terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool dipakai = DatabaseHelper.Db.Tables["TransaksiDetail"].AsEnumerable()
                .Any(r => r.Field<int>("BarangId") == _editingId.Value);
            if (dipakai)
            {
                MessageBox.Show("Barang tidak dapat dihapus karena sudah pernah terjual (ada di riwayat transaksi).",
                    "Tidak Diizinkan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Hapus barang terpilih?", "Konfirmasi",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                var row = _barang.Rows.Find(_editingId.Value);
                row.Delete();
                DatabaseHelper.Save();
                RefreshGrid(txtSearch.Text);
                SetFormMode(false);
            }
        }

        private void btnBatal_Click(object sender, EventArgs e) => SetFormMode(false);
    }
}
