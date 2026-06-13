using Npgsql;
using RetailSync.Models;
using System;
using System.Collections.Generic;

namespace RetailSync.Controllers
{
    public class BundlingController
    {
        // Gunakan connString Anda yang baru
        private string connString = "Host=localhost;Port=5432;Username=postgres;Password=nadiv17!;Database=Retail_Sync_PSQL-PBO";

        public List<PaketBundling> GetSemuaPaket()
        {
            List<PaketBundling> listPaket = new List<PaketBundling>();

            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    // QUERY FIX: Menggunakan DISTINCT di dalam Subquery untuk memangkas baris bayangan/ganda akibat relasi transaksi
                    string sql = @"
                        SELECT 
                            pb.id_paket, 
                            pb.nama_paket, 
                            COALESCE(prod.daftar_produk, '-') AS daftar_produk,
                            COALESCE(k.nama_kategori, 'Tanpa Kategori') AS nama_kategori, 
                            pb.harga_paket, 
                            pb.is_aktif, 
                            COALESCE(trans.total_terjual, 0) AS total_terjual
                        FROM paket_bundling pb
                        LEFT JOIN kategori k ON pb.id_kategori = k.id_kategori
                        
                        -- Subquery 1: Menggabungkan produk unik berdasarkan id_paket
                        LEFT JOIN (
                            SELECT DISTINCT ip.id_paket, STRING_AGG(DISTINCT p.nama_produk, ', ') AS daftar_produk
                            FROM item_paket ip
                            JOIN produk p ON ip.id_produk = p.id_produk
                            GROUP BY ip.id_paket
                        ) prod ON pb.id_paket = prod.id_paket
                        
                        -- Subquery 2: Menghitung total barang terjual per paket bersih
                        LEFT JOIN (
                            SELECT id_paket, CAST(SUM(jumlah) AS INTEGER) AS total_terjual
                            FROM item_transaksi
                            GROUP BY id_paket
                        ) trans ON pb.id_paket = trans.id_paket
                        
                        ORDER BY pb.id_paket ASC";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = reader.GetInt32(0);
                            string nama = reader.GetString(1);
                            string produk = reader.GetString(2);
                            string kategori = reader.GetString(3);
                            decimal harga = reader.GetDecimal(4);
                            bool isAktif = reader.GetBoolean(5);
                            int terjual = Convert.ToInt32(reader[6]);

                            string status = isAktif ? "Aktif" : "Nonaktif";

                            listPaket.Add(new PaketBundling(id, nama, produk, kategori, harga, status, terjual));
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Menangkap error jika sewaktu-waktu database bermasalah
                    System.Windows.Forms.MessageBox.Show("Error Database Bundling: " + ex.Message, "Database Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                }
            }
            return listPaket;
        }
    }
}