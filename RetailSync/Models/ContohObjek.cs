// ============================================================
//  MATERI: SEMUA PILAR PBO — CONTOH INSTANSIASI OBJEK
//  FILE  : ContohObjek.cs
//  TOPIK : - Membuat OBJEK nyata dari setiap kelas model
//          - Membuktikan inheritance: Admin & Manager adalah Pengguna
//          - Membuktikan polimorfisme: output berbeda, method sama
//          - Membuktikan interface: objek diperlakukan via kontrak
//          - Membuktikan agregasi, komposisi, asosiasi secara nyata
//
//  CATATAN: File ini adalah demonstrasi/referensi.
//           Letakkan di folder Models sebagai dokumentasi hidup.
//           Pada aplikasi nyata, instansiasi dilakukan di Controller.
// ============================================================

using System;
using System.Collections.Generic;

namespace RetailSync.Models
{

    public static class ContohObjek
    {
        // ==========================================================
        // 1. INHERITANCE + POLIMORFISME — Objek Admin & Manager
        // ==========================================================

        /// Mendemonstrasikan INHERITANCE dan POLIMORFISME.
        /// Admin dan Manager keduanya adalah Pengguna (is-a relationship).
        /// Method yang sama menghasilkan output berbeda → polimorfisme overriding.
        public static void DemoInheritanceDanPolimorfisme()
        {
            Console.WriteLine("=== DEMO: INHERITANCE & POLIMORFISME ===\n");

            // -------------------------------------------------------
            // INSTANSIASI objek Admin (subclass dari Pengguna)
            // -------------------------------------------------------
            Admin admin = new Admin(
                id       : 1,
                nama     : "Budi Santoso",
                username : "budi_admin",
                isAktif  : true,
                levelAdmin: "SuperAdmin"
            );

            // -------------------------------------------------------
            // INSTANSIASI objek Manager (subclass dari Pengguna)
            // -------------------------------------------------------
            Manager manager = new Manager(
                id          : 2,
                nama        : "Siti Rahayu",
                username    : "siti_kasir",
                isAktif     : true,
                cabangTugas : "Cabang Jember",
                shiftKerja  : "Pagi"
            );

            // -------------------------------------------------------
            // POLIMORFISME OVERRIDING — method sama, hasil berbeda
            // GetRoleLabel() di Admin ≠ GetRoleLabel() di Manager
            // -------------------------------------------------------
            Console.WriteLine("--- Polimorfisme: GetRoleLabel() ---");
            Console.WriteLine($"admin.GetRoleLabel()   = {admin.GetRoleLabel()}");
            Console.WriteLine($"manager.GetRoleLabel() = {manager.GetRoleLabel()}");

            Console.WriteLine("\n--- Polimorfisme: GetMenuItems() ---");
            Console.WriteLine($"Menu Admin ({admin.GetMenuItems().Length} item):");
            foreach (var m in admin.GetMenuItems())
                Console.WriteLine($"  {m}");

            Console.WriteLine($"\nMenu Manager ({manager.GetMenuItems().Length} item):");
            foreach (var m in manager.GetMenuItems())
                Console.WriteLine($"  {m}");

            // -------------------------------------------------------
            // POLIMORFISME via tipe superclass (upcasting)
            // Daftar Pengguna bisa berisi Admin maupun Manager
            // -------------------------------------------------------
            Console.WriteLine("\n--- Polimorfisme via List<Pengguna> ---");
            List<Pengguna> semuaPengguna = new List<Pengguna> { admin, manager };
            foreach (Pengguna p in semuaPengguna)
            {
                // Panggilan method yang sama → hasil berbeda sesuai tipe asli objek
                Console.WriteLine($"  {p.GetRoleLabel()} → {p.Nama}");
            }

            // -------------------------------------------------------
            // INHERITANCE — atribut & method khusus Admin
            // -------------------------------------------------------
            Console.WriteLine("\n--- Atribut khusus Admin (tidak ada di Pengguna/Manager) ---");
            admin.TambahCabang("Cabang Surabaya");
            Console.WriteLine($"Cabang admin: {string.Join(", ", admin.CabangDikelola)}");
            Console.WriteLine($"Level admin : {admin.LevelAdmin}");

            // -------------------------------------------------------
            // INHERITANCE — atribut & method khusus Manager
            // -------------------------------------------------------
            Console.WriteLine("\n--- Atribut khusus Manager ---");
            manager.TambahTransaksi();
            manager.TambahTransaksi();
            Console.WriteLine($"Cabang tugas       : {manager.CabangTugas}");
            Console.WriteLine($"Shift              : {manager.ShiftKerja}");
            Console.WriteLine($"Total transaksi    : {manager.TotalTransaksiDiproses}");
            Console.WriteLine($"Mode kasir aktif   : {manager.IsKasirAktif}");
        }

        // ==========================================================
        // 2. ENKAPSULASI — Objek Produk
        // ==========================================================

        /// Mendemonstrasikan ENKAPSULASI pada Produk
        public static void DemoEnkapsulasi()
        {
            Console.WriteLine("\n=== DEMO: ENKAPSULASI ===\n");

            // Overloading constructor versi lengkap
            Produk produk1 = new Produk(
                id: 1, nama: "Indomie Goreng",
                idKategori: 2, hargaBeli: 2500m, hargaJual: 3500m,
                stok: 100, minStok: 10
            );

            // Overloading constructor versi minimal
            Produk produk2 = new Produk("Teh Botol Sosro", idKategori: 3, hargaBeli: 3000m, hargaJual: 5000m);

            Console.WriteLine("--- Enkapsulasi: stok hanya bisa diubah via method ---");
            Console.WriteLine($"Stok awal produk1: {produk1.Stok}");
            produk1.TambahStok(50);
            Console.WriteLine($"Setelah TambahStok(50): {produk1.Stok}");
            produk1.KurangiStok(30);
            Console.WriteLine($"Setelah KurangiStok(30): {produk1.Stok}");

            Console.WriteLine("\n--- Enkapsulasi: validasi setter mencegah data tidak valid ---");
            try
            {
                produk1.KurangiStok(9999); // melebihi stok — akan error
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"  Berhasil ditangkap: {ex.Message}");
            }

            Console.WriteLine("\n--- Overloading: HitungTotal() 3 versi ---");
            Console.WriteLine($"HitungTotal(5)           = Rp{produk1.HitungTotal(5):N0}");
            Console.WriteLine($"HitungTotal(5, 10m%)     = Rp{produk1.HitungTotal(5, 10m):N0}");
            Console.WriteLine($"HitungTotal(5, Rp500)    = Rp{produk1.HitungTotal(5, 500):N0}");
        }

        // ==========================================================
        // 3. KOMPOSISI — Transaksi + ItemTransaksi
        // ==========================================================

        // Mendemonstrasikan KOMPOSISI antara Transaksi dan ItemTransaksi.
        public static void DemoKomposisi()
        {
            Console.WriteLine("\n=== DEMO: KOMPOSISI (Transaksi ↔ ItemTransaksi) ===\n");

            Produk p1 = new Produk(1, "Indomie Goreng", 2, 2500m, 3500m, 50);
            Produk p2 = new Produk(2, "Teh Botol", 3, 3000m, 5000m, 30);

            // KOMPOSISI: Transaksi dibuat, ItemTransaksi hanya bisa ada di dalamnya
            Transaksi trx = new Transaksi(idPengguna: 2);

            // ItemTransaksi DIBUAT di dalam Transaksi (ciri khas Komposisi)
            trx.TambahItem(p1, 3);
            trx.TambahItem(p2, 2);

            Console.WriteLine($"Total item    : {trx.TotalItem}");
            Console.WriteLine($"Total harga   : Rp{trx.TotalHarga:N0}");
            Console.WriteLine($"Status        : {trx.StatusTransaksi}");

            foreach (var item in trx.Items)
                Console.WriteLine($"  {item}");

            trx.Selesaikan();
            Console.WriteLine($"\nSetelah Selesaikan(): {trx.StatusTransaksi}");
        }

        // ==========================================================
        // 4. AGREGASI — PaketBundling + Produk
        // ==========================================================

        /// Mendemonstrasikan AGREGASI antara PaketBundling dan Produk.\
        public static void DemoAgregasi()
        {
            Console.WriteLine("\n=== DEMO: AGREGASI (PaketBundling ↔ Produk) ===\n");

            // Produk sudah ada sebelum paket dibuat
            Produk roti   = new Produk(1, "Roti Tawar", 1, 5000m, 8000m, 50);
            Produk selai  = new Produk(2, "Selai Strawberry", 1, 8000m, 12000m, 30);
            Produk susu   = new Produk(3, "Susu UHT 1L", 4, 10000m, 14000m, 40);

            // Paket dibuat dengan List<Produk> (AGREGASI)
            PaketBundling paket = new PaketBundling(
                id: 1, nama: "Paket Sarapan Sehat",
                harga: 30000m,
                produkAwal: new List<Produk> { roti, selai, susu },
                kategori: "Makanan"
            );

            Console.WriteLine($"Paket       : {paket.NamaPaket}");
            Console.WriteLine($"Harga paket : Rp{paket.HargaPaket:N0}");
            Console.WriteLine($"Harga normal: Rp{paket.TotalHargaNormal:N0}");
            Console.WriteLine($"Hemat       : {paket.PenghematanPersen:F1}%");
            Console.WriteLine($"Produk ({paket.ProdukDalamPaket.Count}): {paket.DaftarProduk}");

            // AGREGASI: hapus produk dari paket → produk tetap ada
            paket.HapusProdukDariPaket(roti.IdProduk);
            Console.WriteLine($"\nSetelah hapus Roti dari paket:");
            Console.WriteLine($"  Roti masih ada, Stok: {roti.Stok}  ← produk tidak musnah");
            Console.WriteLine($"  Paket sekarang: {paket.DaftarProduk}");
        }

        // ==========================================================
        // 5. INTERFACE — IAuthentication via Admin & Manager
        // ==========================================================

        // >Mendemonstrasikan penggunaan INTERFACE IAuthentication.
        public static void DemoInterface()
        {
            Console.WriteLine("\n=== DEMO: INTERFACE (IAuthentication) ===\n");

            Admin   admin   = new Admin(1, "Budi", "budi_admin", true);
            Manager manager = new Manager(2, "Siti", "siti_kasir", true);

            // Polimorfisme via interface: diperlakukan sebagai IAuthentication
            List<IAuthentication> pengguna = new List<IAuthentication> { admin, manager };

            foreach (IAuthentication auth in pengguna)
            {
                // Tidak perlu tahu apakah Admin atau Manager — cukup IAuthentication
                bool hasil = auth.Login(
                    auth is Admin   ? "budi_admin"  : "siti_kasir",
                    auth is Admin   ? "admin123"    : "manager123"
                );
                string tipe = auth is Admin ? "Admin" : "Manager";
                Console.WriteLine($"  Login {tipe,-10}: {(hasil ? "BERHASIL ✓" : "GAGAL ✗")}");
                if (hasil) auth.Logout();
            }
        }

        // ==========================================================
        // 6. ABSTRACT CLASS — LaporanDasar
        // ==========================================================

        /// Mendemonstrasikan ABSTRACT CLASS dan OVERRIDING
        public static void DemoAbstractClass()
        {
            Console.WriteLine("\n=== DEMO: ABSTRACT CLASS (LaporanDasar) ===\n");

            // Tidak bisa: new LaporanDasar() → error kompilasi (abstract)
            // Hanya bisa instansiasi subclass-nya:

            LaporanPenjualan lp = new LaporanPenjualan(
                "Budi Admin", "Juni 2025", new List<Transaksi>()
            );

            LaporanKeuangan lk = new LaporanKeuangan(
                "Budi Admin", "Juni 2025", new List<KeuanganItem>()
            );

            // Polimorfisme via tipe superclass
            List<LaporanDasar> laporan = new List<LaporanDasar> { lp, lk };
            Console.WriteLine("Judul setiap laporan (polimorfisme overriding):");
            foreach (LaporanDasar l in laporan)
                Console.WriteLine($"  {l.GetJudulLaporan()}");  // output berbeda, method sama
        }

        /// Menjalankan semua demo sekaligus.
        public static void JalankanSemua()
        {
            DemoInheritanceDanPolimorfisme();
            DemoEnkapsulasi();
            DemoKomposisi();
            DemoAgregasi();
            DemoInterface();
            DemoAbstractClass();
        }
    }
}
