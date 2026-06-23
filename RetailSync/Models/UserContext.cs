// ============================================================
//  MATERI: ENKAPSULASI (Data Hiding pada Static Class)
//  FILE  : UserContext.cs
//  TOPIK : - Static class untuk sesi pengguna aktif
//          - Enkapsulasi: data sesi tidak bisa diubah sembarangan
//          - Setter dibatasi agar hanya bisa diset oleh Login
// ============================================================

using System;

namespace RetailSync.Models
{
    /// <summary>
    /// Static class untuk menyimpan data sesi pengguna yang sedang aktif.
    ///
    /// ENKAPSULASI pada level static class:
    /// - Data sesi diproteksi agar tidak bisa diubah sembarangan dari luar
    /// - Perubahan hanya melalui method IsiSesi() dan Clear()
    /// - IdRole dan NamaRole tidak bisa diubah setelah login
    /// </summary>
    public static class UserContext
    {
        // ---------------------------------------------------------
        // ENKAPSULASI — private backing fields (static)
        // ---------------------------------------------------------
        private static int    _idPengguna;
        private static string _nama        = string.Empty;
        private static string _username    = string.Empty;
        private static int    _idRole;
        private static string _namaRole    = string.Empty;
        private static DateTime? _waktuLogin;

        // ---------------------------------------------------------
        // Public properties — hanya bisa dibaca dari luar
        // Penulisan hanya via IsiSesi()
        // ---------------------------------------------------------
        public static int     IdPengguna  => _idPengguna;
        public static string  Nama        => _nama;
        public static string  Username    => _username;
        public static int     IdRole      => _idRole;
        public static string  NamaRole    => _namaRole;
        public static DateTime? WaktuLogin => _waktuLogin;
        public static bool    IsLoggedIn  => _idPengguna > 0;

        // Computed
        public static bool IsAdmin   => _idRole == 1;
        public static bool IsManager => _idRole == 2;

        public static string DurasiSesi =>
            _waktuLogin.HasValue
            ? $"{(int)(DateTime.Now - _waktuLogin.Value).TotalMinutes} menit"
            : "-";

        // ---------------------------------------------------------
        // ENKAPSULASI — Perubahan data sesi HANYA lewat method ini
        // ---------------------------------------------------------

        /// <summary>
        /// Mengisi data sesi setelah login berhasil.
        /// Satu-satunya cara untuk mengubah data sesi dari luar.
        /// </summary>
        public static void IsiSesi(int id, string nama, string username, int idRole, string namaRole)
        {
            if (id <= 0)                     throw new ArgumentException("ID pengguna tidak valid.");
            if (string.IsNullOrWhiteSpace(nama))    throw new ArgumentException("Nama tidak boleh kosong.");
            if (string.IsNullOrWhiteSpace(username)) throw new ArgumentException("Username tidak boleh kosong.");

            _idPengguna = id;
            _nama       = nama.Trim();
            _username   = username.Trim().ToLower();
            _idRole     = idRole;
            _namaRole   = namaRole;
            _waktuLogin = DateTime.Now;
        }

        /// <summary>Menghapus semua data sesi saat logout.</summary>
        public static void Clear()
        {
            _idPengguna = 0;
            _nama       = string.Empty;
            _username   = string.Empty;
            _idRole     = 0;
            _namaRole   = string.Empty;
            _waktuLogin = null;
        }

        public static string GetInfoSesi()
            => IsLoggedIn
               ? $"Sesi: {Nama} ({NamaRole}) | Login: {WaktuLogin:HH:mm} | Durasi: {DurasiSesi}"
               : "Tidak ada sesi aktif";
    }
}
