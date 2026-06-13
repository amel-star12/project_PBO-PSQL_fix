using System;
using System.Windows.Forms;
using RetailSync.Helpers; // Tambahkan ini agar bisa memanggil folder Helpers

namespace RetailSync
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // =========================================================
            // PANGGIL SEEDER DI SINI! (Sebelum Application.Run)
            // =========================================================
            UserSeederHelper.SeedUsers();

            // Membuka form login sebagai halaman pertama
            Application.Run(new _Login());
        }
    }
}