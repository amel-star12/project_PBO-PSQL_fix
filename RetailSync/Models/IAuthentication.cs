// ============================================================
//  MATERI: INTERFACE
//  FILE  : IAuthentication.cs
//  TOPIK : - Interface mendefinisikan KONTRAK perilaku autentikasi
//          - Semua method interface bersifat abstrak (tanpa isi)
//          - Kelas yang implement WAJIB override semua method
//          - Tidak bisa diinstansiasi
//          - Berbeda dari abstract class: tidak ada implementasi
// ============================================================

namespace RetailSync.Models
{

    public interface IAuthentication
    {
        /// Melakukan proses autentikasi pengguna.
        /// Mengembalikan true jika berhasil, false jika gagal.
        bool Login(string username, string password);

        /// <summary>Melakukan proses logout dan membersihkan sesi.
        void Logout();
    }
}
