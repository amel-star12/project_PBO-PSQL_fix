// ============================================================
//  MATERI: ENKAPSULASI + POLIMORFISME (Overloading)
//  FILE  : ProdukItem.cs (ViewModel/Display Model)
//  TOPIK : - Model tampilan untuk grid/tabel inventori
//          - Computed properties (kalkulasi dari dalam)
//          - Overloading method GetStatusLabel()
// ============================================================

using System;

namespace RetailSync.Models
{
    /// ViewModel untuk menampilkan produk di grid inventori.
    /// Menggabungkan data Produk + info kategori + status kalkulasi.
    /// Enkapsulasi menjaga logika status di dalam kelas, bukan di View.
    public class ProdukItem
    {
        public int      IdProduk    { get; set; }
        public string   NamaProduk  { get; set; }
        public string   Kategori    { get; set; }
        public decimal  Harga       { get; set; }
        public int      Stok        { get; set; }
        public DateTime? TglExpired { get; set; }

        // ENKAPSULASI — logika status ada di dalam kelas, bukan di View/Controller
        public bool IsExpired => TglExpired.HasValue && TglExpired.Value < DateTime.Today;

        /// >Status stok dihitung otomatis — View tidak perlu tahu logikanya
        public string StatusStok
        {
            get
            {
                if (Stok == 0)      return "Habis";
                if (Stok <= 5)      return "Kritis";
                if (Stok <= 10)     return "Menipis";
                return "Tersedia";
            }
        }

        public string StatusExpired => IsExpired ? "EXPIRED" : TglExpired.HasValue
            ? $"Exp: {TglExpired.Value:dd/MM/yy}"
            : "-";

        // OVERLOADING — GetStatusLabel() tanpa parameter (singkat)
        public string GetStatusLabel() => $"{StatusStok} | {StatusExpired}";

        // OVERLOADING — GetStatusLabel(bool) dengan parameter (lebih detail)
        public string GetStatusLabel(bool tampilHarga)
            => tampilHarga
               ? $"{StatusStok} | {StatusExpired} | Rp{Harga:N0}"
               : GetStatusLabel();

        public ProdukItem() { }
    }
}
