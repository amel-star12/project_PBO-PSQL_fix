using Npgsql;
using System;
using System.Data;
using RetailSync.Helpers;

namespace RetailSync.Controllers
{
    public class StokController
    {
        // 1. Mengambil data untuk 4 kotak Summary di atas (Dashboard)
        public void GetSummaryStok(out int totalProduk, out int stokMasukHariIni, out int stokKeluarHariIni, out int stokMenipis)
        {
            totalProduk = 0;
            stokMasukHariIni = 0;
            stokKeluarHariIni = 0;
            stokMenipis = 0;

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                // Total jenis produk
                using (var cmd1 = new NpgsqlCommand("SELECT COUNT(id_produk) FROM produk", conn))
                    totalProduk = Convert.ToInt32(cmd1.ExecuteScalar());

                // Stok Menipis (stok antara 1 sampai 10)
                using (var cmd2 = new NpgsqlCommand("SELECT COUNT(id_produk) FROM produk WHERE stok > 0 AND stok <= 10", conn))
                    stokMenipis = Convert.ToInt32(cmd2.ExecuteScalar());

                // Stok Keluar Hari Ini (Dihitung otomatis dari item_transaksi kasir hari ini)
                string qKeluar = @"
                    SELECT COALESCE(SUM(it.jumlah), 0) 
                    FROM item_transaksi it 
                    JOIN transaksi t ON it.id_transaksi = t.id_transaksi 
                    WHERE t.waktu::date = CURRENT_DATE";
                using (var cmd3 = new NpgsqlCommand(qKeluar, conn))
                    stokKeluarHariIni = Convert.ToInt32(cmd3.ExecuteScalar());

                // Stok Masuk Hari Ini (Karena di skema kita tidak ada tabel pembelian, kita asumsikan 0 dulu, 
                // atau bisa disesuaikan nanti jika ada tabel restock/pembelian)
                stokMasukHariIni = 0;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Gagal memuat summary stok: " + ex.Message);
            }
        }

        // 2. Mengambil data untuk DataGridView dengan fitur Pencarian dan Filter
        // 2. Mengambil data untuk DataGridView dengan fitur Pencarian dan Filter
        public DataTable GetDaftarStokOtomatis(string keyword, string statusFilter, string kategoriFilter)
        {
            DataTable dt = new DataTable();
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                // 🎯 PERBAIKAN: Tangani teks placeholder agar tidak ikut ter-query
                if (string.IsNullOrWhiteSpace(keyword) || keyword == "Cari Produk...")
                {
                    keyword = ""; // Kosongkan agar menampilkan semua produk
                }

                // Query canggih: Mengambil status dan perubahan terakhir berdasarkan riwayat transaksi kasir
                string query = @"
            SELECT 
                p.id_produk,
                p.nama_produk,
                k.nama_kategori,
                p.stok,
                COALESCE(
                    (SELECT to_char(MAX(t.waktu), 'DD/MM/YYYY HH24:MI') 
                     FROM item_transaksi it 
                     JOIN transaksi t ON it.id_transaksi = t.id_transaksi 
                     WHERE it.id_produk = p.id_produk), 
                    '-'
                ) AS perubahan_terakhir,
                CASE 
                    WHEN EXISTS (SELECT 1 FROM item_transaksi WHERE id_produk = p.id_produk) THEN 'Otomatis (Kasir)' 
                    ELSE 'Manual (Admin)' 
                END AS sumber,
                CASE 
                    WHEN p.stok = 0 THEN 'Habis'
                    WHEN p.stok <= 10 THEN 'Menipis'
                    ELSE 'Tersedia'
                END AS status
            FROM produk p
            JOIN kategori k ON p.id_kategori = k.id_kategori
            WHERE p.nama_produk ILIKE @keyword ";

                // Tambahkan Filter Kategori (jika dipilih selain "Semua Kategori")
                if (!string.IsNullOrEmpty(kategoriFilter) && kategoriFilter != "Semua Kategori")
                {
                    if (kategoriFilter == "Cemilan") kategoriFilter = "Camilan"; // Penyesuaian nama DB
                    query += " AND k.nama_kategori = @kategori ";
                }

                // Kita masukkan ke Subquery/CTE sementara agar bisa filter berdasarkan alias 'status'
                string finalQuery = $"SELECT * FROM ({query}) as sub WHERE 1=1 ";

                // Tambahkan Filter Status (Tersedia, Habis, Menipis)
                if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "Semua Status")
                {
                    finalQuery += " AND status = @status ";
                }

                finalQuery += " ORDER BY id_produk ASC";

                using var cmd = new NpgsqlCommand(finalQuery, conn);

                // Parameter pencarian (sudah aman dari teks 'Cari Produk...')
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                if (!string.IsNullOrEmpty(kategoriFilter) && kategoriFilter != "Semua Kategori")
                    cmd.Parameters.AddWithValue("@kategori", kategoriFilter);

                if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "Semua Status")
                    cmd.Parameters.AddWithValue("@status", statusFilter);

                using var reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Gagal mengambil daftar stok: " + ex.Message);
            }
            return dt;
        }
    }
}