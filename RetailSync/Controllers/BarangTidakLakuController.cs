using Npgsql;
using RetailSync.Models;
using System;
using System.Collections.Generic;

namespace RetailSync.Controllers
{
    public class BarangTidakLakuController
    {
        private string connString = "Host=localhost;Port=5432;Username=postgres;Password=nadiv17!;Database=Retail_Sync_PSQL-PBO";

        public List<BarangTidakLaku> GetBarangTidakLaku()
        {
            List<BarangTidakLaku> listBarang = new List<BarangTidakLaku>();

            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    // QUERY YANG SUDAH DIPERBAIKI SYNTAX-NYA
                    string sql = @"
                        SELECT 
                            p.nama_produk, 
                            COALESCE(k.nama_kategori, 'Tanpa Kategori') AS kategori, 
                            p.stok, 
                            CAST(COALESCE(SUM(it.jumlah), 0) AS INTEGER) AS total_terjual, 
                            MAX(t.waktu) AS terakhir_terjual, 
                            (p.stok * p.harga_beli) AS nilai_stok
                        FROM produk p
                        LEFT JOIN kategori k ON p.id_kategori = k.id_kategori
                        LEFT JOIN item_transaksi it ON p.id_produk = it.id_produk
                        LEFT JOIN transaksi t ON it.id_transaksi = t.id_transaksi
                        GROUP BY p.id_produk, p.nama_produk, k.nama_kategori, p.stok, p.harga_beli
                        ORDER BY total_terjual ASC, p.stok DESC";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string namaProduk = reader.GetString(0);
                            string kategori = reader.GetString(1);
                            int stok = reader.GetInt32(2);

                            // Menggunakan indexer [3] dan Convert jauh lebih aman dari error casting Int64
                            int terjual = Convert.ToInt32(reader[3]);

                            DateTime? terakhirTerjual = reader.IsDBNull(4) ? (DateTime?)null : reader.GetDateTime(4);
                            decimal nilaiStok = reader.GetDecimal(5);

                            listBarang.Add(new BarangTidakLaku(namaProduk, kategori, stok, terjual, terakhirTerjual, nilaiStok));
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Menampilkan pesan error asli jika query bermasalah saat runtime debugging
                    System.Windows.Forms.MessageBox.Show("Error Database Detail: " + ex.Message);
                }
            }
            return listBarang;
        }
    }
}