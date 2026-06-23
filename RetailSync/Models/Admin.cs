// ============================================================
//  MATERI: INHERITANCE (Pewarisan)
//  FILE  : Admin.cs
//  TOPIK : - Admin MEWARISI Pengguna (single inheritance)
//          - Memanggil konstruktor base dengan : base(...)
//          - Mewarisi semua field/property/method Pengguna
//          - Menambah atribut & behavior KHUSUS Admin
//          - Override method abstrak dari superclass (Polimorfisme)
//          - Implements IAuthentication sebagai kontrak autentikasi
// ============================================================

using System;
using System.Collections.Generic;

namespace RetailSync.Models
{

    public class Admin : Pengguna, IAuthentication
    {
        // ----------------------------------------------------------
        // INHERITANCE — Atribut tambahan yang HANYA dimiliki Admin
        // Tidak ada di Pengguna atau Manager
        // ----------------------------------------------------------

        /// Daftar cabang yang dapat dikelola Admin ini
        public List<string> CabangDikelola { get; private set; }

        /// Level akses Admin (SuperAdmin / AdminCabang).
        public string LevelAdmin { get; private set; }

        /// Tanggal & waktu terakhir Admin login ke sistem.
        public DateTime? TerakhirLogin { get; private set; }

        // ----------------------------------------------------------
        // INHERITANCE — Konstruktor memanggil konstruktor base
        // : base(...) meneruskan parameter ke Pengguna
        // ----------------------------------------------------------
        public Admin(int id, string nama, string username, bool isAktif,
                     string levelAdmin = "AdminCabang",
                     List<string> cabangDikelola = null)
            : base(id, nama, username,
                   passwordHash: BuatHash("admin123"),  // hash default, bisa diubah
                   idRole: 1, isAktif)
        {
            LevelAdmin     = levelAdmin;
            CabangDikelola = cabangDikelola ?? new List<string> { "Cabang Utama" };
            TerakhirLogin  = null;
        }

        // Konstruktor dengan passwordHash eksplisit (untuk load dari database)
        public Admin(int id, string nama, string username, string passwordHash, bool isAktif)
            : base(id, nama, username, passwordHash, idRole: 1, isAktif)
        {
            LevelAdmin     = "AdminCabang";
            CabangDikelola = new List<string> { "Cabang Utama" };
            TerakhirLogin  = null;
        }

        // ----------------------------------------------------------
        // INHERITANCE + POLIMORFISME OVERRIDING
        // Implementasi BERBEDA dari Manager untuk method yang sama
        // ----------------------------------------------------------

        /// OVERRIDING: GetRoleLabel() — Admin punya label berbeda dari Manager.
        /// Meskipun method bernama sama, isinya berbeda (polimorfisme).
        public override string GetRoleLabel() => "[ ADMIN — HQ/Owner ]";

        /// OVERRIDING: GetMenuItems() — menu Admin lebih lengkap dari Manager.
        /// Ini membuktikan polimorfisme: satu nama method, dua perilaku berbeda.
        public override string[] GetMenuItems() => new[]
        {
            "1. Kelola Data Produk",
            "2. Lihat Laporan Penjualan",
            "3. Lihat Riwayat Harga",
            "4. Cek Barang Tidak Laku",
            "5. Kelola Produk Paket (Bundling)",
            "6. Lihat Laporan Keuangan",
            "7. Lihat Produk Terlaris",
            "8. Logout"
        };

        // ----------------------------------------------------------
        // IMPLEMENTS IAuthentication — Login() dan Logout()
        // ----------------------------------------------------------

        /// IAuthentication.Login(): Admin login ke sistem.
        /// Mencatat waktu login dan mengisi UserContext sesi.
        public bool Login(string username, string password)
        {
            if (!Username.Equals(username, StringComparison.OrdinalIgnoreCase)) return false;
            if (!VerifikasiPassword(password)) return false;
            if (!IsAktif) return false;

            TerakhirLogin = DateTime.Now;
            UserContext.IsiSesi(IdPengguna, Nama, Username, IdRole, GetRoleLabel());
            return true;
        }

        /// Authentication.Logout(): membersihkan sesi Admin
        public void Logout()
        {
            UserContext.Clear();
        }

        // ----------------------------------------------------------
        // INHERITANCE — Method baru yang HANYA ada di Admin
        // Manager tidak punya method ini
        // ----------------------------------------------------------

        ///Mencatat waktu login terakhir Admin.
        public void CatatLogin() => TerakhirLogin = DateTime.Now;

        //>Menambahkan cabang ke daftar kelola — fitur khusus Admin
        public void TambahCabang(string namaCabang)
        {
            if (!string.IsNullOrWhiteSpace(namaCabang) && !CabangDikelola.Contains(namaCabang))
                CabangDikelola.Add(namaCabang);
        }

        /// Mengubah level Admin.
        public void SetLevelAdmin(string level)
        {
            if (string.IsNullOrWhiteSpace(level))
                throw new ArgumentException("Level Admin tidak boleh kosong.");
            LevelAdmin = level;
        }

        public override string ToString()
            => $"{base.ToString()} | Level: {LevelAdmin} | Cabang: {string.Join(", ", CabangDikelola)}";
    }
}
