using Npgsql;
using System;
using System.Data;
using RetailSync.Helpers;

namespace RetailSync.Controllers
{
    public class TransaksiController
    {
        /// <summary>
        /// Mengambil data riwayat transaksi beserta summary totalnya berdasarkan rentang tanggal.
        /// </summary>
        public DataTable GetRiwayatTransaksi(DateTime startDate, DateTime endDate, out int totalTransaksi, out decimal totalPemasukan)
        {
            DataTable dt = new DataTable();
            totalTransaksi = 0;
            totalPemasukan = 0;

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                // 1. Query untuk mengisi DataGridView
                // Menggunakan STRING_AGG agar item-item dalam satu nota tergabung dalam satu sel "Produk"
                string queryGrid = @"
                    SELECT 
                        t.id_transaksi AS no_nota,
                        t.waktu AS waktu_transaksi,
                        p.nama AS nama_kasir,
                        STRING_AGG(pr.nama_produk || ' (x' || it.jumlah || ')', ', ') AS detail_produk,
                        t.total
                    FROM transaksi t
                    JOIN pengguna p ON t.id_pengguna = p.id_pengguna
                    JOIN item_transaksi it ON t.id_transaksi = it.id_transaksi
                    JOIN produk pr ON it.id_produk = pr.id_produk
                    WHERE t.waktu::date >= @start AND t.waktu::date <= @end
                    GROUP BY t.id_transaksi, t.waktu, p.nama, t.total
                    ORDER BY t.waktu DESC;";

                using var cmdGrid = new NpgsqlCommand(queryGrid, conn);
                cmdGrid.Parameters.AddWithValue("@start", startDate.Date);
                cmdGrid.Parameters.AddWithValue("@end", endDate.Date);

                using var readerGrid = cmdGrid.ExecuteReader();
                dt.Load(readerGrid);

                // 2. Query untuk menghitung Summary (Label Total Transaksi & Total Pemasukkan)
                string querySum = @"
                    SELECT 
                        COUNT(id_transaksi) as total_trx, 
                        COALESCE(SUM(total), 0) as total_uang 
                    FROM transaksi
                    WHERE waktu::date >= @start AND waktu::date <= @end;";

                using var cmdSum = new NpgsqlCommand(querySum, conn);
                cmdSum.Parameters.AddWithValue("@start", startDate.Date);
                cmdSum.Parameters.AddWithValue("@end", endDate.Date);

                using var readerSum = cmdSum.ExecuteReader();
                if (readerSum.Read())
                {
                    totalTransaksi = Convert.ToInt32(readerSum["total_trx"]);
                    totalPemasukan = Convert.ToDecimal(readerSum["total_uang"]);
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Gagal mengambil data transaksi: " + ex.Message, "Error Database", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }

            return dt;
        }
    }
}