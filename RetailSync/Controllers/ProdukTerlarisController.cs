using Npgsql;
using RetailSync.Helpers;
using System;
using System.Data;

namespace RetailSync.Controllers
{
    public class ProdukTerlarisController
    {
        // Fungsi untuk mengambil data Produk Terlaris (Grid 1)
        public DataTable GetProdukTerlaris(DateTime tanggal)
        {
            DataTable dt = new DataTable();
            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                if (conn == null) return dt;
                conn.Open();

                // Disesuaikan: menggunakan t.waktu
                string sql = @"
                    SELECT 
                        p.nama_produk, 
                        SUM(it.jumlah) AS terjual, 
                        SUM(it.jumlah * it.harga_satuan) AS total_penjualan
                    FROM item_transaksi it
                    JOIN transaksi t ON it.id_transaksi = t.id_transaksi
                    JOIN produk p ON it.id_produk = p.id_produk
                    WHERE DATE(t.waktu) = @tanggal
                    GROUP BY p.id_produk, p.nama_produk
                    ORDER BY terjual DESC";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tanggal", tanggal.Date);
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // Fungsi untuk mengambil data Rincian/Detail Transaksi (Grid 2)
        public DataTable GetDetailTransaksi(DateTime tanggal)
        {
            DataTable dt = new DataTable();
            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                if (conn == null) return dt;
                conn.Open();

                // Disesuaikan: t.waktu, t.total, dan join ke tabel pengguna untuk ambil nama kasir
                string sql = @"
                    SELECT 
                        t.id_transaksi, 
                        t.waktu, 
                        'Umum' AS pelanggan, 
                        t.total, 
                        pg.nama AS nama_kasir
                    FROM transaksi t
                    LEFT JOIN pengguna pg ON t.id_pengguna = pg.id_pengguna
                    WHERE DATE(t.waktu) = @tanggal
                    ORDER BY t.waktu DESC";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tanggal", tanggal.Date);
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // Fungsi untuk mengambil data Ringkasan (Total Penjualan, Transaksi, Produk)
        public (decimal totalOmset, int totalTransaksi, int totalProduk) GetRingkasanHariIni(DateTime tanggal)
        {
            decimal omset = 0;
            int transaksi = 0;
            int produk = 0;

            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                if (conn == null) return (omset, transaksi, produk);
                conn.Open();

                // Disesuaikan: total dan waktu
                string sql = @"
                    SELECT 
                        COALESCE(SUM(total), 0) AS omset,
                        COUNT(id_transaksi) AS total_tx,
                        COALESCE((SELECT SUM(jumlah) FROM item_transaksi it 
                                  JOIN transaksi tx ON it.id_transaksi = tx.id_transaksi 
                                  WHERE DATE(tx.waktu) = @tanggal), 0) AS total_qty
                    FROM transaksi
                    WHERE DATE(waktu) = @tanggal";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tanggal", tanggal.Date);
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            omset = reader.GetDecimal(0);
                            transaksi = reader.GetInt32(1);
                            produk = Convert.ToInt32(reader.GetValue(2));
                        }
                    }
                }
            }
            return (omset, transaksi, produk);
        }
    }
}