using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;
using RetailSync.Helpers;

namespace RetailSync.Controllers
{
    public class KelolaPesananController
    {
        // 1. Mengambil data Daftar Produk (Untuk DataGridView1) dengan fitur Cari & Filter
        public DataTable GetDaftarProduk(string search = "", string kategori = "Semua Kategori")
        {
            DataTable dt = new DataTable();
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                string query = @"
                    SELECT 
                        ROW_NUMBER() OVER(ORDER BY p.nama_produk) as no_urut,
                        p.id_produk,
                        p.nama_produk,
                        k.nama_kategori,
                        p.stok
                    FROM produk p
                    JOIN kategori k ON p.id_kategori = k.id_kategori
                    WHERE 1=1 ";

                if (!string.IsNullOrEmpty(search))
                    query += " AND p.nama_produk ILIKE @search ";

                if (kategori != "Semua Kategori" && !string.IsNullOrEmpty(kategori))
                    query += " AND k.nama_kategori = @kategori ";

                using var cmd = new NpgsqlCommand(query, conn);

                if (!string.IsNullOrEmpty(search))
                    cmd.Parameters.AddWithValue("search", "%" + search + "%");
                if (kategori != "Semua Kategori" && !string.IsNullOrEmpty(kategori))
                    cmd.Parameters.AddWithValue("kategori", kategori);

                using var reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat produk: " + ex.Message);
            }
            return dt;
        }

        // 2. Mengambil data untuk Dropdown / ComboBox Produk
        public DataTable GetDropdownProduk()
        {
            DataTable dt = new DataTable();
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                string query = "SELECT id_produk, nama_produk, stok FROM produk ORDER BY nama_produk";
                using var cmd = new NpgsqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat combobox produk: " + ex.Message);
            }
            return dt;
        }

        // 3. Proses Transaksi Simpan Restock (Update Stok & Catat Riwayat)
        public bool SimpanRestock(int idProduk, int stokLama, int jumlahTambah)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var trx = conn.BeginTransaction(); // Gunakan transaction agar aman

            try
            {
                int stokBaru = stokLama + jumlahTambah;

                // A. Update stok di tabel produk
                string qUpdate = "UPDATE produk SET stok = @stokBaru WHERE id_produk = @idProduk";
                using (var cmdUpdate = new NpgsqlCommand(qUpdate, conn, trx))
                {
                    cmdUpdate.Parameters.AddWithValue("stokBaru", stokBaru);
                    cmdUpdate.Parameters.AddWithValue("idProduk", idProduk);
                    cmdUpdate.ExecuteNonQuery();
                }

                // B. Catat log ke tabel riwayat_restock
                string qInsert = "INSERT INTO riwayat_restock (id_produk, jumlah, stok_lama, stok_baru) VALUES (@idProduk, @jumlah, @stokLama, @stokBaru)";
                using (var cmdInsert = new NpgsqlCommand(qInsert, conn, trx))
                {
                    cmdInsert.Parameters.AddWithValue("idProduk", idProduk);
                    cmdInsert.Parameters.AddWithValue("jumlah", jumlahTambah);
                    cmdInsert.Parameters.AddWithValue("stokLama", stokLama);
                    cmdInsert.Parameters.AddWithValue("stokBaru", stokBaru);
                    cmdInsert.ExecuteNonQuery();
                }

                trx.Commit();
                return true;
            }
            catch (Exception ex)
            {
                trx.Rollback();
                MessageBox.Show("Gagal menyimpan restock: " + ex.Message);
                return false;
            }
        }

        // 4. Mengambil Riwayat Restock (Untuk DataGridView2)
        public DataTable GetRiwayatRestock()
        {
            DataTable dt = new DataTable();
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                string query = @"
                    SELECT 
                        to_char(r.tanggal, 'DD/MM/YYYY HH24:MI') as tanggal,
                        p.nama_produk,
                        r.jumlah,
                        r.stok_lama,
                        r.stok_baru
                    FROM riwayat_restock r
                    JOIN produk p ON r.id_produk = p.id_produk
                    ORDER BY r.tanggal DESC";

                using var cmd = new NpgsqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat riwayat restock: " + ex.Message);
            }
            return dt;
        }
    }
}