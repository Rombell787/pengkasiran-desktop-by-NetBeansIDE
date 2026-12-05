using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using Desktop_Kasir.Data;

namespace Desktop_Kasir.Forms
{
    public partial class FormTransaksi : Form
    {
        private DataTable _barang;
        private DataTable _cart;

        private string _lastNoTransaksi;
        private DateTime _lastTanggal;
        private decimal _lastTotal, _lastBayar, _lastKembalian;
        private DataTable _lastDetail;

        public FormTransaksi()
        {
            InitializeComponent();
            this.Load += FormTransaksi_Load;
        }

        private void FormTransaksi_Load(object sender, EventArgs e)
        {
            _barang = DatabaseHelper.Db.Tables["Barang"];

            _cart = new DataTable();
            _cart.Columns.Add("BarangId", typeof(int));
            _cart.Columns.Add("Nama", typeof(string));
            _cart.Columns.Add("Harga", typeof(decimal));
            _cart.Columns.Add("Qty", typeof(int));
            _cart.Columns.Add("Subtotal", typeof(decimal));

            gridCart.DataSource = _cart;

            RefreshBarangGrid();
            RefreshCartGrid();
            numQty.Value = 1;
            UpdateTotals();
        }

        private void RefreshBarangGrid(string keyword = "")
        {
            var view = new DataView(_barang);
            view.Sort = "NamaBarang ASC";
            if (!string.IsNullOrWhiteSpace(keyword))
                view.RowFilter = string.Format("NamaBarang LIKE '%{0}%' OR Kode LIKE '%{0}%'", keyword.Replace("'", "''"));

            var display = new DataTable();
            display.Columns.Add("Id", typeof(int));
            display.Columns.Add("Kode", typeof(string));
            display.Columns.Add("Nama Barang", typeof(string));
            display.Columns.Add("Harga", typeof(string));
            display.Columns.Add("Stok", typeof(int));

            foreach (DataRowView rv in view)
            {
                var row = rv.Row;
                display.Rows.Add(row.Field<int>("Id"), row.Field<string>("Kode"), row.Field<string>("NamaBarang"),
                    "Rp " + row.Field<decimal>("Harga").ToString("N0"), row.Field<int>("Stok"));
            }
            gridBarang.DataSource = display;
            if (gridBarang.Columns.Count > 0)
                gridBarang.Columns["Id"].Visible = false;
        }

        private void RefreshCartGrid()
        {
            gridCart.Refresh();
            if (gridCart.Columns.Count > 0)
            {
                gridCart.Columns["BarangId"].Visible = false;
                gridCart.Columns["Nama"].HeaderText = "Nama Barang";
                gridCart.Columns["Harga"].DefaultCellStyle.Format = "N0";
                gridCart.Columns["Subtotal"].DefaultCellStyle.Format = "N0";
            }
        }

        private void UpdateTotals()
        {
            decimal total = _cart.AsEnumerable().Sum(r => r.Field<decimal>("Subtotal"));
            lblTotalValue.Text = "Rp " + total.ToString("N0");
            HitungKembalian();
        }

        private void HitungKembalian()
        {
            decimal total = _cart.AsEnumerable().Sum(r => r.Field<decimal>("Subtotal"));
            decimal bayar;
            decimal.TryParse(txtBayar.Text, out bayar);
            decimal kembalian = bayar - total;
            lblKembalianValue.Text = "Rp " + (kembalian > 0 ? kembalian : 0).ToString("N0");
            lblKembalianValue.ForeColor = kembalian < 0 ? UIStyle.DangerColor : UIStyle.SuccessColor;
        }

        private void txtSearchBarang_TextChanged(object sender, EventArgs e) => RefreshBarangGrid(txtSearchBarang.Text);

        private void btnTambahKeranjang_Click(object sender, EventArgs e)
        {
            if (gridBarang.CurrentRow == null || gridBarang.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Pilih barang terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var displayRow = ((DataRowView)gridBarang.CurrentRow.DataBoundItem).Row;
            int barangId = displayRow.Field<int>("Id");
            var src = _barang.Rows.Find(barangId);
            if (src == null) return;

            int qty = (int)numQty.Value;
            int stok = src.Field<int>("Stok");

            var existing = _cart.AsEnumerable().FirstOrDefault(r => r.Field<int>("BarangId") == barangId);
            int qtyDiKeranjang = existing != null ? existing.Field<int>("Qty") : 0;

            if (qtyDiKeranjang + qty > stok)
            {
                MessageBox.Show(string.Format("Stok tidak mencukupi. Sisa stok: {0}", stok - qtyDiKeranjang),
                    "Stok Tidak Cukup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal harga = src.Field<decimal>("Harga");

            if (existing != null)
            {
                existing["Qty"] = qtyDiKeranjang + qty;
                existing["Subtotal"] = (qtyDiKeranjang + qty) * harga;
            }
            else
            {
                _cart.Rows.Add(barangId, src.Field<string>("NamaBarang"), harga, qty, harga * qty);
            }

            RefreshCartGrid();
            UpdateTotals();
            numQty.Value = 1;
        }

        private void btnHapusItem_Click(object sender, EventArgs e)
        {
            if (gridCart.CurrentRow == null || gridCart.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Pilih item keranjang yang ingin dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var row = ((DataRowView)gridCart.CurrentRow.DataBoundItem).Row;
            row.Delete();
            _cart.AcceptChanges();
            RefreshCartGrid();
            UpdateTotals();
        }

        private void btnKosongkan_Click(object sender, EventArgs e)
        {
            if (_cart.Rows.Count == 0) return;
            var confirm = MessageBox.Show("Kosongkan seluruh keranjang?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                _cart.Rows.Clear();
                RefreshCartGrid();
                UpdateTotals();
                txtBayar.Clear();
            }
        }

        private void txtBayar_TextChanged(object sender, EventArgs e) => HitungKembalian();

        private void btnProsesCetak_Click(object sender, EventArgs e)
        {
            if (_cart.Rows.Count == 0)
            {
                MessageBox.Show("Keranjang masih kosong.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal total = _cart.AsEnumerable().Sum(r => r.Field<decimal>("Subtotal"));
            decimal bayar;
            if (!decimal.TryParse(txtBayar.Text, out bayar) || bayar < total)
            {
                MessageBox.Show("Jumlah pembayaran belum mencukupi total belanja.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal kembalian = bayar - total;

            // Simpan transaksi
            var transaksiTable = DatabaseHelper.Db.Tables["Transaksi"];
            var detailTable = DatabaseHelper.Db.Tables["TransaksiDetail"];

            int transaksiId = DatabaseHelper.GetNextId("Transaksi");
            string noTransaksi = DatabaseHelper.GenerateNoTransaksi();
            DateTime tanggal = DateTime.Now;

            transaksiTable.Rows.Add(transaksiId, noTransaksi, tanggal, DatabaseHelper.CurrentNamaLengkap, total, bayar, kembalian);

            var detailForPrint = new DataTable();
            detailForPrint.Columns.Add("Nama", typeof(string));
            detailForPrint.Columns.Add("Harga", typeof(decimal));
            detailForPrint.Columns.Add("Qty", typeof(int));
            detailForPrint.Columns.Add("Subtotal", typeof(decimal));

            foreach (DataRow item in _cart.Rows)
            {
                int detailId = DatabaseHelper.GetNextId("TransaksiDetail");
                int barangId = item.Field<int>("BarangId");
                string nama = item.Field<string>("Nama");
                decimal harga = item.Field<decimal>("Harga");
                int qty = item.Field<int>("Qty");
                decimal subtotal = item.Field<decimal>("Subtotal");

                detailTable.Rows.Add(detailId, transaksiId, barangId, nama, harga, qty, subtotal);
                detailForPrint.Rows.Add(nama, harga, qty, subtotal);

                // Kurangi stok
                var barangRow = _barang.Rows.Find(barangId);
                if (barangRow != null)
                    barangRow["Stok"] = barangRow.Field<int>("Stok") - qty;
            }

            DatabaseHelper.Save();

            _lastNoTransaksi = noTransaksi;
            _lastTanggal = tanggal;
            _lastTotal = total;
            _lastBayar = bayar;
            _lastKembalian = kembalian;
            _lastDetail = detailForPrint;

            MessageBox.Show("Transaksi berhasil disimpan.\nNo Transaksi: " + noTransaksi,
                "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);

            CetakStruk();

            // Reset form
            _cart.Rows.Clear();
            RefreshCartGrid();
            UpdateTotals();
            txtBayar.Clear();
            RefreshBarangGrid(txtSearchBarang.Text);
        }

        private void CetakStruk()
        {
            var doc = new PrintDocument();
            doc.DefaultPageSettings.Margins = new Margins(10, 10, 10, 10);
            doc.PrintPage += DocOnPrintPage;

            using (var preview = new PrintPreviewDialog())
            {
                preview.Document = doc;
                preview.Width = 500;
                preview.Height = 700;
                preview.Text = "Preview Struk - " + _lastNoTransaksi;
                preview.ShowDialog();
            }
        }

        private void DocOnPrintPage(object sender, PrintPageEventArgs e)
        {
            var g = e.Graphics;
            var fontTitle = new Font("Consolas", 12, FontStyle.Bold);
            var fontNormal = new Font("Consolas", 9, FontStyle.Regular);
            var fontBold = new Font("Consolas", 9, FontStyle.Bold);

            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            float width = 280f;
            float lineHeight = 16f;

            g.DrawString("DESKTOP KASIR", fontTitle, Brushes.Black, x, y);
            y += 22;
            g.DrawString("Jl. Contoh Alamat Toko No. 1", fontNormal, Brushes.Black, x, y);
            y += lineHeight;
            g.DrawString("Telp: 021-000000", fontNormal, Brushes.Black, x, y);
            y += lineHeight + 4;
            g.DrawLine(Pens.Black, x, y, x + width, y);
            y += 8;

            g.DrawString("No   : " + _lastNoTransaksi, fontNormal, Brushes.Black, x, y); y += lineHeight;
            g.DrawString("Tgl  : " + _lastTanggal.ToString("dd/MM/yyyy HH:mm"), fontNormal, Brushes.Black, x, y); y += lineHeight;
            g.DrawString("Kasir: " + DatabaseHelper.CurrentNamaLengkap, fontNormal, Brushes.Black, x, y); y += lineHeight + 4;
            g.DrawLine(Pens.Black, x, y, x + width, y);
            y += 8;

            foreach (DataRow row in _lastDetail.Rows)
            {
                string nama = row.Field<string>("Nama");
                decimal harga = row.Field<decimal>("Harga");
                int qty = row.Field<int>("Qty");
                decimal subtotal = row.Field<decimal>("Subtotal");

                g.DrawString(nama, fontBold, Brushes.Black, x, y);
                y += lineHeight;
                string line = string.Format("{0} x {1:N0}", qty, harga);
                string sub = subtotal.ToString("N0");
                g.DrawString(line, fontNormal, Brushes.Black, x, y);
                var subSize = g.MeasureString(sub, fontNormal);
                g.DrawString(sub, fontNormal, Brushes.Black, x + width - subSize.Width, y);
                y += lineHeight + 2;
            }

            y += 4;
            g.DrawLine(Pens.Black, x, y, x + width, y);
            y += 8;

            y = DrawStrukLabelValue(g, x, y, width, lineHeight, "TOTAL", "Rp " + _lastTotal.ToString("N0"), fontBold);
            y = DrawStrukLabelValue(g, x, y, width, lineHeight, "BAYAR", "Rp " + _lastBayar.ToString("N0"), fontNormal);
            y = DrawStrukLabelValue(g, x, y, width, lineHeight, "KEMBALI", "Rp " + _lastKembalian.ToString("N0"), fontNormal);

            y += 6;
            g.DrawLine(Pens.Black, x, y, x + width, y);
            y += 14;
            g.DrawString("Terima kasih atas kunjungan Anda", fontNormal, Brushes.Black, x, y);
            y += lineHeight;
            g.DrawString("Barang yang sudah dibeli tidak dapat", fontNormal, Brushes.Black, x, y);
            y += lineHeight;
            g.DrawString("dikembalikan.", fontNormal, Brushes.Black, x, y);

            e.HasMorePages = false;
        }

        private float DrawStrukLabelValue(Graphics g, float x, float y, float width, float lineHeight, string label, string value, Font f)
        {
            g.DrawString(label, f, Brushes.Black, x, y);
            var size = g.MeasureString(value, f);
            g.DrawString(value, f, Brushes.Black, x + width - size.Width, y);
            return y + lineHeight;
        }
    }
}
