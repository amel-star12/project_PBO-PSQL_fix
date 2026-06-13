using RetailSync.Controllers;
using RetailSync.Models;
using RetailSync.Views.Admin;
using System;
using System.Collections.Generic;
using System.Linq; // Penting untuk perhitungan LINQ
using System.Windows.Forms;

namespace RetailSync
{
    public partial class Fitur5AdminBundling : Form
    {
        private BundlingController _bundlingController;

        public Fitur5AdminBundling()
        {
            InitializeComponent();
            _bundlingController = new BundlingController();
            this.WindowState = FormWindowState.Maximized;

            // Pasang event saat Form dimuat
            this.Load += Fitur5AdminBundling_Load;
        }

        private void Fitur5AdminBundling_Load(object sender, EventArgs e)
        {
            LoadDataBundling();
        }

        private void LoadDataBundling()
        {
            // Bersihkan baris yang ada di tabel agar data tidak menumpuk saat di-load ulang
            dataGridView1.Rows.Clear();

            // Ambil data bersih dari Controller
            List<PaketBundling> daftarPaket = _bundlingController.GetSemuaPaket();

            // 1. TAMPILKAN DATA KE DATAGRIDVIEW
            int nomorUrut = 1;
            foreach (var paket in daftarPaket)
            {
                string formatHarga = $"Rp {paket.HargaPaket:N0}";

                dataGridView1.Rows.Add(
                    nomorUrut,
                    paket.NamaPaket,
                    paket.DaftarProduk,
                    paket.Kategori,
                    formatHarga,
                    paket.Status,
                    paket.Terjual
                );
                nomorUrut++;
            }

            // 2. HITUNG DAN TAMPILKAN SUMMARY KE LABEL (KARTU ATAS)
            int totalPaket = daftarPaket.Count;
            int paketAktif = daftarPaket.Count(p => p.Status == "Aktif");
            int paketNonaktif = daftarPaket.Count(p => p.Status == "Nonaktif");
            int totalTerjual = daftarPaket.Sum(p => p.Terjual);

            // Masukkan ke label summary card
            label3.Text = totalPaket.ToString();       // Total Paket
            label6.Text = paketAktif.ToString();       // Paket Aktif
            label14.Text = paketNonaktif.ToString();   // Total Nonaktif
            label18.Text = totalTerjual.ToString();    // Total Terjual
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DashboardAdmin fitura = new DashboardAdmin();
            fitura.Show();
            this.Hide();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            // Tombol fungsionalitas lain (jika ada)
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            // Tombol fungsionalitas lain (jika ada)
        }

        private void button9_Click(object sender, EventArgs e)
        {
            // 1. Munculkan dialog konfirmasi keluar sistem
            DialogResult pilihan = MessageBox.Show(
                "Yakin nih mau keluar dari sistem? \nPastikan semua kerjaan hari ini sudah tersimpan, ya! 👀",
                "Konfirmasi Keluar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2 // Fokus otomatis ke tombol 'No'
            );

            // 2. Jika user mengklik 'Yes'
            if (pilihan == DialogResult.Yes)
            {
                this.Hide();

                _Login formLogin = new _Login();
                formLogin.ShowDialog();

                this.Close();
            }
        }

        private void button2_Click_2(object sender, EventArgs e)
        {
            Fitur1AdminKelolaInventoriToko fitur1a = new Fitur1AdminKelolaInventoriToko();
            fitur1a.Show();
            this.Hide();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            Fitur2AdminLihatLaporanPenjualan fitur2a = new Fitur2AdminLihatLaporanPenjualan();
            fitur2a.Show();
            this.Hide();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            Fitur3AdminLihatRiwayatHarga fitur3a = new Fitur3AdminLihatRiwayatHarga();
            fitur3a.Show();
            this.Hide();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            Fitur4AdminCekBarangTidakLaku fitur4a = new Fitur4AdminCekBarangTidakLaku();
            fitur4a.Show();
            this.Hide();
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            Fitur6AdminLaporanKeuangan fitur6a = new Fitur6AdminLaporanKeuangan();
            fitur6a.Show();
            this.Hide();
        }

        private void button8_Click_1(object sender, EventArgs e)
        {
            Fitur7AdminLihatProdukTerlaris fitur7a = new Fitur7AdminLihatProdukTerlaris();
            fitur7a.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // Tombol fungsionalitas lain (jika ada)
        }
    }
}