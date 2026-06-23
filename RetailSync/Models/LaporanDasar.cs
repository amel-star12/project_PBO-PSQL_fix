// ============================================================
//  MATERI: ABSTRACT CLASS & INTERFACE
//  FILE  : LaporanDasar.cs  (Abstract Class)
//  TOPIK : - Abstract class: bisa punya method biasa DAN abstrak
//          - Berbeda dengan interface: boleh ada implementasi
//          - Tidak bisa diinstansiasi langsung
//          - Subclass WAJIB implement method abstraknya
//          - Bisa implements interface sekaligus
// ============================================================

using System;

namespace RetailSync.Models
{
    /// ABSTRACT CLASS: LaporanDasar adalah kerangka umum semua laporan.
    /// Perbedaan dengan Interface:
    ///   - Bisa punya field, konstruktor, dan method dengan isi
    ///   - Subclass hanya bisa inherit 1 abstract class
    ///   - Gabungkan dengan interface untuk fleksibilitas penuh
    /// Mengimplementasikan ILaporanCetak sebagai kontrak tambahan.
    public abstract class LaporanDasar : ILaporanCetak
    {
        // ---------------------------------------------------------
        // Abstract class boleh punya field dan konstruktor
        // ---------------------------------------------------------
        public DateTime TanggalDibuat  { get; protected set; }
        public string   DibuatOleh     { get; protected set; }
        public string   PeriodeLaporan { get; protected set; }

        protected LaporanDasar(string dibuatOleh, string periodeLaporan)
        {
            TanggalDibuat  = DateTime.Now;
            DibuatOleh     = dibuatOleh;
            PeriodeLaporan = periodeLaporan;
        }

        // ---------------------------------------------------------
        // Abstract class boleh punya METHOD BIASA (dengan implementasi)
        // Subclass tidak perlu override, kecuali mau
        // ---------------------------------------------------------

        /// Method nyata: mencetak header laporan — bisa dipakai semua subclass
        public void CetakHeader()
        {
            Console.WriteLine(new string('=', 50));
            Console.WriteLine($"  {GetJudulLaporan()}");
            Console.WriteLine($"  Periode  : {PeriodeLaporan}");
            Console.WriteLine($"  Dibuat   : {TanggalDibuat:dd/MM/yyyy HH:mm}");
            Console.WriteLine($"  Oleh     : {DibuatOleh}");
            Console.WriteLine(new string('=', 50));
        }

        // ---------------------------------------------------------
        // Abstract class boleh punya METHOD ABSTRAK (tanpa implementasi)
        // Subclass WAJIB override ini
        // ---------------------------------------------------------

        ///Implementasi ILaporanCetak — bagian ini wajib diisi subclass
        public abstract void   CetakLaporan();
        public abstract string EksporKeCsv();
        public abstract string GetJudulLaporan();

        //Method abstrak tambahan spesifik laporan
        public abstract int    GetJumlahData();
    }
}
