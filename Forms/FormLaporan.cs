using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using Desktop_Kasir.Data;

namespace Desktop_Kasir.Forms
{
    public partial class FormLaporan : Form
    {
        private DataTable _transaksi;
        private DataTable _detail;
        private DataTable _resultForPrint;
        private DateTime _rangeFrom, _rangeTo;

        public FormLaporan()
        {
            InitializeComponent();
            this.Load += FormLaporan_Load;
        }

        private void FormLaporan_Load(object sender, EventArgs e)
        {
            _transaksi = DatabaseHelper.Db.Tables["Transaksi"];
            _detail = DatabaseHelper.Db.Tables["TransaksiDetail"];

            dtpDari.Value = DateTime.Now.Date;
            dtpSampai.Value = DateTime.Now.Date;

            TampilkanLaporan();
        }

        private void btnTampilkan_Click(object sender, EventArgs e) => TampilkanLaporan();

        private void TampilkanLaporan()
        {
            DateTime dari = dtpDari.Value.Date;
            DateTime sampai = dtpSampai.Value.Date.AddDays(1).AddSeconds(-1);
            _rangeFrom = dari;
            _rangeTo = sampai;

            var rows = _transaksi.AsEnumerable()
                .Where(r => r.Field<DateTime>("Tanggal") >= dari && r.Field<DateTime>("Tanggal") <= sampai)
                .OrderBy(r => r.Field<DateTime>("Tanggal"))
                .ToList();

            var display = new DataTable();
            display.Columns.Add("No Transaksi", typeof(string));
            display.Columns.Add("Tanggal", typeof(string));
            display.Columns.Add("Kasir", typeof(string));
            display.Columns.Add("Total", typeof(string));
            display.Columns.Add("Bayar", typeof(string));
            display.Columns.Add("Kembalian", typeof(string));

            decimal totalPendapatan = 0;
            foreach (var r in rows)
            {
                display.Rows.Add(
                    r.Field<string>("NoTransaksi"),
                    r.Field<DateTime>("Tanggal").ToString("dd/MM/yyyy HH:mm"),
                    r.Field<string>("Kasir"),
                    "Rp " + r.Field<decimal>("Total").ToString("N0"),
                    "Rp " + r.Field<decimal>("Bayar").ToString("N0"),
                    "Rp " + r.Field<decimal>("Kembalian").ToString("N0"));
                totalPendapatan += r.Field<decimal>("Total");
            }

            grid.DataSource = display;

            lblRingkasan.Text = string.Format("Jumlah Transaksi: {0}   |   Total Pendapatan: Rp {1}",
                rows.Count, totalPendapatan.ToString("N0"));

            _resultForPrint = new DataTable();
            _resultForPrint.Columns.Add("NoTransaksi", typeof(string));
            _resultForPrint.Columns.Add("Tanggal", typeof(string));
            _resultForPrint.Columns.Add("Kasir", typeof(string));
            _resultForPrint.Columns.Add("Total", typeof(decimal));
            foreach (var r in rows)
            {
                _resultForPrint.Rows.Add(
                    r.Field<string>("NoTransaksi"),
                    r.Field<DateTime>("Tanggal").ToString("dd/MM/yyyy HH:mm"),
                    r.Field<string>("Kasir"),
                    r.Field<decimal>("Total"));
            }
        }

        private void btnDetail_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null || grid.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Pilih transaksi pada tabel terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var noTransaksi = ((DataRowView)grid.CurrentRow.DataBoundItem).Row.Field<string>("No Transaksi");
            var trx = _transaksi.AsEnumerable().FirstOrDefault(r => r.Field<string>("NoTransaksi") == noTransaksi);
            if (trx == null) return;

            int transaksiId = trx.Field<int>("Id");
            var items = _detail.AsEnumerable().Where(r => r.Field<int>("TransaksiId") == transaksiId).ToList();

            string pesan = "Detail Transaksi " + noTransaksi + "\n\n";
            foreach (var it in items)
            {
                pesan += string.Format("{0}  x{1}  @Rp{2:N0}  = Rp{3:N0}\n",
                    it.Field<string>("NamaBarang"), it.Field<int>("Qty"), it.Field<decimal>("Harga"), it.Field<decimal>("Subtotal"));
            }
            pesan += "\nTotal: Rp " + trx.Field<decimal>("Total").ToString("N0");

            MessageBox.Show(pesan, "Detail Transaksi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCetak_Click(object sender, EventArgs e)
        {
            if (_resultForPrint == null || _resultForPrint.Rows.Count == 0)
            {
                MessageBox.Show("Tidak ada data untuk dicetak pada periode ini.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var doc = new PrintDocument();
            doc.DefaultPageSettings.Landscape = false;
            doc.PrintPage += DocOnPrintPage;

            using (var preview = new PrintPreviewDialog())
            {
                preview.Document = doc;
                preview.Width = 900;
                preview.Height = 700;
                preview.Text = "Preview Laporan Penjualan";
                preview.ShowDialog();
            }
        }

        private void DocOnPrintPage(object sender, PrintPageEventArgs e)
        {
            var g = e.Graphics;
            var fontTitle = new Font("Segoe UI", 16, FontStyle.Bold);
            var fontSub = new Font("Segoe UI", 10, FontStyle.Regular);
            var fontHeader = new Font("Segoe UI", 10, FontStyle.Bold);
            var fontNormal = new Font("Segoe UI", 9, FontStyle.Regular);

            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            float pageWidth = e.MarginBounds.Width;

            g.DrawString("LAPORAN PENJUALAN - DESKTOP KASIR", fontTitle, Brushes.Black, x, y);
            y += 30;
            g.DrawString(string.Format("Periode: {0:dd/MM/yyyy} s.d. {1:dd/MM/yyyy}", _rangeFrom, _rangeTo), fontSub, Brushes.Black, x, y);
            y += 18;
            g.DrawString("Dicetak oleh: " + DatabaseHelper.CurrentNamaLengkap + " pada " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fontSub, Brushes.Black, x, y);
            y += 26;

            float[] colWidths = { pageWidth * 0.25f, pageWidth * 0.25f, pageWidth * 0.25f, pageWidth * 0.25f };
            string[] headers = { "No Transaksi", "Tanggal", "Kasir", "Total" };

            float colX = x;
            for (int i = 0; i < headers.Length; i++)
            {
                g.DrawString(headers[i], fontHeader, Brushes.Black, colX, y);
                colX += colWidths[i];
            }
            y += 20;
            g.DrawLine(Pens.Black, x, y, x + pageWidth, y);
            y += 6;

            decimal grandTotal = 0;
            foreach (DataRow row in _resultForPrint.Rows)
            {
                colX = x;
                g.DrawString(row.Field<string>("NoTransaksi"), fontNormal, Brushes.Black, colX, y); colX += colWidths[0];
                g.DrawString(row.Field<string>("Tanggal"), fontNormal, Brushes.Black, colX, y); colX += colWidths[1];
                g.DrawString(row.Field<string>("Kasir"), fontNormal, Brushes.Black, colX, y); colX += colWidths[2];
                decimal total = row.Field<decimal>("Total");
                g.DrawString("Rp " + total.ToString("N0"), fontNormal, Brushes.Black, colX, y);
                grandTotal += total;
                y += 20;
            }

            y += 6;
            g.DrawLine(Pens.Black, x, y, x + pageWidth, y);
            y += 16;
            g.DrawString("TOTAL PENDAPATAN: Rp " + grandTotal.ToString("N0"), fontHeader, Brushes.Black, x, y);

            e.HasMorePages = false;
        }
    }
}
