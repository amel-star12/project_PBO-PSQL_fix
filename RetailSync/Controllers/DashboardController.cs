using Npgsql;
using RetailSync.Helpers;
using System;
using System.Windows.Forms;

namespace RetailSync.Controllers
{
    public class DashboardController
    {
        // Fungsi ini menggunakan parameter 'out' agar bisa mengembalikan banyak nilai sekaligus
        public void LoadDashboardData(out decimal jualHari, out int trxHari, out int stokMenipis, out int stokHabis, out int totalProduk, out decimal jualBulan, out int trxBulan)
        {
            // Set nilai default awal
            jualHari = 0; trxHari = 0; stokMenipis = 0; stokHabis = 0; totalProduk = 0; jualBulan = 0; trxBulan = 0;

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                // QUERY CERDAS: Mengambil 7 data statistik berbeda dalam 1 kali eksekusi!
                string query = @"
                    SELECT 
                        (SELECT COALESCE(SUM(total), 0) FROM transaksi WHERE DATE(waktu) = CURRENT_DATE) AS jual_hari,
                        (SELECT COUNT(*) FROM transaksi WHERE DATE(waktu) = CURRENT_DATE) AS trx_hari,
                        (SELECT COUNT(*) FROM produk WHERE stok > 0 AND stok <= 10) AS stok_menipis,
                        (SELECT COUNT(*) FROM produk WHERE stok <= 0) AS stok_habis,
                        (SELECT COUNT(*) FROM produk) AS total_produk,
                        (SELECT COALESCE(SUM(total), 0) FROM transaksi WHERE EXTRACT(MONTH FROM waktu) = EXTRACT(MONTH FROM CURRENT_DATE) AND EXTRACT(YEAR FROM waktu) = EXTRACT(YEAR FROM CURRENT_DATE)) AS jual_bulan,
                        (SELECT COUNT(*) FROM transaksi WHERE EXTRACT(MONTH FROM waktu) = EXTRACT(MONTH FROM CURRENT_DATE) AND EXTRACT(YEAR FROM waktu) = EXTRACT(YEAR FROM CURRENT_DATE)) AS trx_bulan;
                ";

                using var cmd = new NpgsqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    jualHari = Convert.ToDecimal(reader["jual_hari"]);
                    trxHari = Convert.ToInt32(reader["trx_hari"]);
                    stokMenipis = Convert.ToInt32(reader["stok_menipis"]);
                    stokHabis = Convert.ToInt32(reader["stok_habis"]);
                    totalProduk = Convert.ToInt32(reader["total_produk"]);
                    jualBulan = Convert.ToDecimal(reader["jual_bulan"]);
                    trxBulan = Convert.ToInt32(reader["trx_bulan"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data statistik Dashboard: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}