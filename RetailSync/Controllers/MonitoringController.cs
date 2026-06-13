using Npgsql;
using System;
using System.Data;
using RetailSync.Helpers;

namespace RetailSync.Controllers
{
    public class MonitoringController
    {
        // 1. Mengambil Total Pemasukkan (Dari Penjualan Kasir)
        public decimal GetTotalPemasukkan(DateTime start, DateTime end)
        {
            decimal total = 0;
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                string sql = "SELECT COALESCE(SUM(total), 0) FROM transaksi WHERE waktu >= @start AND waktu <= @end";
                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@start", start);
                cmd.Parameters.AddWithValue("@end", end);
                total = Convert.ToDecimal(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Gagal mengambil data pemasukkan: " + ex.Message, "Database Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
            return total;
        }

        // 2. Mengambil Total Pengeluaran (Dari Restock Barang x Harga Beli)
        public decimal GetTotalPengeluaran(DateTime start, DateTime end)
        {
            decimal total = 0;
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                string sql = @"
                    SELECT COALESCE(SUM(CAST(r.jumlah AS NUMERIC) * p.harga_beli), 0) 
                    FROM riwayat_restock r 
                    JOIN produk p ON r.id_produk = p.id_produk 
                    WHERE r.tanggal >= @start AND r.tanggal <= @end";

                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@start", start);
                cmd.Parameters.AddWithValue("@end", end);
                total = Convert.ToDecimal(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Gagal mengambil data pengeluaran: " + ex.Message, "Database Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
            return total;
        }

        // 3. Mengambil Riwayat Gabungan (Pemasukkan & Pengeluaran) untuk Tabel DataGridView
        public DataTable GetRiwayatKeuangan(DateTime start, DateTime end)
        {
            DataTable dt = new DataTable();
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                // PERBAIKAN: Alias kolom dipaksa berhuruf kecil semua (tanggal, kategori, deskripsi, pemasukkan, pengeluaran, saldo, metode)
                // agar klop secara case-sensitive dengan settingan DataPropertyName di UI.
                string sql = @"
                    SELECT 
                        to_char(t.waktu, 'DD/MM/YYYY HH24:MI') AS tanggal,
                        'Pemasukkan' AS kategori,
                        'Penjualan Kasir (Nota #' || t.id_transaksi || ')' AS deskripsi,
                        CAST(t.total AS NUMERIC) AS pemasukkan,
                        CAST(0 AS NUMERIC) AS pengeluaran,
                        '-' AS saldo,
                        'Tunai' AS metode,
                        t.waktu AS waktu_asli
                    FROM transaksi t
                    WHERE t.waktu >= @start AND t.waktu <= @end

                    UNION ALL

                    SELECT 
                        to_char(r.tanggal, 'DD/MM/YYYY HH24:MI') AS tanggal,
                        'Pengeluaran' AS kategori,
                        'Restock: ' || p.nama_produk || ' (' || r.jumlah || ' pcs)' AS deskripsi,
                        CAST(0 AS NUMERIC) AS pemasukkan,
                        CAST((CAST(r.jumlah AS NUMERIC) * p.harga_beli) AS NUMERIC) AS pengeluaran,
                        '-' AS saldo,
                        'Transfer Bank' AS metode,
                        r.tanggal AS waktu_asli
                    FROM riwayat_restock r
                    JOIN produk p ON r.id_produk = p.id_produk
                    WHERE r.tanggal >= @start AND r.tanggal <= @end

                    ORDER BY waktu_asli DESC";

                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@start", start);
                cmd.Parameters.AddWithValue("@end", end);

                using var reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Gagal mengambil riwayat keuangan: " + ex.Message, "Database Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
            return dt;
        }
    }
}