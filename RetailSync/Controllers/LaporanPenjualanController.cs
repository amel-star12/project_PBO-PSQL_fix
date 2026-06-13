using Npgsql;
using RetailSync.Helpers;
using System;
using System.Data;

// PERHATIKAN: Namespace-nya harus "RetailSync.Controllers", bukan "RetailSync.LaporanPenjualanController"
namespace RetailSync.Controllers
{
    public class LaporanPenjualanController
    {
        public DataTable GetRiwayatPenjualan(DateTime start, DateTime end)
        {
            DataTable dt = new DataTable();
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                string sql = @"
                    SELECT 
                        ROW_NUMBER() OVER(ORDER BY waktu DESC) AS no_urut,
                        to_char(waktu, 'DD/MM/YYYY HH24:MI') AS waktu_transaksi,
                        kasir_id,
                        nama_produk,
                        total_harga
                    FROM transaksi_penjualan
                    WHERE waktu >= @start AND waktu <= @end
                    ORDER BY waktu DESC";

                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@start", start);
                cmd.Parameters.AddWithValue("@end", end);

                using var reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Gagal mengambil data laporan: " + ex.Message);
            }
            return dt;
        }

        public int GetTotalTransaksi(DateTime start, DateTime end)
        {
            int total = 0;
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                string sql = "SELECT COUNT(*) FROM transaksi_penjualan WHERE waktu >= @start AND waktu <= @end";
                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@start", start);
                cmd.Parameters.AddWithValue("@end", end);
                total = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Gagal menghitung transaksi: " + ex.Message);
            }
            return total;
        }

        public decimal GetTotalPemasukkan(DateTime start, DateTime end)
        {
            decimal total = 0;
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                string sql = "SELECT COALESCE(SUM(total_harga), 0) FROM transaksi_penjualan WHERE waktu >= @start AND waktu <= @end";
                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@start", start);
                cmd.Parameters.AddWithValue("@end", end);
                total = Convert.ToDecimal(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Gagal menghitung pemasukkan: " + ex.Message);
            }
            return total;
        }
    }
}