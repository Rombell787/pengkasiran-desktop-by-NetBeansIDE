====================================================
 DESKTOP KASIR - Aplikasi Kasir & Manajemen Toko
 (Database: MySQL)
====================================================

LANGKAH 1 - IMPORT DATABASE MYSQL
----------------------------------
File skrip database ada di folder:  Database\kasir_db.sql

  Cara A - phpMyAdmin (XAMPP / Laragon)
    1. Jalankan Apache + MySQL dari XAMPP Control Panel.
    2. Buka http://localhost/phpmyadmin
    3. Klik tab "Import" -> "Choose File" -> pilih Database\kasir_db.sql
    4. Klik "Go" / "Kirim". Database "kasir_db" akan terbentuk
       lengkap dengan 5 tabel dan data contoh.

  Cara B - Command Prompt
    cd "folder proyek\Desktop Kasir\Database"
    mysql -u root -p < kasir_db.sql

LANGKAH 2 - ATUR KONEKSI
-------------------------
Buka file App.config, bagian <connectionStrings>. Sesuaikan bila perlu:

    server=localhost;port=3306;database=kasir_db;uid=root;pwd=;

  - XAMPP umumnya: uid=root dengan pwd kosong.
  - Jika MySQL Anda berpassword, isi pwd=passwordAnda.

LANGKAH 3 - PASANG LIBRARY MySql.Data
--------------------------------------
Proyek memerlukan konektor MySQL untuk .NET (paket NuGet "MySql.Data").
Sejak update terakhir, referensi paket memakai format PackageReference,
jadi Visual Studio akan MENGUNDUH & MERESTORE OTOMATIS setiap kali
proyek dibuka/di-build (asalkan komputer terhubung ke internet).

  1. Buka "Desktop Kasir.sln" dengan Visual Studio 2019 atau lebih baru.
  2. Tunggu proses "Restore" selesai (lihat status bar / Output window
     -> "Package Manager"). Biasanya berjalan otomatis begitu solution
     dibuka atau saat pertama kali menekan Build/F5.
  3. Jika restore tidak berjalan otomatis, klik kanan pada Solution ->
     "Restore NuGet Packages", atau jalankan dari folder proyek:
       nuget restore "Desktop Kasir.sln"
     lalu Build ulang (Ctrl+Shift+B).
  4. CATATAN: error "CS0246 The type or namespace name 'MySql' could not
     be found" hampir selalu berarti paket NuGet belum ter-restore
     (folder "packages"/paket belum terunduh) -- bukan karena kode yang
     salah. Pastikan koneksi internet aktif saat pertama kali membuka
     proyek ini.

LANGKAH 4 - JALANKAN
---------------------
Tekan F5 / klik Start. Aplikasi akan terhubung ke MySQL.
Apabila database "kasir_db" belum ada, aplikasi otomatis membuat
database, tabel, dan data contoh sebagai cadangan.

AKUN LOGIN CONTOH
------------------
   Admin  -> username: admin   | password: admin123
   Kasir  -> username: kasir   | password: kasir123
   (Password disimpan dalam bentuk hash SHA-256.)

DAFTAR FORM (7 FORM)
---------------------
1. FormLogin          - Autentikasi pengguna.
2. FormMenuUtama      - Menu utama (MDI) + dashboard ringkasan.
3. FormKategori       - Input & kelola data kategori barang.
4. FormBarang         - Input & kelola data barang (stok, harga).
5. FormUser           - Input & kelola akun pengguna (khusus Admin).
6. FormTransaksi      - Transaksi penjualan (kasir) + cetak struk.
7. FormLaporan        - Laporan penjualan per periode + cetak laporan.

STRUKTUR TABEL MYSQL
---------------------
  Kategori        (Id, NamaKategori)
  Barang          (Id, KategoriId, Kode, NamaBarang, Harga, Stok)
  Users           (Id, Username, PasswordHash, NamaLengkap, Role)
  Transaksi       (Id, NoTransaksi, Tanggal, Kasir, Total, Bayar, Kembalian)
  TransaksiDetail (Id, TransaksiId, BarangId, NamaBarang, Harga, Qty, Subtotal)

  Relasi:
    Barang.KategoriId           -> Kategori.Id    (RESTRICT)
    TransaksiDetail.TransaksiId -> Transaksi.Id   (CASCADE)

FITUR CETAK / LAPORAN
-----------------------
- Struk belanja dicetak otomatis (Print Preview) setiap transaksi
  selesai diproses pada FormTransaksi.
- Laporan penjualan pada FormLaporan dapat difilter berdasarkan
  rentang tanggal dan dicetak melalui Print Preview.

CATATAN TEKNIS
---------------
- Data dimuat dari MySQL ke DataSet saat aplikasi dijalankan, lalu
  setiap penyimpanan (Simpan/Hapus/Transaksi) disinkronkan kembali
  ke MySQL memakai MySqlDataAdapter (INSERT/UPDATE/DELETE otomatis).
- Struktur proyek mengikuti format standar proyek WinForms
  Visual Studio 2019 (.csproj format lama / non-SDK style).
