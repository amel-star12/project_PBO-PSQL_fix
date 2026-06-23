// ============================================================
//  MATERI: INHERITANCE + ABSTRACT CLASS + INTERFACE IReportGenerator
//          + POLIMORFISME (Overriding)
//  FILE  : LaporanPenjualan.cs
//  TOPIK : - Mewarisi LaporanDasar (abstract class)
//          - Implements IReportGenerator sesuai Class Ownership Matrix
//          - Override semua method abstrak dari superclass
//          - Overriding: CetakLaporan() punya implementasi unik
//          - Asosiasi dengan Transaksi
// ============================================================

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace RetailSync.Models
{
    /// Laporan penjualan periodik.
    ///
    /// INHERITANCE: LaporanPenjualan adalah subclass dari LaporanDasar (abstract class).
    /// INTERFACE: Implements IReportGenerator — kontrak kemampuan generate laporan.
    /// OVERRIDING: semua method abstrak diimplementasikan ulang secara spesifik.
    /// ASOSIASI: laporan ini berelasi dengan daftar Transaksi (Transaksi bisa hidup sendiri).
    public class LaporanPenjualan : LaporanDasar, IReportGenerator
    {
        // ---------------------------------------------------------
        // ASOSIASI — LaporanPenjualan berelasi dengan daftar Transaksi
        // Transaksi adalah entitas independen; laporan hanya "membaca" mereka
        // ---------------------------------------------------------

        /// ASOSIASI: daftar transaksi sumber data laporan.
        /// Transaksi ini sudah ada sebelum laporan dibuat.
        private readonly List<Transaksi> _transaksi;

        // Computed summary
        public decimal TotalPendapatan => _transaksi
                                           .Where(t => t.StatusTransaksi == "Selesai")
                                           .Sum(t => t.TotalHarga);
        public int     JumlahTransaksi => _transaksi.Count(t => t.StatusTransaksi == "Selesai");
        public decimal RataRataPerTrx  => JumlahTransaksi > 0 ? TotalPendapatan / JumlahTransaksi : 0;

        public string GetProdukTerlaris()
        {
            var semuaItem = _transaksi
                .Where(t => t.StatusTransaksi == "Selesai")
                .SelectMany(t => t.Items);
            if (!semuaItem.Any()) return "(belum ada penjualan)";
            return semuaItem
                .GroupBy(i => i.GetNamaProduk())
                .OrderByDescending(g => g.Sum(i => i.Jumlah))
                .First().Key;
        }

        // ---------------------------------------------------------
        // Konstruktor
        // ---------------------------------------------------------
        public LaporanPenjualan(string dibuatOleh, string periodeLaporan, List<Transaksi> transaksi)
            : base(dibuatOleh, periodeLaporan)
        {
            _transaksi = transaksi ?? new List<Transaksi>();
        }

        // ---------------------------------------------------------
        // OVERRIDING — method abstrak dari LaporanDasar
        // ---------------------------------------------------------
        public override string GetJudulLaporan()
            => $"LAPORAN PENJUALAN — {PeriodeLaporan}";

        public override int GetJumlahData() => _transaksi.Count;

        /// OVERRIDING: CetakLaporan() — implementasi spesifik laporan penjualan.
        /// LaporanDasar tidak tahu cara cetak ini; subclass yang mengisi.
        public override void CetakLaporan()
        {
            CetakHeader();
            Console.WriteLine($"  Transaksi Selesai : {JumlahTransaksi}");
            Console.WriteLine($"  Total Pendapatan  : Rp{TotalPendapatan:N0}");
            Console.WriteLine($"  Rata-rata/Trx     : Rp{RataRataPerTrx:N0}");
            Console.WriteLine($"  Produk Terlaris   : {GetProdukTerlaris()}");
            Console.WriteLine(new string('=', 50));
            foreach (var trx in _transaksi.Where(t => t.StatusTransaksi == "Selesai"))
                Console.WriteLine($"  {trx}");
        }

        /// OVERRIDING: EksporKeCsv() — format CSV khusus laporan penjualan
        public override string EksporKeCsv()
        {
            var sb = new StringBuilder();
            sb.AppendLine("IdTransaksi,Waktu,TotalItem,TotalHarga,Status");
            foreach (var trx in _transaksi)
                sb.AppendLine($"{trx.IdTransaksi},{trx.Waktu:dd/MM/yyyy HH:mm}," +
                              $"{trx.TotalItem},{trx.TotalHarga},{trx.StatusTransaksi}");
            return sb.ToString();
        }

        // ---------------------------------------------------------
        // IMPLEMENTS IReportGenerator — GenerateReport() menghasilkan DataTable
        // untuk ditampilkan di DataGridView pada Windows Forms
        // ---------------------------------------------------------

        /// IReportGenerator.GenerateReport(): menghasilkan DataTable penjualan
        /// dalam rentang tanggal tertentu. Digunakan controller untuk binding ke grid.
        public DataTable GenerateReport(DateTime startDate, DateTime endDate)
        {
            var dt = new DataTable("LaporanPenjualan");
            dt.Columns.Add("No",           typeof(int));
            dt.Columns.Add("Id Transaksi", typeof(int));
            dt.Columns.Add("Waktu",        typeof(string));
            dt.Columns.Add("Kasir (Id)",   typeof(int));
            dt.Columns.Add("Total Item",   typeof(int));
            dt.Columns.Add("Total Harga",  typeof(decimal));
            dt.Columns.Add("Status",       typeof(string));

            var filtered = _transaksi
                .Where(t => t.Waktu.Date >= startDate.Date && t.Waktu.Date <= endDate.Date)
                .OrderByDescending(t => t.Waktu)
                .ToList();

            int no = 1;
            foreach (var trx in filtered)
            {
                dt.Rows.Add(no++, trx.IdTransaksi,
                            trx.Waktu.ToString("dd/MM/yyyy HH:mm"),
                            trx.IdPengguna,
                            trx.TotalItem,
                            trx.TotalHarga,
                            trx.StatusTransaksi);
            }
            return dt;
        }
    }
}
