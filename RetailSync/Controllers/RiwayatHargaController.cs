using Npgsql;
using System;
using System.Data;
using RetailSync.Helpers;

namespace RetailSync.Controllers
{
    public class RiwayatHargaController
    {
        public DataTable GetRiwayatHarga()
        {
            DataTable dt = new DataTable();
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // Query yang sudah disesuaikan dengan struktur tabel riwayat_harga di SQL
                    string query = @"
                        SELECT 
                            TO_CHAR(rh.tgl_ubah, 'DD/MM/YYYY HH24:MI') AS tanggal_format,
                            p.nama_produk,
                            rh.harga_lama,
                            rh.harga_baru,
                            (rh.harga_baru - rh.harga_lama) AS perubahan_harga,
                            'Perubahan Harga' AS keterangan
                        FROM riwayat_harga rh
                        JOIN produk p ON rh.id_produk = p.id_produk
                        ORDER BY rh.tgl_ubah DESC";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        using (var da = new NpgsqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    "Gagal mengambil riwayat harga dari database:\n" + ex.Message,
                    "Database Error",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error
                );
            }
            return dt;
        }
    }
}