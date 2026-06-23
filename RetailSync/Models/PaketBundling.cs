// ============================================================
//  MATERI: AGREGASI (Aggregation)
//  FILE  : PaketBundling.cs
//  TOPIK : - PaketBundling MENGANDUNG daftar Produk (AGREGASI)
//          - Produk bisa TETAP ADA meski PaketBundling dihapus
//          - Hubungan "Has-a" namun Produk independen
//          - DaftarProduk: string (sesuai laporan, untuk tampil di UI)
//          - ProdukDalamPaket: List<Produk> (untuk logika OOP agregasi)
//          - Enkapsulasi: field private, property bervalidasi
// ============================================================

using System;
using System.Collections.Generic;
using System.Linq;

namespace RetailSync.Models
{
    /// Paket penjualan bundling yang menggabungkan beberapa Produk.
    ///
    /// AGREGASI dengan Produk:
    /// - PaketBundling "memiliki" koleksi Produk (Has-a)
    /// - Produk TIDAK bergantung pada PaketBundling
    /// - Jika PaketBundling dihapus, Produk di dalamnya tetap ada di sistem
    /// - Produk dimasukkan dari luar, bukan dibuat oleh PaketBundling
    /// → Berbeda dengan Komposisi di mana bagian ikut musnah bersama pemilik
    ///
    /// DaftarProduk (string): digunakan untuk tampilan di UI / database
    /// sesuai implementasi aktual di laporan.
    /// ProdukDalamPaket (List): untuk logika agregasi OOP yang benar.
    public class PaketBundling
    {
        // ----------------------------------------------------------
        // ENKAPSULASI — Private backing fields
        // ----------------------------------------------------------
        private int     _idPaket;
        private string  _namaPaket;
        private string  _daftarProduk;  
        private string  _kategori;
        private decimal _hargaPaket;
        private string  _status;
        private int     _terjual;

        // ----------------------------------------------------------
        // ENKAPSULASI — Properties dengan validasi
        public int IdPaket
        {
            get => _idPaket;
            private set
            {
                if (value < 0) throw new ArgumentException("IdPaket tidak boleh negatif.");
                _idPaket = value;
            }
        }

        public string NamaPaket
        {
            get => _namaPaket;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nama paket tidak boleh kosong.");
                _namaPaket = value.Trim();
            }
        }

        /// DaftarProduk sebagai string — sesuai implementasi data di laporan.
        /// Contoh: "Roti Tawar, Selai Strawberry, Susu UHT 1L"
        public string DaftarProduk
        {
            get => _daftarProduk;
            set => _daftarProduk = value ?? string.Empty;
        }

        public string Kategori
        {
            get => _kategori;
            set => _kategori = string.IsNullOrWhiteSpace(value) ? "Umum" : value.Trim();
        }

        public decimal HargaPaket
        {
            get => _hargaPaket;
            set
            {
                if (value <= 0) throw new ArgumentException("Harga paket harus positif.");
                _hargaPaket = value;
            }
        }

        public string Status
        {
            get => _status;
            set
            {
                string[] valid = { "Aktif", "Nonaktif", "Habis" };
                if (!Array.Exists(valid, s => s == value))
                    throw new ArgumentException($"Status tidak valid. Pilihan: {string.Join(", ", valid)}");
                _status = value;
            }
        }

        public int Terjual
        {
            get => _terjual;
            private set
            {
                if (value < 0) throw new ArgumentException("Terjual tidak boleh negatif.");
                _terjual = value;
            }
        }

        // ----------------------------------------------------------
        // AGREGASI — List<Produk> sebagai representasi OOP yang benar
        // Produk dimasukkan dari luar (bukan dibuat di sini)
        // ----------------------------------------------------------

        /// AGREGASI: daftar objek Produk yang tergabung dalam paket ini.
        /// Produk adalah entitas independen — tidak dibuat oleh PaketBundling.
        /// Jika PaketBundling dihapus, Produk tetap ada di sistem.
        private readonly List<Produk> _produkDalamPaket;

        //Ekspos sebagai read-only; perubahan hanya via TambahProduk/Hapus
        public IReadOnlyList<Produk> ProdukDalamPaket => _produkDalamPaket.AsReadOnly();

        /// Total harga normal jika produk dibeli satuan (bukan harga paket)
        public decimal TotalHargaNormal => _produkDalamPaket.Sum(p => p.HargaJual);

        //Persentase penghematan dibanding beli satuan.
        public decimal PenghematanPersen =>
            TotalHargaNormal > 0
            ? (TotalHargaNormal - HargaPaket) / TotalHargaNormal * 100
            : 0;

        // ----------------------------------------------------------
        // POLIMORFISME OVERLOADING — 2 versi konstruktor
        // ----------------------------------------------------------

        /// Constructor LENGKAP — sesuai implementasi di laporan (versi 1 overloading).
        /// Menggunakan DaftarProduk sebagai string untuk kompatibilitas database.
        public PaketBundling(int id, string nama, string daftarProduk, string kategori,
                             decimal harga, string status, int terjual)
        {
            IdPaket           = id;
            NamaPaket         = nama;
            DaftarProduk      = daftarProduk;
            Kategori          = kategori;
            HargaPaket        = harga;
            Status            = status;
            Terjual           = terjual;
            _produkDalamPaket = new List<Produk>();
        }

        /// Constructor dengan List&lt;Produk&gt; — overloading versi 2.
        /// Digunakan saat membangun paket langsung dari objek Produk (AGREGASI penuh).
        public PaketBundling(int id, string nama, decimal harga,
                             List<Produk> produkAwal, string kategori = "Umum", string status = "Aktif")
        {
            IdPaket           = id;
            NamaPaket         = nama;
            HargaPaket        = harga;
            Kategori          = kategori;
            Status            = status;
            Terjual           = 0;
            _produkDalamPaket = produkAwal != null ? new List<Produk>(produkAwal) : new List<Produk>();
            // Sinkronisasi DaftarProduk string dari List<Produk>
            DaftarProduk      = string.Join(", ", _produkDalamPaket.Select(p => p.NamaProduk));
        }

        // ----------------------------------------------------------
        // AGREGASI — Operasi pada koleksi Produk
        // Produk datang dari luar (bukan dibuat di sini)
        // ----------------------------------------------------------

        /// AGREGASI: Menambahkan Produk yang sudah ada ke dalam paket.
        /// Produk berasal dari luar — ini ciri khas AGREGASI (bukan Komposisi).
        public void TambahProduk(Produk produk)
        {
            if (produk == null) throw new ArgumentNullException(nameof(produk));
            if (_produkDalamPaket.Any(p => p.IdProduk == produk.IdProduk))
                throw new InvalidOperationException($"'{produk.NamaProduk}' sudah ada dalam paket.");
            _produkDalamPaket.Add(produk);  // AGREGASI: diacu, tidak dibuat di sini
            SinkronDaftarProduk();
        }

        /// AGREGASI: Menghapus Produk dari paket.
        /// Produk TIDAK musnah — hanya hubungannya dengan paket ini yang putus.
        public bool HapusProdukDariPaket(int idProduk)
        {
            var p = _produkDalamPaket.FirstOrDefault(x => x.IdProduk == idProduk);
            if (p == null) return false;
            _produkDalamPaket.Remove(p);  // produk tetap ada di sistem
            SinkronDaftarProduk();
            return true;
        }

        ///Sinkronisasi string DaftarProduk dari List&lt;Produk&gt;
        private void SinkronDaftarProduk()
            => DaftarProduk = string.Join(", ", _produkDalamPaket.Select(p => p.NamaProduk));

        public void CatatPenjualan(int jumlah = 1) => Terjual += jumlah;
        public void Aktifkan()    => Status = "Aktif";
        public void Nonaktifkan() => Status = "Nonaktif";

        /// Hitung harga paket setelah diskon persen
        public decimal HitungHargaPaket(decimal persenDiskon)
        {
            if (persenDiskon < 0 || persenDiskon > 100)
                throw new ArgumentException("Persen diskon harus antara 0–100.");
            return HargaPaket * (1 - persenDiskon / 100);
        }

        public override string ToString()
            => $"[{IdPaket}] {NamaPaket} | Rp{HargaPaket:N0} | {Kategori} | {Status} | Terjual: {Terjual}";
    }
}
