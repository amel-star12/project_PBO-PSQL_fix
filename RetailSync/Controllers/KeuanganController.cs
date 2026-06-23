using Npgsql;
using RetailSync.Helpers;
using RetailSync.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace RetailSync.Controllers
{
    public class KeuanganController
    {
        public List<KeuanganItem> GetLaporanKeuangan(DateTime startDate, DateTime endDate)
        {
            List<KeuanganItem> daftarLaporan = new List<KeuanganItem>();

            try
            {
                // Menggunakan modern using statement
                using var conn = DatabaseHelper.GetConnection();
                if (conn == null) return daftarLaporan;

                conn.Open();

                // QUERY SAKTI: UNION ALL (Menggabungkan 2 Tabel Berbeda)
                string query = @"
                    SELECT * FROM (
                        -- 1. DATA PEMASUKAN (Dari Tabel Transaksi Kasir)
                        SELECT 
                            waktu AS tanggal, 
                            'Penjualan' AS kategori, 
                            'Transaksi #' || id_transaksi AS deskripsi, 
                            total AS pemasukkan, 
                            0 AS pengeluaran, 
                            'Kas/Transfer' AS metode
                        FROM transaksi 
                        WHERE waktu >= @start AND waktu <= @end
                        
                        UNION ALL
                        
                        -- 2. DATA PENGELUARAN (Dari Tabel Riwayat Restock Manager)
                        SELECT 
                            r.tanggal AS tanggal, 
                            'Pengeluaran' AS kategori, 
                            'Restock ' || r.jumlah || ' unit ' || p.nama_produk AS deskripsi, 
                            0 AS pemasukkan, 
                            (r.jumlah * p.harga_beli) AS pengeluaran, 
                            'Kas/Transfer' AS metode
                        FROM riwayat_restock r
                        JOIN produk p ON r.id_produk = p.id_produk
                        WHERE r.tanggal >= @start AND r.tanggal <= @end
                    ) AS rekap_keuangan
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
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat laporan keuangan: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return daftarLaporan;
        }
    }
}