using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Desktop_Kasir.Data
{
    /// <summary>
    /// Lapisan akses data aplikasi Desktop Kasir menggunakan database MySQL.
    ///
    /// Pola yang dipakai: seluruh tabel dimuat ke dalam DataSet (cache di memori)
    /// saat aplikasi dijalankan, kemudian setiap pemanggilan Save() akan
    /// menyinkronkan perubahan (INSERT / UPDATE / DELETE) kembali ke MySQL
    /// melalui MySqlDataAdapter. Dengan cara ini seluruh form tetap bekerja
    /// dengan DataTable seperti biasa, namun penyimpanan permanennya di MySQL.
    /// </summary>
    public static class DatabaseHelper
    {
        /// <summary>Urutan tabel mengikuti urutan relasi (induk -> anak).</summary>
        private static readonly string[] TableNames =
        {
            "Kategori", "Users", "Barang", "Transaksi", "TransaksiDetail"
        };

        private static readonly Dictionary<string, MySqlDataAdapter> Adapters =
            new Dictionary<string, MySqlDataAdapter>();

        public static DataSet Db { get; private set; }

        public static string CurrentUsername { get; set; }
        public static string CurrentNamaLengkap { get; set; }
        public static string CurrentRole { get; set; }

        /// <summary>
        /// Connection string diambil dari App.config (name = "KasirDb").
        /// Ubah host/user/password di App.config sesuai konfigurasi MySQL Anda.
        /// </summary>
        public static string ConnectionString
        {
            get
            {
                var cfg = ConfigurationManager.ConnectionStrings["KasirDb"];
                return cfg != null && !string.IsNullOrWhiteSpace(cfg.ConnectionString)
                    ? cfg.ConnectionString
                    : "server=localhost;port=3306;database=kasir_db;uid=root;pwd=;charset=utf8mb4;";
            }
        }

        /// <summary>Connection string tanpa nama database (untuk membuat database baru).</summary>
        private static string ServerConnectionString
        {
            get
            {
                var b = new MySqlConnectionStringBuilder(ConnectionString);
                b.Database = string.Empty;
                return b.ConnectionString;
            }
        }

        private static string DatabaseName
        {
            get
            {
                var b = new MySqlConnectionStringBuilder(ConnectionString);
                return string.IsNullOrWhiteSpace(b.Database) ? "kasir_db" : b.Database;
            }
        }

        /// <summary>
        /// Menguji koneksi ke MySQL, memastikan database &amp; tabel tersedia,
        /// lalu memuat seluruh data ke dalam DataSet.
        /// </summary>
        public static void Initialize()
        {
            try
            {
                EnsureDatabase();
                LoadAll();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Gagal terhubung ke database MySQL.\r\n\r\n" +
                    "Pesan: " + ex.Message + "\r\n\r\n" +
                    "Pastikan:\r\n" +
                    "  1. Service MySQL (XAMPP / Laragon / MySQL Server) sudah berjalan.\r\n" +
                    "  2. File Database\\kasir_db.sql sudah di-import.\r\n" +
                    "  3. Host, user, dan password pada App.config sudah benar.\r\n\r\n" +
                    "Connection string saat ini:\r\n" + ConnectionString,
                    "Koneksi Database Gagal",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(1);
            }
        }

        /// <summary>
        /// Membuat database beserta tabel dan data contoh apabila belum ada,
        /// sehingga aplikasi tetap dapat berjalan meskipun file .sql belum
        /// sempat di-import secara manual.
        /// </summary>
        private static void EnsureDatabase()
        {
            using (var conn = new MySqlConnection(ServerConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText =
                        "CREATE DATABASE IF NOT EXISTS `" + DatabaseName + "` " +
                        "DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;";
                    cmd.ExecuteNonQuery();
                }
            }

            using (var conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                ExecuteNonQuery(conn, @"
CREATE TABLE IF NOT EXISTS `Kategori` (
  `Id` INT NOT NULL,
  `NamaKategori` VARCHAR(100) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `uq_kategori_nama` (`NamaKategori`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");

                ExecuteNonQuery(conn, @"
CREATE TABLE IF NOT EXISTS `Barang` (
  `Id` INT NOT NULL,
  `KategoriId` INT NOT NULL,
  `Kode` VARCHAR(50) NOT NULL,
  `NamaBarang` VARCHAR(150) NOT NULL,
  `Harga` DECIMAL(18,2) NOT NULL DEFAULT 0.00,
  `Stok` INT NOT NULL DEFAULT 0,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `uq_barang_kode` (`Kode`),
  KEY `idx_barang_kategori` (`KategoriId`),
  CONSTRAINT `fk_barang_kategori` FOREIGN KEY (`KategoriId`)
      REFERENCES `Kategori` (`Id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");

                ExecuteNonQuery(conn, @"
CREATE TABLE IF NOT EXISTS `Users` (
  `Id` INT NOT NULL,
  `Username` VARCHAR(50) NOT NULL,
  `PasswordHash` VARCHAR(100) NOT NULL,
  `NamaLengkap` VARCHAR(150) NOT NULL,
  `Role` VARCHAR(20) NOT NULL DEFAULT 'Kasir',
  PRIMARY KEY (`Id`),
  UNIQUE KEY `uq_users_username` (`Username`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");

                ExecuteNonQuery(conn, @"
CREATE TABLE IF NOT EXISTS `Transaksi` (
  `Id` INT NOT NULL,
  `NoTransaksi` VARCHAR(50) NOT NULL,
  `Tanggal` DATETIME NOT NULL,
  `Kasir` VARCHAR(150) NOT NULL,
  `Total` DECIMAL(18,2) NOT NULL DEFAULT 0.00,
  `Bayar` DECIMAL(18,2) NOT NULL DEFAULT 0.00,
  `Kembalian` DECIMAL(18,2) NOT NULL DEFAULT 0.00,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `uq_transaksi_no` (`NoTransaksi`),
  KEY `idx_transaksi_tanggal` (`Tanggal`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");

                ExecuteNonQuery(conn, @"
CREATE TABLE IF NOT EXISTS `TransaksiDetail` (
  `Id` INT NOT NULL,
  `TransaksiId` INT NOT NULL,
  `BarangId` INT NOT NULL,
  `NamaBarang` VARCHAR(150) NOT NULL,
  `Harga` DECIMAL(18,2) NOT NULL DEFAULT 0.00,
  `Qty` INT NOT NULL DEFAULT 0,
  `Subtotal` DECIMAL(18,2) NOT NULL DEFAULT 0.00,
  PRIMARY KEY (`Id`),
  KEY `idx_detail_transaksi` (`TransaksiId`),
  KEY `idx_detail_barang` (`BarangId`),
  CONSTRAINT `fk_detail_transaksi` FOREIGN KEY (`TransaksiId`)
      REFERENCES `Transaksi` (`Id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");

                SeedIfEmpty(conn);
            }
        }

        private static void ExecuteNonQuery(MySqlConnection conn, string sql)
        {
            using (var cmd = new MySqlCommand(sql, conn))
                cmd.ExecuteNonQuery();
        }

        private static long CountRows(MySqlConnection conn, string table)
        {
            using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM `" + table + "`;", conn))
                return Convert.ToInt64(cmd.ExecuteScalar());
        }

        /// <summary>Mengisi data contoh hanya bila tabel masih kosong.</summary>
        private static void SeedIfEmpty(MySqlConnection conn)
        {
            if (CountRows(conn, "Kategori") == 0)
            {
                ExecuteNonQuery(conn, @"
INSERT INTO `Kategori` (`Id`,`NamaKategori`) VALUES
 (1,'Makanan'),(2,'Minuman'),(3,'Snack');");
            }

            if (CountRows(conn, "Barang") == 0)
            {
                ExecuteNonQuery(conn, @"
INSERT INTO `Barang` (`Id`,`KategoriId`,`Kode`,`NamaBarang`,`Harga`,`Stok`) VALUES
 (1,1,'MKN001','Nasi Goreng',18000.00,50),
 (2,1,'MKN002','Mie Goreng',15000.00,50),
 (3,2,'MNM001','Es Teh Manis',5000.00,100),
 (4,2,'MNM002','Es Jeruk',7000.00,100),
 (5,3,'SNK001','Keripik Singkong',8000.00,40),
 (6,3,'SNK002','Kacang Atom',6000.00,40);");
            }

            if (CountRows(conn, "Users") == 0)
            {
                using (var cmd = new MySqlCommand(
                    "INSERT INTO `Users` (`Id`,`Username`,`PasswordHash`,`NamaLengkap`,`Role`) VALUES " +
                    "(1,'admin',@h1,'Administrator','Admin'),(2,'kasir',@h2,'Kasir Toko','Kasir');", conn))
                {
                    cmd.Parameters.AddWithValue("@h1", HashPassword("admin123"));
                    cmd.Parameters.AddWithValue("@h2", HashPassword("kasir123"));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>Memuat seluruh tabel MySQL ke dalam DataSet.</summary>
        private static void LoadAll()
        {
            Db = new DataSet("KasirDataSet");
            Adapters.Clear();

            foreach (var name in TableNames)
            {
                var adapter = new MySqlDataAdapter(BuildSelect(name), ConnectionString);
                adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;

                // CommandBuilder membangun perintah INSERT/UPDATE/DELETE otomatis
                var builder = new MySqlCommandBuilder(adapter);
                adapter.InsertCommand = builder.GetInsertCommand();
                adapter.UpdateCommand = builder.GetUpdateCommand();
                adapter.DeleteCommand = builder.GetDeleteCommand();

                adapter.Fill(Db, name);
                Adapters[name] = adapter;
            }
        }

        /// <summary>
        /// Urutan kolom pada SELECT harus sama persis dengan urutan kolom di
        /// tabel MySQL, karena form menambah baris memakai posisi kolom.
        /// </summary>
        private static string BuildSelect(string table)
        {
            switch (table)
            {
                case "Kategori":
                    return "SELECT `Id`,`NamaKategori` FROM `Kategori`";
                case "Barang":
                    return "SELECT `Id`,`KategoriId`,`Kode`,`NamaBarang`,`Harga`,`Stok` FROM `Barang`";
                case "Users":
                    return "SELECT `Id`,`Username`,`PasswordHash`,`NamaLengkap`,`Role` FROM `Users`";
                case "Transaksi":
                    return "SELECT `Id`,`NoTransaksi`,`Tanggal`,`Kasir`,`Total`,`Bayar`,`Kembalian` FROM `Transaksi`";
                case "TransaksiDetail":
                    return "SELECT `Id`,`TransaksiId`,`BarangId`,`NamaBarang`,`Harga`,`Qty`,`Subtotal` FROM `TransaksiDetail`";
                default:
                    throw new ArgumentException("Tabel tidak dikenal: " + table);
            }
        }

        /// <summary>
        /// Menyimpan seluruh perubahan pada DataSet kembali ke MySQL.
        /// Penghapusan dijalankan dari tabel anak ke induk, sedangkan
        /// penambahan/perubahan dari induk ke anak agar relasi tetap valid.
        /// </summary>
        public static void Save()
        {
            try
            {
                // 1) DELETE : dari tabel anak menuju tabel induk
                for (int i = TableNames.Length - 1; i >= 0; i--)
                    UpdateRows(TableNames[i], DataViewRowState.Deleted);

                // 2) INSERT & UPDATE : dari tabel induk menuju tabel anak
                for (int i = 0; i < TableNames.Length; i++)
                    UpdateRows(TableNames[i], DataViewRowState.Added | DataViewRowState.ModifiedCurrent);

                Db.AcceptChanges();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Gagal menyimpan data ke MySQL.\r\n\r\nPesan: " + ex.Message,
                    "Simpan Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        private static void UpdateRows(string tableName, DataViewRowState state)
        {
            var table = Db.Tables[tableName];
            var rows = table.Select(null, null, state);
            if (rows.Length == 0) return;

            Adapters[tableName].Update(rows);
        }

        /// <summary>Memuat ulang seluruh data dari MySQL (membuang cache lama).</summary>
        public static void Refresh()
        {
            LoadAll();
        }

        public static int GetNextId(string tableName)
        {
            var table = Db.Tables[tableName];
            if (table.Rows.Count == 0) return 1;

            int max = 0;
            foreach (DataRow r in table.Rows)
            {
                if (r.RowState == DataRowState.Deleted) continue;
                int id = Convert.ToInt32(r["Id"]);
                if (id > max) max = id;
            }
            return max + 1;
        }

        public static string HashPassword(string plainText)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(plainText));
                var sb = new StringBuilder();
                foreach (var b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        public static bool ValidateLogin(string username, string password, out DataRow userRow)
        {
            var users = Db.Tables["Users"];
            var hash = HashPassword(password);
            userRow = users.AsEnumerable().FirstOrDefault(r =>
                string.Equals(r.Field<string>("Username"), username, StringComparison.OrdinalIgnoreCase) &&
                r.Field<string>("PasswordHash") == hash);
            return userRow != null;
        }

        public static string GenerateNoTransaksi()
        {
            return "TRX" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }
    }
}
