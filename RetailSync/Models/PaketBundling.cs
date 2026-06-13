using System;

namespace RetailSync.Models
{
    public class PaketBundling
    {
        public int IdPaket { get; set; }
        public string NamaPaket { get; set; }
        public string DaftarProduk { get; set; } // Berisi gabungan nama produk, misal: "Beras 5kg + Minyak 2L"
        public string Kategori { get; set; }
        public decimal HargaPaket { get; set; }
        public string Status { get; set; } // "Aktif" atau "Nonaktif"
        public int Terjual { get; set; }

        public PaketBundling(int id, string nama, string produk, string kategori, decimal harga, string status, int terjual)
        {
            IdPaket = id;
            NamaPaket = nama;
            DaftarProduk = produk;
            Kategori = kategori;
            HargaPaket = harga;
            Status = status;
            Terjual = terjual;
        }
    }
}