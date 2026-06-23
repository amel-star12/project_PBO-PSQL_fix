// ============================================================
//  MATERI: INHERITANCE + ABSTRACT CLASS + INTERFACE IReportGenerator
//          + POLIMORFISME OVERRIDING
//  FILE  : LaporanKeuangan.cs
//  TOPIK : - Mewarisi LaporanDasar
//          - Implements IReportGenerator sesuai Class Ownership Matrix
//          - Override semua method abstrak dengan konten berbeda
//          - Polimorfisme: CetakLaporan() BERBEDA dari LaporanPenjualan
// ============================================================

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace RetailSync.Models
{
    /// Laporan keuangan / arus kas (pemasukan &amp; pengeluaran).
    ///
    /// INHERITANCE: LaporanKeuangan adalah subclass ke-2 dari LaporanDasar.
    /// INTERFACE: Implements IReportGenerator — kontrak yang sama dengan LaporanPenjualan,
    /// namun implementasi GenerateReport() BERBEDA → polimorfisme via interface.
    /// POLIMORFISME OVERRIDING: CetakLaporan() berbeda total dari LaporanPenjualan.
    public class LaporanKeuangan : LaporanDasar, IReportGenerator
    {
        // ASOSIASI dengan KeuanganItem (entitas independen)
        private readonly List<KeuanganItem> _items;

        public decimal TotalPemasukkan  => _items.Sum(i => i.Pemasukkan);
        public decimal TotalPengeluaran => _items.Sum(i => i.Pengeluaran);
        public decimal Saldo            => TotalPemasukkan - TotalPengeluaran;
        public bool    Untung           => Saldo > 0;

        public LaporanKeuangan(string dibuatOleh, string periodeLaporan, List<KeuanganItem> items)
            : base(dibuatOleh, periodeLaporan)
        {
            _items = items ?? new List<KeuanganItem>();
        }

        // ---------------------------------------------------------
        // OVERRIDING — implementasi spesifik laporan keuangan
        // ---------------------------------------------------------
        public override string GetJudulLaporan()
            => $"LAPORAN KEUANGAN — {PeriodeLaporan}";

        public override int GetJumlahData() => _items.Count;

        /// OVERRIDING: CetakLaporan() — tampilan BERBEDA dengan LaporanPenjualan.
        /// Polimorfisme: satu nama method, dua perilaku berbeda di dua subclass.
        public override void CetakLaporan()
        {
            CetakHeader();
            Console.WriteLine($"  Total Pemasukkan  : Rp{TotalPemasukkan:N0}");
            Console.WriteLine($"  Total Pengeluaran : Rp{TotalPengeluaran:N0}");
            Console.WriteLine($"  Saldo             : Rp{Saldo:N0}  ({(Untung ? "UNTUNG ▲" : "RUGI ▼")})");
            Console.WriteLine(new string('=', 50));
            Console.WriteLine("\nDetail Transaksi Keuangan:");
            foreach (var item in _items)
                Console.WriteLine($"  {item.Tanggal:dd/MM} | {item.Kategori,-12} | " +
                                  $"+Rp{item.Pemasukkan:N0} / -Rp{item.Pengeluaran:N0}");
        }

        public override string EksporKeCsv()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Tanggal,Kategori,Deskripsi,Pemasukkan,Pengeluaran,Metode");
            foreach (var item in _items)
                sb.AppendLine($"{item.Tanggal:dd/MM/yyyy},{item.Kategori},{item.Deskripsi}," +
                              $"{item.Pemasukkan},{item.Pengeluaran},{item.Metode}");
            return sb.ToString();
        }

        // ---------------------------------------------------------
        // IMPLEMENTS IReportGenerator — GenerateReport() berbeda dari LaporanPenjualan
        // ---------------------------------------------------------

        /// IReportGenerator.GenerateReport(): menghasilkan DataTable keuangan.
        /// Implementasi BERBEDA dari LaporanPenjualan.GenerateReport() →
        /// membuktikan polimorfisme: satu kontrak interface, dua perilaku berbeda.
        public DataTable GenerateReport(DateTime startDate, DateTime endDate)
        {
            var dt = new DataTable("LaporanKeuangan");
            dt.Columns.Add("No",          typeof(int));
            dt.Columns.Add("Tanggal",     typeof(string));
            dt.Columns.Add("Kategori",    typeof(string));
            dt.Columns.Add("Deskripsi",   typeof(string));
            dt.Columns.Add("Pemasukkan",  typeof(decimal));
            dt.Columns.Add("Pengeluaran", typeof(decimal));
            dt.Columns.Add("Saldo",       typeof(decimal));
            dt.Columns.Add("Metode",      typeof(string));

            var filtered = _items
                .Where(i => i.Tanggal.Date >= startDate.Date && i.Tanggal.Date <= endDate.Date)
                .OrderByDescending(i => i.Tanggal)
                .ToList();

            int no = 1;
            decimal saldoBerjalan = 0;
            foreach (var item in filtered.OrderBy(i => i.Tanggal))
            {
                saldoBerjalan += item.Saldo;
                dt.Rows.Add(no++,
                            item.Tanggal.ToString("dd/MM/yyyy"),
                            item.Kategori,
                            item.Deskripsi,
                            item.Pemasukkan,
                            item.Pengeluaran,
                            saldoBerjalan,
                            item.Metode);
            }
            return dt;
        }
    }
}
