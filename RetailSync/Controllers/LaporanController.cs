using Npgsql;
using System;
using System.Data;
using RetailSync.Helpers;

namespace RetailSync.Controllers
{
    public class LaporanController
    {
        // 1. Mengambil data Rangkuman (Total Penjualan, Total Transaksi, Produk Terjual) khusus Hari Ini
        public void GetSummaryHarian(out decimal totalPenjualan, out int totalTransaksi, out int produkTerjual)
        {
            totalPenjualan = 0;
            totalTransaksi = 0;
            produkTerjual = 0;

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                // Total Penjualan & Total Transaksi
                string qTransaksi = "SELECT COALESCE(SUM(total), 0) AS uang, COUNT(id_transaksi) AS trx FROM transaksi WHERE DATE(waktu) = CURRENT_DATE";
                using (var cmd1 = new NpgsqlCommand(qTransaksi, conn))
                using (var reader1 = cmd1.ExecuteReader())
                {
                    if (reader1.Read())
                    {
                        totalPenjualan = Convert.ToDecimal(reader1["uang"]);
                        totalTransaksi = Convert.ToInt32(reader1["trx"]);
                    }
                }

                // Produk Fisik Terjual (Pcs)
                string qItem = "SELECT COALESCE(SUM(it.jumlah), 0) FROM item_transaksi it JOIN transaksi t ON it.id_transaksi = t.id_transaksi WHERE DATE(t.waktu) = CURRENT_DATE";
                using (var cmd2 = new NpgsqlCommand(qItem, conn))
                {
                    produkTerjual = Convert.ToInt32(cmd2.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Gagal memuat summary harian: " + ex.Message);
            }
        }

        // 2. Mengambil data Produk Terlaris Hari Ini (Untuk DataGridView 1)
        public DataTable GetProdukTerlarisHarian()
        {
            DataTable dt = new DataTable();
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                string query = @"
                    SELECT 
                        ROW_NUMBER() OVER(ORDER BY SUM(it.jumlah) DESC) as no_urut,
                        p.nama_produk, 
                        SUM(it.jumlah) as total_terjual, 
                        SUM(it.subtotal) as total_penjualan
                    FROM item_transaksi it
                    JOIN transaksi t ON it.id_transaksi = t.id_transaksi
                    JOIN produk p ON it.id_produk = p.id_produk
                    WHERE DATE(t.waktu) = CURRENT_DATE
                    GROUP BY p.id_produk, p.nama_produk
                    ORDER BY total_terjual DESC
                    LIMIT 10"; // Ambil Top 10 terlaris

                using var cmd = new NpgsqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Gagal mengambil data produk terlaris: " + ex.Message);
            }
            return dt;
        }

        // 3. Mengambil Detail Transaksi Hari Ini (Untuk DataGridView 2)
        public DataTable GetDetailTransaksiHarian()
        {
            DataTable dt = new DataTable();
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                // Catatan: Karena di database tidak ada tabel pelanggan, kita tulis 'Umum' 
                string query = @"
                    SELECT 
                        t.id_transaksi as no_transaksi,
                        to_char(t.waktu, 'HH24:MI:SS') as waktu_transaksi,
                        'Umum' as pelanggan,
                        t.total,
                        pg.nama as nama_kasir
                    FROM transaksi t
                    JOIN pengguna pg ON t.id_pengguna = pg.id_pengguna
                    WHERE DATE(t.waktu) = CURRENT_DATE
                    ORDER BY t.waktu DESC";

                using var cmd = new NpgsqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Gagal mengambil detail transaksi: " + ex.Message);
            }
            return dt;
        }
    }
}