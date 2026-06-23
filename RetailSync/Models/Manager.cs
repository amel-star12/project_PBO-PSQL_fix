// ============================================================
//  MATERI: INHERITANCE (Pewarisan) — lanjutan
//  FILE  : Manager.cs
//  TOPIK : - Manager MEWARISI Pengguna (single inheritance)
//          - Hierarki: Manager → Pengguna (2 level)
//          - Override method abstrak dengan perilaku BERBEDA
//          - Menambah atribut & behavior khusus Manager/Kasir
//          - Implements IAuthentication
// ============================================================

using System;

namespace RetailSync.Models
{
    /// INHERITANCE: Manager adalah subclass dari Pengguna.
    /// Manager "is-a" Pengguna — sama seperti Admin, namun punya
    /// menu, label, dan kemampuan operasional yang berbeda.
    ///
    /// POLIMORFISME: GetRoleLabel() dan GetMenuItems() menghasilkan
    /// output berbeda dari Admin meskipun method namanya sama.
    ///
    /// IMPLEMENTS: IAuthentication — kontrak proses login/logout.
    public class Manager : Pengguna, IAuthentication
    {
        // ----------------------------------------------------------
        // INHERITANCE — Atribut tambahan yang HANYA dimiliki Manager
        // ----------------------------------------------------------

        /// Cabang tempat Manager ini bertugas
        public string CabangTugas { get; private set; }

        ///Apakah Manager sedang aktif sebagai kasir.
        public bool IsKasirAktif { get; private set; }

        /// Shift kerja Manager (Pagi / Siang / Malam).
        public string ShiftKerja { get; private set; }

        /// Total transaksi yang sudah diproses Manager ini.
        public int TotalTransaksiDiproses { get; private set; }

        // ----------------------------------------------------------
        // INHERITANCE — Konstruktor memanggil konstruktor Pengguna
        // ----------------------------------------------------------
        public Manager(int id, string nama, string username, bool isAktif,
                       string cabangTugas = "Cabang Utama", string shiftKerja = "Pagi")
            : base(id, nama, username,
                   passwordHash: BuatHash("manager123"),
                   idRole: 2, isAktif)
        {
            CabangTugas            = cabangTugas;
            ShiftKerja             = shiftKerja;
            IsKasirAktif           = true;
            TotalTransaksiDiproses = 0;
        }

        // Konstruktor dengan passwordHash eksplisit (untuk load dari database)
        public Manager(int id, string nama, string username, string passwordHash, bool isAktif)
            : base(id, nama, username, passwordHash, idRole: 2, isAktif)
        {
            CabangTugas            = "Cabang Utama";
            ShiftKerja             = "Pagi";
            IsKasirAktif           = true;
            TotalTransaksiDiproses = 0;
        }

        // ----------------------------------------------------------
        // INHERITANCE + POLIMORFISME OVERRIDING
        // Implementasi BERBEDA dari Admin untuk method yang sama

        /// OVERRIDING: GetRoleLabel() — Manager punya label berbeda dari Admin.
        /// Polimorfisme: nama method sama, hasil berbeda tergantung objek.
        public override string GetRoleLabel() => "[ MANAGER/KASIR ]";

        /// OVERRIDING: GetMenuItems() — menu Manager lebih terbatas dari Admin.
        /// Hak akses dibatasi sesuai role operasional.
        public override string[] GetMenuItems() => new[]
        {
            "1. Kelola Inventori (Gudang / Toko)",
            "2. Transaksi Penjualan (Kasir)",
            "3. Update Stok Otomatis",
            "4. Lihat Laporan Harian",
            "5. Kelola Pesanan",
            "6. Laporan Arus Kas",
            "7. Logout"
        };

        // IMPLEMENTS IAuthentication
        // ----------------------------------------------------------
        public bool Login(string username, string password)
        {
            if (!Username.Equals(username, StringComparison.OrdinalIgnoreCase)) return false;
            if (!VerifikasiPassword(password)) return false;
            if (!IsAktif) return false;

            UserContext.IsiSesi(IdPengguna, Nama, Username, IdRole, GetRoleLabel());
            return true;
        }

        public void Logout() => UserContext.Clear();


        // INHERITANCE — Method baru yang HANYA ada di Manager
        // ----------------------------------------------------------

        /// Mencatat satu transaksi berhasil diproses
        public void TambahTransaksi() => TotalTransaksiDiproses++;

        /// Mengganti shift kerja dengan validasi.
        public void GantiShift(string shiftBaru)
        {
            string[] shiftValid = { "Pagi", "Siang", "Malam" };
            if (Array.IndexOf(shiftValid, shiftBaru) < 0)
                throw new ArgumentException($"Shift tidak valid. Pilihan: {string.Join(", ", shiftValid)}");
            ShiftKerja = shiftBaru;
        }

        ///Mengaktifkan/menonaktifkan mode kasir
        public void SetModeKasir(bool aktif) => IsKasirAktif = aktif;

        public override string ToString()
            => $"{base.ToString()} | Cabang: {CabangTugas} | Shift: {ShiftKerja} | Trx: {TotalTransaksiDiproses}";
    }
}
