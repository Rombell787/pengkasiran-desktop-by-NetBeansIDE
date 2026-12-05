-- =====================================================================
--  DESKTOP KASIR - Skrip Import Database MySQL
-- ---------------------------------------------------------------------
--  Cara import:
--    A. Lewat phpMyAdmin (XAMPP/Laragon)
--       1. Buka http://localhost/phpmyadmin
--       2. Klik tab "Import"
--       3. Pilih file kasir_db.sql ini lalu klik "Go"/"Kirim"
--
--    B. Lewat Command Prompt / Terminal
--       mysql -u root -p < kasir_db.sql
--
--  Database yang dibuat : kasir_db
--  Akun login aplikasi  : admin / admin123   (Role: Admin)
--                         kasir / kasir123   (Role: Kasir)
--  Catatan: kolom PasswordHash menyimpan hash SHA-256 dari password.
-- =====================================================================

DROP DATABASE IF EXISTS `kasir_db`;
CREATE DATABASE `kasir_db`
    DEFAULT CHARACTER SET utf8mb4
    COLLATE utf8mb4_general_ci;
USE `kasir_db`;

SET FOREIGN_KEY_CHECKS = 0;

-- ---------------------------------------------------------------------
-- Tabel: Kategori
-- ---------------------------------------------------------------------
DROP TABLE IF EXISTS `Kategori`;
CREATE TABLE `Kategori` (
  `Id`            INT          NOT NULL,
  `NamaKategori`  VARCHAR(100) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `uq_kategori_nama` (`NamaKategori`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ---------------------------------------------------------------------
-- Tabel: Barang
-- ---------------------------------------------------------------------
DROP TABLE IF EXISTS `Barang`;
CREATE TABLE `Barang` (
  `Id`          INT            NOT NULL,
  `KategoriId`  INT            NOT NULL,
  `Kode`        VARCHAR(50)    NOT NULL,
  `NamaBarang`  VARCHAR(150)   NOT NULL,
  `Harga`       DECIMAL(18,2)  NOT NULL DEFAULT 0.00,
  `Stok`        INT            NOT NULL DEFAULT 0,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `uq_barang_kode` (`Kode`),
  KEY `idx_barang_kategori` (`KategoriId`),
  CONSTRAINT `fk_barang_kategori` FOREIGN KEY (`KategoriId`)
      REFERENCES `Kategori` (`Id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ---------------------------------------------------------------------
-- Tabel: Users
-- ---------------------------------------------------------------------
DROP TABLE IF EXISTS `Users`;
CREATE TABLE `Users` (
  `Id`            INT          NOT NULL,
  `Username`      VARCHAR(50)  NOT NULL,
  `PasswordHash`  VARCHAR(100) NOT NULL,
  `NamaLengkap`   VARCHAR(150) NOT NULL,
  `Role`          VARCHAR(20)  NOT NULL DEFAULT 'Kasir',
  PRIMARY KEY (`Id`),
  UNIQUE KEY `uq_users_username` (`Username`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ---------------------------------------------------------------------
-- Tabel: Transaksi
-- ---------------------------------------------------------------------
DROP TABLE IF EXISTS `Transaksi`;
CREATE TABLE `Transaksi` (
  `Id`           INT            NOT NULL,
  `NoTransaksi`  VARCHAR(50)    NOT NULL,
  `Tanggal`      DATETIME       NOT NULL,
  `Kasir`        VARCHAR(150)   NOT NULL,
  `Total`        DECIMAL(18,2)  NOT NULL DEFAULT 0.00,
  `Bayar`        DECIMAL(18,2)  NOT NULL DEFAULT 0.00,
  `Kembalian`    DECIMAL(18,2)  NOT NULL DEFAULT 0.00,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `uq_transaksi_no` (`NoTransaksi`),
  KEY `idx_transaksi_tanggal` (`Tanggal`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ---------------------------------------------------------------------
-- Tabel: TransaksiDetail
-- ---------------------------------------------------------------------
DROP TABLE IF EXISTS `TransaksiDetail`;
CREATE TABLE `TransaksiDetail` (
  `Id`           INT            NOT NULL,
  `TransaksiId`  INT            NOT NULL,
  `BarangId`     INT            NOT NULL,
  `NamaBarang`   VARCHAR(150)   NOT NULL,
  `Harga`        DECIMAL(18,2)  NOT NULL DEFAULT 0.00,
  `Qty`          INT            NOT NULL DEFAULT 0,
  `Subtotal`     DECIMAL(18,2)  NOT NULL DEFAULT 0.00,
  PRIMARY KEY (`Id`),
  KEY `idx_detail_transaksi` (`TransaksiId`),
  KEY `idx_detail_barang` (`BarangId`),
  CONSTRAINT `fk_detail_transaksi` FOREIGN KEY (`TransaksiId`)
      REFERENCES `Transaksi` (`Id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =====================================================================
--  DATA CONTOH (SEED)
-- =====================================================================

INSERT INTO `Kategori` (`Id`, `NamaKategori`) VALUES
  (1, 'Makanan'),
  (2, 'Minuman'),
  (3, 'Snack');

INSERT INTO `Barang` (`Id`, `KategoriId`, `Kode`, `NamaBarang`, `Harga`, `Stok`) VALUES
  (1, 1, 'MKN001', 'Nasi Goreng',      18000.00, 50),
  (2, 1, 'MKN002', 'Mie Goreng',       15000.00, 50),
  (3, 2, 'MNM001', 'Es Teh Manis',      5000.00, 100),
  (4, 2, 'MNM002', 'Es Jeruk',          7000.00, 100),
  (5, 3, 'SNK001', 'Keripik Singkong',  8000.00, 40),
  (6, 3, 'SNK002', 'Kacang Atom',       6000.00, 40);

-- Password disimpan sebagai hash SHA-256:
--   admin123 -> 240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9
--   kasir123 -> f02b7c1e519e4fa436147f7e1399974f9510aa9c8e0cb8be29151eb540f9d214
INSERT INTO `Users` (`Id`, `Username`, `PasswordHash`, `NamaLengkap`, `Role`) VALUES
  (1, 'admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Administrator', 'Admin'),
  (2, 'kasir', 'f02b7c1e519e4fa436147f7e1399974f9510aa9c8e0cb8be29151eb540f9d214', 'Kasir Toko',    'Kasir');

SET FOREIGN_KEY_CHECKS = 1;

-- =====================================================================
--  SELESAI
-- =====================================================================
