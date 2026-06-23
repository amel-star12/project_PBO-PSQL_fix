// ============================================================
//  MATERI: ABSTRACT CLASS & INTERFACE
//  FILE  : ILaporanCetak.cs  (Interface)
//  TOPIK : - Interface mendefinisikan kontrak / perilaku
//          - Semua method di interface bersifat abstrak
//          - Satu kelas bisa implements banyak interface
//          - Interface tidak bisa diinstansiasi
// ============================================================

namespace RetailSync.Models
{

    public interface ILaporanCetak
    {
        /// Mencetak laporan ke konsol
        void CetakLaporan();

        /// Mengekspor laporan ke format teks / CSV
        string EksporKeCsv();

        /// Mendapatkan judul laporan
        string GetJudulLaporan();
    }
}
