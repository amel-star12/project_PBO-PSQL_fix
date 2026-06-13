using System;
using System.Windows.Forms;
using Npgsql;

namespace RetailSync.Helpers
{
    public static class UserSeederHelper
    {
        /// <summary>
        /// Fungsi ini akan mengecek apakah tabel 'pengguna' masih kosong.
        /// Jika kosong, dia akan otomatis membuatkan akun Admin dan Manager bawaan.
        /// </summary>
        public static void SeedUsers()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                // 1. Cek apakah sudah ada data di tabel pengguna
                string cekQuery = "SELECT COUNT(*) FROM pengguna";
                using var cekCmd = new NpgsqlCommand(cekQuery, conn);
                long jumlahUser = Convert.ToInt64(cekCmd.ExecuteScalar());

                // Jika tabel pengguna masih kosong (0), maka jalankan proses seeding
                if (jumlahUser == 0)
                {
                    string insertQuery = @"
                        INSERT INTO pengguna (nama, username, password, id_role) VALUES
                        ('Agus Bastian', 'Owner', encode(sha256('admin123'), 'hex'), (SELECT id_role FROM roles WHERE nama_role = 'Admin' LIMIT 1)),
                        ('Budi Santoso', 'manager1', encode(sha256('manager123'), 'hex'), (SELECT id_role FROM roles WHERE nama_role = 'Manager' LIMIT 1));";

                    using var insertCmd = new NpgsqlCommand(insertQuery, conn);
                    insertCmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menjalankan seeding user: " + ex.Message, "Error Seeder", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}