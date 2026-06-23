// ============================================================
//  MATERI: INTERFACE (ke-3)
//  FILE  : IReportGenerator.cs
//  TOPIK : - Interface ketiga sesuai Class Ownership Matrix
//          - Kontrak kemampuan generate laporan
//          - Diimplementasikan oleh LaporanPenjualan & LaporanKeuangan
// ============================================================

using System;
using System.Data;

namespace RetailSync.Models
{
    /// INTERFACE: IReportGenerator mendefinisikan kontrak bahwa
    /// setiap kelas laporan WAJIB mampu menghasilkan laporan
    /// dalam berbagai format.
    ///
    /// Diimplementasikan oleh: LaporanPenjualan, LaporanKeuangan.
    /// Satu interface, dua implementasi berbeda → polimorfisme via interface.
    public interface IReportGenerator
    {
        /// Mengambil data laporan dalam bentuk DataTable untuk ditampilkan di grid
        DataTable GenerateReport(DateTime startDate, DateTime endDate);

        /// Mengekspor laporan ke format string CSV
        string EksporKeCsv();

        ///Mendapatkan judul laporan
        string GetJudulLaporan();

        ///Mendapatkan jumlah data dalam laporan
        int GetJumlahData();
    }
}
