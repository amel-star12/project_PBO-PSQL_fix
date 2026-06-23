// ============================================================
//  MATERI: ENKAPSULASI + ABSTRAKSI
//  FILE  : Pengguna.cs
//  TOPIK : - Abstract class sebagai blueprint semua pengguna
//          - Enkapsulasi: private field + property bervalidasi
//          - Konstruktor protected agar hanya subclass yang akses
//          - Method abstrak wajib diimplementasikan subclass
// ============================================================

using System;

namespace RetailSync.Models
{
    /// ABSTRAKSI: Kelas abstrak yang merepresentasikan semua pengguna RetailSync.
    /// Tidak bisa diinstansiasi langsung — hanya lewat Admin atau Manager.
    ///
    /// ENKAPSULASI: Seluruh field sensitif dijaga private,
    /// hanya dapat diakses lewat property bervalidasi atau method khusus.
    public abstract class Pengguna
    {
        // ----------------------------------------------------------
        // ENKAPSULASI — private backing fields
        // Tidak bisa diakses atau diubah sembarangan dari luar kelas
        // ----------------------------------------------------------
        private int    _idPengguna;
        private string _nama;
        private string _username;
        private string _passwordHash;
        private int    _idRole;
        private bool   _isAktif;

        // ----------------------------------------------------------
        // ENKAPSULASI — Public properties dengan validasi di setter
        // ----------------------------------------------------------

        //ID database — read-only dari luar; hanya bisa diset saat konstruksi
        public int IdPengguna
        {
            get => _idPengguna;
            private set
            {
                if (value < 0)
                    throw new ArgumentException("IdPengguna tidak boleh negatif.");
                _idPengguna = value;
            }
        }

        ///Nama lengkap — dapat diubah hanya oleh subclass (protected set)
        public string Nama
        {
            get => _nama;
            protected set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nama tidak boleh kosong.");
                _nama = value.Trim();
            }
        }

        //Username login — read-only dari luar setelah konstruksi.
        public string Username
        {
            get => _username;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Username tidak boleh kosong.");
                _username = value.Trim().ToLower();
            }
        }

        /// ENKAPSULASI: PasswordHash tidak pernah diekspos ke luar kelas.
        /// Akses hanya melalui VerifikasiPassword().
        private string PasswordHash
        {
            get => _passwordHash;
            set => _passwordHash = value ?? string.Empty;
        }

        /// ID role pengguna (1 = Admin, 2 = Manager)
        public int IdRole
        {
            get => _idRole;
            protected set => _idRole = value;
        }

        /// >Status aktif akun — dikendalikan hanya via SetStatusAktif()
        public bool IsAktif
        {
            get => _isAktif;
            private set => _isAktif = value;
        }

        // ----------------------------------------------------------
        // ENKAPSULASI — Konstruktor protected
        // Hanya bisa dipanggil dari subclass (Admin / Manager)
        // ----------------------------------------------------------
        protected Pengguna(int id, string nama, string username, string passwordHash,
                           int idRole, bool isAktif)
        {
            IdPengguna   = id;
            Nama         = nama;
            Username     = username;
            PasswordHash = passwordHash;
            IdRole       = idRole;
            IsAktif      = isAktif;
        }

        // ----------------------------------------------------------
        // ENKAPSULASI — Method publik yang mengontrol akses ke data
        // ----------------------------------------------------------

        /// Verifikasi password tanpa pernah mengekspos PasswordHash ke luar.
        /// Ini adalah praktik enkapsulasi yang benar untuk data sensitif.
        public bool VerifikasiPassword(string passwordPlain)
        {
            if (string.IsNullOrEmpty(passwordPlain)) return false;
            return PasswordHash == BuatHash(passwordPlain);
        }

        /// Mengaktifkan atau menonaktifkan akun lewat method, bukan langsung ke field
        public void SetStatusAktif(bool status) => IsAktif = status;

        ///Mengubah nama dengan validasi — tidak bisa diset langsung dari luae
        public void UpdateNama(string namaBaru) => Nama = namaBaru;

        /// ToString aman — PasswordHash tidak ikut tampil
        public override string ToString()
            => $"[{GetRoleLabel()}] {Nama} (username: {Username}, aktif: {IsAktif})";

        // ----------------------------------------------------------
        // ABSTRAKSI — Method abstrak wajib diimplementasikan subclass
        // ----------------------------------------------------------

        /// Mengembalikan label role sesuai tipe pengguna
        public abstract string GetRoleLabel();

        /// Mengembalikan daftar menu sesuai hak akses role
        public abstract string[] GetMenuItems();

        // Hash sederhana (untuk demonstrasi; produksi gunakan BCrypt)
        protected static string BuatHash(string teks)
        {
            int hash = 17;
            foreach (char c in teks) hash = hash * 31 + c;
            return hash.ToString("X8");
        }
    }
}
