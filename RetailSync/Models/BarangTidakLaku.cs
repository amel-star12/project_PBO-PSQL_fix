// ============================================================
//  MATERI: ENKAPSULASI + POLIMORFISME (Overloading)
//  FILE  : BarangTidakLaku.cs
//  TOPIK : - Enkapsulasi data laporan barang tidak laku
//          - Computed property untuk rekomendasi tindakan
//          - Overloading constructor dan method rekomendasi
// ============================================================

using System;

namespace RetailSync.Models
{

    public class BarangTidakLaku
    {
        // ENKAPSULASI — backing fields dengan validasi
        private string  _namaProduk;
        private string  _kategori;
        private int     _stok;
        private int     _terjualPeriode;
        private decimal _nilaiStok;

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

        public string   Kategori        { get => _kategori;        set => _kategori = value ?? "-"; }
        public int      Stok            { get => _stok;            set => _stok = value >= 0 ? value : 0; }
        public int      TerjualPeriode  { get => _terjualPeriode;  set => _terjualPeriode = value >= 0 ? value : 0; }
        public DateTime? TerakhirTerjual { get; set; }
        public decimal  NilaiStok
        {
            get => _nilaiStok;
            set
            {
                if (value < 0) throw new ArgumentException("Nilai stok tidak boleh negatif.");
                _nilaiStok = value;
            }
        }

        // ENKAPSULASI — logika bisnis ada di dalam model
        public int HariSejakTerjual =>
            TerakhirTerjual.HasValue
            ? (int)(DateTime.Today - TerakhirTerjual.Value).TotalDays
            : int.MaxValue;

        public bool SangatTidakLaku => TerjualPeriode == 0 || HariSejakTerjual > 90;

        // OVERLOADING CONSTRUCTOR — versi lengkap
        public BarangTidakLaku(string namaProduk, string kategori, int stok,
                               int terjualPeriode, DateTime? terakhirTerjual, decimal nilaiStok)
        {
            NamaProduk      = namaProduk;
            Kategori        = kategori;
            Stok            = stok;
            TerjualPeriode  = terjualPeriode;
            TerakhirTerjual = terakhirTerjual;
            NilaiStok       = nilaiStok;
        }

        // OVERLOADING CONSTRUCTOR — tanpa TerakhirTerjual (belum pernah terjual)
        public BarangTidakLaku(string namaProduk, string kategori, int stok, decimal nilaiStok)
            : this(namaProduk, kategori, stok, terjualPeriode: 0, terakhirTerjual: null, nilaiStok)
        { }

        // OVERLOADING METHOD — GetRekomendasi() tanpa parameter
        public string GetRekomendasi()
        {
            if (TerjualPeriode == 0)   return "Bundling / Hapus dari katalog";
            if (HariSejakTerjual > 90) return "Diskon agresif / Retur ke supplier";
            if (HariSejakTerjual > 30) return "Turunkan harga / Promosi";
            return "Pantau lebih lanjut";
        }

        // OVERLOADING METHOD — GetRekomendasi(bool) dengan detail nilai kerugian
        public string GetRekomendasi(bool tampilNilai)
            => tampilNilai
               ? $"{GetRekomendasi()} (nilai tertahan: Rp{NilaiStok:N0})"
               : GetRekomendasi();

        public override string ToString()
            => $"{NamaProduk} | Stok: {Stok} | Terjual: {TerjualPeriode} | Rekomendasi: {GetRekomendasi()}";
    }
}
