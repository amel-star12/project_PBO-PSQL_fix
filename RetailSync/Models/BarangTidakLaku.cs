using System;

namespace RetailSync.Models
{
    // Model khusus (ViewModel) untuk Laporan Cek Barang Tidak Laku
    public class BarangTidakLaku
    {
        public string NamaProduk { get; set; }
        public string Kategori { get; set; }
        public int Stok { get; set; }
        public int TerjualPeriode { get; set; }
        public DateTime? TerakhirTerjual { get; set; } // Nullable, karena bisa jadi belum pernah laku sama sekali
        public decimal NilaiStok { get; set; }

        public BarangTidakLaku(string namaProduk, string kategori, int stok, int terjualPeriode, DateTime? terakhirTerjual, decimal nilaiStok)
        {
            NamaProduk = namaProduk;
            Kategori = kategori;
            Stok = stok;
            TerjualPeriode = terjualPeriode;
            TerakhirTerjual = terakhirTerjual;
            NilaiStok = nilaiStok;
        }
    }
}