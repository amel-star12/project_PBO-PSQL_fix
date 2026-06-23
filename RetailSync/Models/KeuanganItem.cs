// ============================================================
//  MATERI: ENKAPSULASI + POLIMORFISME (Overloading)
//  FILE  : KeuanganItem.cs
//  TOPIK : - Enkapsulasi data keuangan dengan validasi
//          - Overloading constructor untuk berbagai skenario
//          - Computed property saldo
// ============================================================

using System;

namespace RetailSync.Models
{
    /// Satu entri dalam laporan keuangan (pemasukkan atau pengeluaran).
    /// Enkapsulasi memastikan nilai tidak bisa negatif dan kategori valid.
    public class KeuanganItem
    {
        private decimal _pemasukkan;
        private decimal _pengeluaran;
        private string  _kategori;

        public DateTime Tanggal     { get; set; }
        public string   Deskripsi   { get; set; } = string.Empty;
        public string   Metode      { get; set; } = "Tunai";

        public string Kategori
        {
            get => _kategori;
            set => _kategori = string.IsNullOrWhiteSpace(value) ? "Lainnya" : value.Trim();
        }

        public decimal Pemasukkan
        {
            get => _pemasukkan;
            set
            {
                if (value < 0) throw new ArgumentException("Pemasukkan tidak boleh negatif.");
                _pemasukkan = value;
            }
        }

        public decimal Pengeluaran
        {
            get => _pengeluaran;
            set
            {
                if (value < 0) throw new ArgumentException("Pengeluaran tidak boleh negatif.");
                _pengeluaran = value;
            }
        }

        // Computed
        public decimal Saldo      => Pemasukkan - Pengeluaran;
        public bool    IsPemasukkan => Pemasukkan > 0 && Pengeluaran == 0;

        // OVERLOADING CONSTRUCTOR — default (property initializer style)
        public KeuanganItem() { Tanggal = DateTime.Today; }

        // OVERLOADING CONSTRUCTOR — untuk entri pemasukkan
        public KeuanganItem(DateTime tanggal, string kategori, string deskripsi,
                            decimal pemasukkan, string metode = "Tunai")
        {
            Tanggal     = tanggal;
            Kategori    = kategori;
            Deskripsi   = deskripsi;
            Pemasukkan  = pemasukkan;
            Pengeluaran = 0;
            Metode      = metode;
        }

        // OVERLOADING CONSTRUCTOR — untuk entri pengeluaran (parameter berbeda: bool isPengeluaran)
        public KeuanganItem(DateTime tanggal, string kategori, string deskripsi,
                            decimal pengeluaran, bool isPengeluaran, string metode = "Tunai")
        {
            Tanggal     = tanggal;
            Kategori    = kategori;
            Deskripsi   = deskripsi;
            Pemasukkan  = 0;
            Pengeluaran = pengeluaran;
            Metode      = metode;
        }

        public override string ToString()
            => $"{Tanggal:dd/MM/yyyy} | {Kategori,-12} | {Deskripsi,-20} | " +
               $"+Rp{Pemasukkan:N0} / -Rp{Pengeluaran:N0}";
    }
}
