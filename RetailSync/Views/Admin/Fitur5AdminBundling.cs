using RetailSync.Controllers;
using RetailSync.Models;
using RetailSync.Views.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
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
            // Bersihkan baris yang ada di tabel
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

            // 2. HITUNG DAN TAMPILKAN SUMMARY KE LABEL CARD
            // Penulisan LINQ ini sangat efisien dan bagus!
            label3.Text = daftarPaket.Count.ToString();
            label6.Text = daftarPaket.Count(p => p.Status == "Aktif").ToString();
            label14.Text = daftarPaket.Count(p => p.Status == "Nonaktif").ToString();
            label18.Text = daftarPaket.Sum(p => p.Terjual).ToString();
        }

        // ==========================================
        // FUNGSI UTAMA NAVIGASI TOMBOL (CLEAN)
        // ==========================================
        private void Dashboard_Navigate() { new DashboardAdmin().Show(); this.Hide(); }
        private void KelolaInventori_Navigate() { new Fitur1AdminKelolaInventoriToko().Show(); this.Hide(); }
        private void LaporanPenjualan_Navigate() { new Fitur2AdminLihatLaporanPenjualan().Show(); this.Hide(); }
        private void RiwayatHarga_Navigate() { new Fitur3AdminLihatRiwayatHarga().Show(); this.Hide(); }
        private void BarangTidakLaku_Navigate() { new Fitur4AdminCekBarangTidakLaku().Show(); this.Hide(); }
        private void LaporanKeuangan_Navigate() { new Fitur6AdminLaporanKeuangan().Show(); this.Hide(); }
        private void ProdukTerlaris_Navigate() { new Fitur7AdminLihatProdukTerlaris().Show(); this.Hide(); }

        // ==========================================
        // EVENT HANDLER NAVIGASI 
        // ==========================================
        private void button1_Click(object sender, EventArgs e) => Dashboard_Navigate();
        private void button2_Click_2(object sender, EventArgs e) => KelolaInventori_Navigate();
        private void button3_Click_1(object sender, EventArgs e) => LaporanPenjualan_Navigate();
        private void button4_Click_1(object sender, EventArgs e) => RiwayatHarga_Navigate();
        private void button5_Click_1(object sender, EventArgs e) => BarangTidakLaku_Navigate();

        // FIX BUG: Tombol Bundling (menu ini sendiri), cukup me-refresh data saja
        private void button6_Click(object sender, EventArgs e) => LoadDataBundling();

        private void button7_Click_1(object sender, EventArgs e) => LaporanKeuangan_Navigate();
        private void button8_Click_1(object sender, EventArgs e) => ProdukTerlaris_Navigate();

        // Tombol Logout
        private void button9_Click(object sender, EventArgs e)
        {
            DialogResult pilihan = MessageBox.Show(
                "Yakin nih mau keluar dari sistem? \nPastikan semua kerjaan hari ini sudah tersimpan, ya! 👀",
                "Konfirmasi Keluar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2
            );

            if (pilihan == DialogResult.Yes)
            {
                this.Hide();
                new _Login().ShowDialog();
                this.Close();
            }
        }

        // Event handler kosong / sisaan designer dibiarkan agar tidak error
        private void button10_Click(object sender, EventArgs e) { }
        private void button2_Click_1(object sender, EventArgs e) { }
    }
}