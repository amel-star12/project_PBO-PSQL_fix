// ============================================================
//  MATERI: INTERFACE (ke-2)
//  FILE  : ICrudOperation.cs
//  TOPIK : - Satu kelas bisa implements BANYAK interface
//          - Interface berbeda untuk behavior berbeda
//          - ICrudOperation: kontrak operasi data CRUD
//          - Generik <T> agar bisa dipakai banyak tipe data
// ============================================================

using System.Collections.Generic;

namespace RetailSync.Models
{
    public interface ICrudOperation<T>
    {
        ///Membuat / menyimpan data baru ke sistem
        bool Create(T item);

        /// Membaca / mengambil satu data berdasarkan ID
        T Read(int id);

        //Membaca semua data yang tersedia.
        List<T> ReadAll();

        /// Memperbarui data yang sudah ada
        bool Update(T item);

        /// Menghapus data berdasarkan ID
        bool Delete(int id);
    }
}
