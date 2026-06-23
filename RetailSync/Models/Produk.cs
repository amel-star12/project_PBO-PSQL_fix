// ============================================================
//  MATERI: ENKAPSULASI + POLIMORFISME OVERLOADING
//  FILE  : Produk.cs
//  TOPIK : Enkapsulasi:
//            - private field, public property dengan validasi
//            - setter stok terbatas: hanya via TambahStok/KurangiStok
//            - computed property (logika di dalam model, bukan View)
//          Overloading (Polymorphism):
//            - 3 versi constructor (beda jumlah parameter)
//            - 3 versi method HitungTotal() (beda tipe/jumlah param)
// ============================================================

using System;

namespace RetailSync.Models
{
    /// Kelas Produk menerapkan:
    /// 1. ENKAPSULASI  — field private, property bervalidasi, stok dikontrol
    /// 2. OVERLOADING  — 3 constructor + 3 versi HitungTotal()
    public class Produk
    {
        // ----------------------------------------------------------
        // ENKAPSULASI — Private backing fields
        // ----------------------------------------------------------
        private int     _idProduk;
        private string  _namaProduk;
        private int     _idKategori;
        private decimal _hargaBeli;
        private decimal _hargaJual;
        private int     _stok;
        private int     _minStok;
        private DateTime? _tglExpired;

        // ----------------------------------------------------------
        // ENKAPSULASI — Properties dengan validasi di setter
        // ----------------------------------------------------------
        public int IdProduk
        {
            get => _idProduk;
            private set
            {
                if (value < 0) throw new ArgumentException("IdProduk tidak boleh negatif.");
                _idProduk = value;
            }
        }

        public string NamaProduk
        {
            get => _namaProduk;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nama produk tidak boleh kosong.");
                _namaProduk = value.Trim();
            }
        }

        public int IdKategori
        {
            get => _idKategori;
            set
            {
                if (value <= 0) throw new ArgumentException("IdKategori harus positif.");
                _idKategori = value;
            }
        }

        public decimal HargaBeli
        {
            get => _hargaBeli;
            set
            {
                if (value < 0) throw new ArgumentException("Harga beli tidak boleh negatif.");
                _hargaBeli = value;
            }
        }

        public decimal HargaJual
        {
            get => _hargaJual;
            set
            {
                if (value < 0) throw new ArgumentException("Harga jual tidak boleh negatif.");
                if (value < _hargaBeli)
                    throw new ArgumentException("Harga jual tidak boleh lebih rendah dari harga beli.");
                _hargaJual = value;
            }
        }

        /// ENKAPSULASI: Stok hanya bisa diubah lewat TambahStok() dan KurangiStok().
        /// Dari luar kelas: produk.Stok = 5 → ERROR kompilasi.
        public int Stok
        {
            get => _stok;
            private set
            {
                if (value < 0) throw new ArgumentException("Stok tidak boleh negatif.");
                _stok = value;
            }
        }

        public int MinStok
        {
            get => _minStok;
            set { if (value >= 0) _minStok = value; }
        }

        public DateTime? TglExpired
        {
            get => _tglExpired;
            set => _tglExpired = value;
        }

        // Computed properties — logika bisnis ada di dalam model
        public bool     StokMenipis  => _stok > 0 && _stok <= _minStok;
        public bool     StokHabis    => _stok == 0;
        public bool     SudahExpired => _tglExpired.HasValue && _tglExpired.Value < DateTime.Today;
        public decimal  MarginLaba   => _hargaBeli > 0 ? (_hargaJual - _hargaBeli) / _hargaBeli * 100 : 0;

        // ----------------------------------------------------------
        // POLIMORFISME OVERLOADING — 3 versi constructor
        // Nama sama, jumlah parameter berbeda
        // ----------------------------------------------------------

        /// Constructor LENGKAP — semua parameter (versi 1 overloading)
        public Produk(int id, string nama, int idKategori, decimal hargaBeli, decimal hargaJual,
                      int stok, int minStok = 5, DateTime? tglExpired = null)
        {
            IdProduk   = id;
            NamaProduk = nama;
            IdKategori = idKategori;
            HargaBeli  = hargaBeli;
            HargaJual  = hargaJual;
            _stok      = stok >= 0 ? stok : throw new ArgumentException("Stok awal tidak boleh negatif.");
            MinStok    = minStok;
            TglExpired = tglExpired;
        }

        /// 
        /// Constructor TANPA expired date — overloading versi 2.
        /// Signature berbeda: tidak ada tglExpired dan minStok.

        public Produk(int id, string nama, int idKategori, decimal hargaBeli, decimal hargaJual, int stok)
            : this(id, nama, idKategori, hargaBeli, hargaJual, stok, minStok: 5, tglExpired: null)
        { }

        /// Constructor MINIMAL untuk produk baru (stok = 0) — overloading versi 3.
        /// Hanya nama, kategori, dan harga. ID belum ada karena belum disimpan ke DB.

        public Produk(string nama, int idKategori, decimal hargaBeli, decimal hargaJual)
            : this(id: 0, nama, idKategori, hargaBeli, hargaJual, stok: 0)
        { }

        // ----------------------------------------------------------
        // ENKAPSULASI — Method yang mengontrol perubahan stok

        /// Menambah stok (saat restock). Validasi: jumlah harus positif
        public void TambahStok(int jumlah)
        {
            if (jumlah <= 0) throw new ArgumentException("Jumlah tambah stok harus positif.");
            Stok += jumlah;
        }

        /// >Mengurangi stok (saat terjual). Validasi: tidak boleh minus
        public void KurangiStok(int jumlah)
        {
            if (jumlah <= 0) throw new ArgumentException("Jumlah harus positif.");
            if (jumlah > _stok)
                throw new InvalidOperationException($"Stok tidak cukup. Stok saat ini: {_stok}");
            Stok -= jumlah;
        }

        // ----------------------------------------------------------
        // POLIMORFISME OVERLOADING — 3 versi HitungTotal()
        // Nama sama, tipe/jumlah parameter berbeda

        ///Hitung total harga — overloading versi 1: 1 parameter (int).
        public decimal HitungTotal(int jumlah)
        {
            if (jumlah <= 0) throw new ArgumentException("Jumlah harus positif.");
            return HargaJual * jumlah;
        }

        /// Hitung total dengan diskon persen — overloading versi 2: 2 parameter (int, decimal).
        /// Berbeda dari versi 1 (tambah parameter) dan versi 3 (tipe parameter ke-2 berbeda).
        public decimal HitungTotal(int jumlah, decimal persenDiskon)
        {
            if (persenDiskon < 0 || persenDiskon > 100)
                throw new ArgumentException("Persen diskon harus antara 0–100.");
            decimal hargaDiskon = HargaJual * (1 - persenDiskon / 100);
            return hargaDiskon * jumlah;
        }

        /// Hitung total dengan diskon nominal rupiah — overloading versi 3: 2 parameter (int, int).
        /// Parameter ke-2 bertipe int (bukan decimal), sehingga signature berbeda dari versi 2.
        public decimal HitungTotal(int jumlah, int diskonRupiah)
        {
            decimal hargaAfterDiskon = Math.Max(0, HargaJual - diskonRupiah);
            return hargaAfterDiskon * jumlah;
        }

        /// Hitung harga setelah diskon persen (method terpisah)
        public decimal HitungHargaSetelahDiskon(decimal persenDiskon)
        {
            if (persenDiskon < 0 || persenDiskon > 100)
                throw new ArgumentException("Persen diskon harus antara 0–100.");
            return HargaJual * (1 - persenDiskon / 100);
        }

        public override string ToString()
            => $"[{IdProduk}] {NamaProduk} | Rp{HargaJual:N0} | Stok: {Stok}" +
               (StokMenipis ? " ⚠ MENIPIS" : "") +
               (StokHabis   ? " ✗ HABIS"   : "");
    }
}
