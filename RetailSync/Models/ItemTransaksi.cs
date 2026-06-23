// ============================================================
//  MATERI: ASOSIASI (Association)
//  FILE  : ItemTransaksi.cs
//  TOPIK : - ItemTransaksi BERASOSIASI dengan Produk
//          - Hubungan many-to-one: banyak ItemTransaksi ke 1 Produk
//          - Keduanya bisa hidup mandiri (bukan Komposisi)
//          - ItemTransaksi "tahu tentang" Produk, tapi tidak "memiliki"
//          - Enkapsulasi: harga dikunci saat transaksi
// ============================================================

using System;

namespace RetailSync.Models
{
    /// ItemTransaksi merepresentasikan satu baris item dalam sebuah transaksi.
    ///
    /// ASOSIASI: ItemTransaksi BERASOSIASI dengan Produk.
    /// - Many-to-one: banyak ItemTransaksi bisa merujuk ke 1 Produk yang sama.
    /// - Produk bisa tetap ada meski semua ItemTransaksi dihapus.
    /// - ItemTransaksi bisa tetap ada (sebagai catatan) meski Produk dihapus.
    /// → Ini adalah hubungan ASOSIASI, bukan Komposisi/Agregasi.
    public class ItemTransaksi
    {
        // ---------------------------------------------------------
        // ENKAPSULASI — field private
        // ---------------------------------------------------------
        private int     _idItemTransaksi;
        private int     _idTransaksi;
        private int     _jumlah;
        private decimal _hargaSatuan;   // dikunci saat transaksi, tidak ikut perubahan harga produk

        public int     IdItemTransaksi { get => _idItemTransaksi; private set => _idItemTransaksi = value; }
        public int     IdTransaksi     { get => _idTransaksi;     set => _idTransaksi = value; }
        public int     Jumlah
        {
            get => _jumlah;
            set
            {
                if (value <= 0) throw new ArgumentException("Jumlah item harus lebih dari 0.");
                _jumlah = value;
            }
        }

        /// Harga satuan DIKUNCI saat transaksi dibuat.
        /// Ini penting: jika harga produk naik besok, transaksi hari ini tetap memakai harga lama.
        /// Tidak bisa diubah setelah transaksi selesai.
        public decimal HargaSatuan
        {
            get => _hargaSatuan;
            private set
            {
                if (value < 0) throw new ArgumentException("Harga satuan tidak boleh negatif.");
                _hargaSatuan = value;
            }
        }

        // Computed property
        public decimal Subtotal => HargaSatuan * Jumlah;

        // ---------------------------------------------------------
        // ASOSIASI — ItemTransaksi "mengenal" Produk
        // Produk disimpan sebagai referensi; keduanya independen

        /// ASOSIASI: referensi ke Produk yang dibeli.
        /// Produk adalah entitas mandiri yang di-asosiasikan ke item ini.
        public Produk ProdukTerkait { get; private set; }

        // ---------------------------------------------------------
        // Konstruktor

        /// Membuat item transaksi dari Produk yang sudah ada (ASOSIASI).
        /// Harga jual produk dikunci ke HargaSatuan saat ini.
        public ItemTransaksi(Produk produk, int jumlah)
        {
            ProdukTerkait = produk ?? throw new ArgumentNullException(nameof(produk));
            Jumlah        = jumlah;
            HargaSatuan   = produk.HargaJual;   // KUNCI harga saat transaksi
        }

        /// Konstruktor alternatif: dari data database (sudah ada ID, harga historis).
        /// OVERLOADING constructor — signature berbeda.
        public ItemTransaksi(int idItem, int idTransaksi, Produk produk, int jumlah, decimal hargaSatuanHistoris)
        {
            IdItemTransaksi = idItem;
            IdTransaksi     = idTransaksi;
            ProdukTerkait   = produk ?? throw new ArgumentNullException(nameof(produk));
            Jumlah          = jumlah;
            HargaSatuan     = hargaSatuanHistoris;
        }

        public string GetNamaProduk() => ProdukTerkait?.NamaProduk ?? "(produk tidak dikenal)";

        public override string ToString()
            => $"{GetNamaProduk()} x{Jumlah} @ Rp{HargaSatuan:N0} = Rp{Subtotal:N0}";
    }
}
