// ============================================================
//  MATERI: KOMPOSISI (Composition)
//  FILE  : Transaksi.cs
//  TOPIK : - Transaksi memiliki banyak ItemTransaksi (KOMPOSISI)
//          - ItemTransaksi TIDAK BISA ADA tanpa Transaksi
//          - Jika Transaksi dihapus, ItemTransaksi ikut dihapus
//          - Ini adalah hubungan "whole-part" yang kuat
//          - Enkapsulasi: Items tidak bisa dimanipulasi sembarangan
// ============================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RetailSync.Models
{
    /// Transaksi penjualan.
    ///
    /// KOMPOSISI dengan ItemTransaksi:
    /// - Transaksi adalah "WHOLE" (keseluruhan/pemilik)
    /// - ItemTransaksi adalah "PART" (bagian)
    /// - ItemTransaksi dibuat DI DALAM Transaksi dan tidak bisa berdiri sendiri
    /// - Jika Transaksi dibuang, semua ItemTransaksi juga hilang
    /// → Siklus hidup ItemTransaksi BERGANTUNG pada Transaksi
    public class Transaksi
    {
        // ---------------------------------------------------------
        // ENKAPSULASI — backing fields
        // ---------------------------------------------------------
        private int                  _idTransaksi;
        private int                  _idPengguna;
        private DateTime             _waktu;
        private string               _statusTransaksi;
        private readonly List<ItemTransaksi> _items;  // readonly: tidak bisa diganti list-nya

        public int      IdTransaksi     { get => _idTransaksi;     set => _idTransaksi = value; }
        public int      IdPengguna      { get => _idPengguna;      private set => _idPengguna = value; }
        public DateTime Waktu           { get => _waktu;           private set => _waktu = value; }

        public string StatusTransaksi
        {
            get => _statusTransaksi;
            private set
            {
                string[] valid = { "Draft", "Selesai", "Dibatalkan" };
                if (!Array.Exists(valid, s => s == value))
                    throw new ArgumentException($"Status tidak valid. Pilihan: {string.Join(", ", valid)}");
                _statusTransaksi = value;
            }
        }

        // ---------------------------------------------------------
        // KOMPOSISI — Items adalah bagian dari Transaksi
        // Tidak bisa diakses atau diubah langsung dari luar
        // ---------------------------------------------------------

        /// KOMPOSISI: daftar ItemTransaksi yang menjadi bagian dari Transaksi ini.
        /// Diekspos sebagai IReadOnlyList agar tidak bisa dimanipulasi dari luar.
        /// Penambahan item hanya lewat TambahItem().
  
        public IReadOnlyList<ItemTransaksi> Items => _items.AsReadOnly();

        // Computed properties dari komposisi
        public decimal TotalHarga   => _items.Sum(i => i.Subtotal);
        public int     TotalItem    => _items.Count;
        public int     TotalQuantity => _items.Sum(i => i.Jumlah);
        public bool    IsKosong      => _items.Count == 0;

        // ---------------------------------------------------------
        // Konstruktor
        // ---------------------------------------------------------
        public Transaksi(int idPengguna)
        {
            IdPengguna       = idPengguna;
            Waktu            = DateTime.Now;
            StatusTransaksi  = "Draft";
            _items           = new List<ItemTransaksi>();
        }

        public Transaksi(int id, int idPengguna, DateTime waktu, string status)
        {
            _idTransaksi    = id;
            IdPengguna      = idPengguna;
            Waktu           = waktu;
            StatusTransaksi = status;
            _items          = new List<ItemTransaksi>();
        }

        // ---------------------------------------------------------
        // KOMPOSISI — Operasi pada Parts hanya melalui Whole
        // ---------------------------------------------------------

        /// KOMPOSISI: Membuat dan menambahkan ItemTransaksi ke dalam Transaksi.
        /// ItemTransaksi dibuat di sini, bukan di luar — ini ciri khas Komposisi.
        public ItemTransaksi TambahItem(Produk produk, int jumlah)
        {
            if (StatusTransaksi != "Draft")
                throw new InvalidOperationException("Tidak bisa menambah item: transaksi sudah " + StatusTransaksi);
            if (produk == null) throw new ArgumentNullException(nameof(produk));
            if (produk.Stok < jumlah)
                throw new InvalidOperationException($"Stok tidak cukup. Tersedia: {produk.Stok}");

            // Cek apakah produk sudah ada — jika ya, tambah jumlahnya
            var existing = _items.FirstOrDefault(i => i.ProdukTerkait.IdProduk == produk.IdProduk);
            if (existing != null)
            {
                existing.Jumlah += jumlah;
                return existing;
            }

            var item = new ItemTransaksi(produk, jumlah);   // KOMPOSISI: dibuat di sini
            _items.Add(item);
            return item;
        }

        //KOMPOSISI: Menghapus item — bagian yang dihapus dari keseluruhan.
        public bool HapusItem(int idProduk)
        {
            if (StatusTransaksi != "Draft") return false;
            var item = _items.FirstOrDefault(i => i.ProdukTerkait.IdProduk == idProduk);
            if (item == null) return false;
            _items.Remove(item);
            return true;
        }

        /// Menyelesaikan transaksi — status berubah, items terkunci.
        public void Selesaikan()
        {
            if (IsKosong)
                throw new InvalidOperationException("Tidak bisa menyelesaikan transaksi kosong.");
            StatusTransaksi = "Selesai";
        }

        /// Membatalkan transaksi — semua item tidak lagi berlaku.
        public void Batalkan()
        {
            if (StatusTransaksi == "Selesai")
                throw new InvalidOperationException("Transaksi yang sudah selesai tidak bisa dibatalkan.");
            StatusTransaksi = "Dibatalkan";
            _items.Clear();  // KOMPOSISI: items dibuang bersama pembatalan
        }

        public string GetStruk()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"=== STRUK TRANSAKSI #{IdTransaksi} ===");
            sb.AppendLine($"Waktu  : {Waktu:dd/MM/yyyy HH:mm}");
            sb.AppendLine($"Status : {StatusTransaksi}");
            sb.AppendLine(new string('-', 35));
            foreach (var item in _items)
                sb.AppendLine(item.ToString());
            sb.AppendLine(new string('-', 35));
            sb.AppendLine($"TOTAL  : Rp{TotalHarga:N0}");
            return sb.ToString();
        }

        public override string ToString()
            => $"Transaksi #{IdTransaksi} | {Waktu:dd/MM/yyyy} | {TotalItem} item | Rp{TotalHarga:N0} | {StatusTransaksi}";
    }
}
