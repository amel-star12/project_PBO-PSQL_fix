using System;

namespace RetailSync.Models
{
    public class KeuanganItem
    {
        public DateTime Tanggal { get; set; }
        public string Kategori { get; set; } = string.Empty;
        public string Deskripsi { get; set; } = string.Empty;
        public decimal Pemasukkan { get; set; }
        public decimal Pengeluaran { get; set; }
        public string Metode { get; set; } = string.Empty;
    }
}