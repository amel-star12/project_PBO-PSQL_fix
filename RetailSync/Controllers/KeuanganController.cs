using Npgsql;
using RetailSync.Helpers; // Memanggil folder tempat DatabaseHelper Anda berada
using RetailSync.Models;
using System;
using System.Collections.Generic;

namespace RetailSync.Controllers
{
    public class KeuanganController
    {
        public List<KeuanganItem> GetLaporanKeuangan(DateTime startDate, DateTime endDate)
        {
            List<KeuanganItem> daftarLaporan = new List<KeuanganItem>();

            // Gunakan DatabaseHelper milik Anda di sini!
            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                if (conn == null) return daftarLaporan;

                conn.Open();

                // Query mengambil data dari database
                string query = @"
                    SELECT 
                        waktu AS tanggal, 
                        'Penjualan' AS kategori, 
                        'Transaksi #' || id_transaksi AS deskripsi, 
                        total AS pemasukkan, 
                        0 AS pengeluaran, 
                        'Transfer/Cash' AS metode
                    FROM transaksi 
                    WHERE waktu >= @start AND waktu <= @end
                    ORDER BY tanggal ASC;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@start", startDate);
                    cmd.Parameters.AddWithValue("@end", endDate);

                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            daftarLaporan.Add(new KeuanganItem
                            {
                                Tanggal = Convert.ToDateTime(reader["tanggal"]),
                                Kategori = reader["kategori"].ToString() ?? "",
                                Deskripsi = reader["deskripsi"].ToString() ?? "",
                                Pemasukkan = Convert.ToDecimal(reader["pemasukkan"]),
                                Pengeluaran = Convert.ToDecimal(reader["pengeluaran"]),
                                Metode = reader["metode"].ToString() ?? ""
                            });
                        }
                    }
                }
            }

            return daftarLaporan;
        }
    }
}