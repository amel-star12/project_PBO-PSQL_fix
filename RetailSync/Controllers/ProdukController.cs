using Npgsql;
using RetailSync.Helpers; // Memanggil folder tempat DatabaseHelper Anda berada
using RetailSync.Models;
using System;
using System.Collections.Generic;

namespace RetailSync.Controllers
{
    public class ProdukController
    {
        public List<Produk> AmbilSemuaProduk()
        {
            var list = new List<Produk>();
            string sql = "SELECT id_produk, nama_produk, id_kategori, harga_beli, harga_jual, stok FROM produk ORDER BY id_produk";

            // Menggunakan DatabaseHelper milik Anda dengan struktur blok using yang aman
            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                if (conn == null) return list;

                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Produk(
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetInt32(2),
                                reader.GetDecimal(3),
                                reader.GetDecimal(4),
                                reader.GetInt32(5)
                            ));
                        }
                    }
                }
            } // Koneksi otomatis ditutup dan dibersihkan di sini

            return list;
        }

        public void TambahProduk(Produk p)
        {
            string sql = @"INSERT INTO produk (nama_produk, id_kategori, harga_beli, harga_jual, stok) 
                           VALUES (@nama, @kat, @hbeli, @hjual, @stok)";

            // Menggunakan DatabaseHelper milik Anda dengan struktur blok using yang aman
            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                if (conn == null) return;

                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("nama", p.NamaProduk);
                    cmd.Parameters.AddWithValue("kat", p.IdKategori);
                    cmd.Parameters.AddWithValue("hbeli", p.HargaBeli);
                    cmd.Parameters.AddWithValue("hjual", p.HargaJual);
                    cmd.Parameters.AddWithValue("stok", p.Stok);

                    cmd.ExecuteNonQuery();
                }
            } // Koneksi otomatis ditutup dan dibersihkan di sini
        }
    }
}