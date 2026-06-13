using Npgsql;
using System;
using System.Data;
using RetailSync.Helpers;

namespace RetailSync.Controllers
{
    public class InventoriController
    {
        // 1. READ: Mengambil data produk gabungan (JOIN) dengan casting ::timestamp untuk menghindari error DateOnly
        public DataTable GetProduk(string keyword = "")
        {
            DataTable dt = new DataTable();
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                string query = @"
                    SELECT 
                        p.id_produk, 
                        p.nama_produk, 
                        k.nama_kategori AS kategori, 
                        p.harga_beli, 
                        p.harga_jual, 
                        p.stok, 
                        CASE WHEN pe.tgl_expired IS NOT NULL THEN true ELSE false END AS punya_kadaluarsa,
                        pe.tgl_expired::timestamp AS tgl_kadaluarsa
                    FROM produk p
                    JOIN kategori k ON p.id_kategori = k.id_kategori
                    LEFT JOIN (
                        SELECT id_produk, MAX(tgl_expired) as tgl_expired 
                        FROM produk_expired 
                        GROUP BY id_produk
                    ) pe ON p.id_produk = pe.id_produk
                    WHERE p.nama_produk ILIKE @keyword
                    ORDER BY p.id_produk DESC";

                using var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                using var reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Gagal mengambil data: " + ex.Message);
            }
            return dt;
        }

        // 2. CREATE: Menambah produk baru
        public bool TambahProduk(string nama, string kategori, decimal hargaBeli, decimal hargaJual, int stok, bool punyaExpired, DateTime? tglExpired)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                if (kategori == "Cemilan") kategori = "Camilan";

                string queryProduk = @"
                    INSERT INTO produk (nama_produk, id_kategori, harga_beli, harga_jual, stok) 
                    VALUES (
                        @nama, 
                        (SELECT id_kategori FROM kategori WHERE nama_kategori = @kategori LIMIT 1), 
                        @beli, @jual, @stok
                    ) RETURNING id_produk";

                using var cmdProd = new NpgsqlCommand(queryProduk, conn);
                cmdProd.Parameters.AddWithValue("@nama", nama);
                cmdProd.Parameters.AddWithValue("@kategori", kategori);
                cmdProd.Parameters.AddWithValue("@beli", hargaBeli);
                cmdProd.Parameters.AddWithValue("@jual", hargaJual);
                cmdProd.Parameters.AddWithValue("@stok", stok);

                int idProdukBaru = Convert.ToInt32(cmdProd.ExecuteScalar());

                if (punyaExpired && tglExpired.HasValue)
                {
                    string queryExpired = "INSERT INTO produk_expired (id_produk, tgl_expired) VALUES (@id_prod, @tgl)";
                    using var cmdExp = new NpgsqlCommand(queryExpired, conn);
                    cmdExp.Parameters.AddWithValue("@id_prod", idProdukBaru);
                    cmdExp.Parameters.AddWithValue("@tgl", tglExpired.Value.Date);
                    cmdExp.ExecuteNonQuery();
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Gagal menambah data: " + ex.Message);
                return false;
            }
        }

        // 3. UPDATE: Mengubah data produk
        public bool EditProduk(int id, string nama, string kategori, decimal hargaBeli, decimal hargaJual, int stok, bool punyaExpired, DateTime? tglExpired)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                if (kategori == "Cemilan") kategori = "Camilan";

                string queryProduk = @"
                    UPDATE produk SET 
                        nama_produk = @nama, 
                        id_kategori = (SELECT id_kategori FROM kategori WHERE nama_kategori = @kategori LIMIT 1), 
                        harga_beli = @beli, 
                        harga_jual = @jual, 
                        stok = @stok 
                    WHERE id_produk = @id";

                using var cmdProd = new NpgsqlCommand(queryProduk, conn);
                cmdProd.Parameters.AddWithValue("@id", id);
                cmdProd.Parameters.AddWithValue("@nama", nama);
                cmdProd.Parameters.AddWithValue("@kategori", kategori);
                cmdProd.Parameters.AddWithValue("@beli", hargaBeli);
                cmdProd.Parameters.AddWithValue("@jual", hargaJual);
                cmdProd.Parameters.AddWithValue("@stok", stok);
                cmdProd.ExecuteNonQuery();

                using var cmdDelExp = new NpgsqlCommand("DELETE FROM produk_expired WHERE id_produk = @id", conn);
                cmdDelExp.Parameters.AddWithValue("@id", id);
                cmdDelExp.ExecuteNonQuery();

                if (punyaExpired && tglExpired.HasValue)
                {
                    string queryExpired = "INSERT INTO produk_expired (id_produk, tgl_expired) VALUES (@id, @tgl)";
                    using var cmdExp = new NpgsqlCommand(queryExpired, conn);
                    cmdExp.Parameters.AddWithValue("@id", id);
                    cmdExp.Parameters.AddWithValue("@tgl", tglExpired.Value.Date);
                    cmdExp.ExecuteNonQuery();
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Gagal mengubah data: " + ex.Message);
                return false;
            }
        }

        // 4. DELETE: Menghapus data produk
        public bool HapusProduk(int id)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                using (var cmdDelExp = new NpgsqlCommand("DELETE FROM produk_expired WHERE id_produk=@id", conn))
                {
                    cmdDelExp.Parameters.AddWithValue("@id", id);
                    cmdDelExp.ExecuteNonQuery();
                }

                using (var cmdDelRiwayat = new NpgsqlCommand("DELETE FROM riwayat_harga WHERE id_produk=@id", conn))
                {
                    cmdDelRiwayat.Parameters.AddWithValue("@id", id);
                    cmdDelRiwayat.ExecuteNonQuery();
                }

                using (var cmdDelProd = new NpgsqlCommand("DELETE FROM produk WHERE id_produk=@id", conn))
                {
                    cmdDelProd.Parameters.AddWithValue("@id", id);
                    return cmdDelProd.ExecuteNonQuery() > 0;
                }
            }
            catch (PostgresException pex) when (pex.SqlState == "23503")
            {
                System.Windows.Forms.MessageBox.Show("Produk ini tidak bisa dihapus karena sudah memiliki riwayat penjualan di kasir!\n\nSolusi: Kosongkan stoknya menjadi 0 saja.", "Gagal Hapus", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                return false;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Terjadi kesalahan: " + ex.Message);
                return false;
            }
        }
    }
}