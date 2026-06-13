using RetailSync.Controllers;
using RetailSync.Models;
using RetailSync.Views.Admin;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace RetailSync
{
    public partial class Fitur4AdminCekBarangTidakLaku : Form
    {
        private BarangTidakLakuController _laporanController;

        public Fitur4AdminCekBarangTidakLaku()
        {
            InitializeComponent();
            _laporanController = new BarangTidakLakuController();

            this.Load += CekBarangTidakLaku_Load;
            this.WindowState = FormWindowState.Maximized;
        }

        private void CekBarangTidakLaku_Load(object sender, EventArgs e)
        {
            LoadDataBarang();
        }

        private void LoadDataBarang()
        {
            dataGridView1.Rows.Clear();
            List<BarangTidakLaku> daftarBarang = _laporanController.GetBarangTidakLaku();

            int nomorUrut = 1;
            foreach (var barang in daftarBarang)
            {
                string tglTerakhir = barang.TerakhirTerjual.HasValue
                    ? barang.TerakhirTerjual.Value.ToString("dd/MM/yyyy")
                    : "- Belum Pernah Laku -";

                string nilaiAset = $"Rp {barang.NilaiStok:N0}";

                dataGridView1.Rows.Add(
                    nomorUrut,
                    barang.NamaProduk,
                    barang.Kategori,
                    barang.Stok,
                    barang.TerjualPeriode,
                    tglTerakhir,
                    nilaiAset
                );

                nomorUrut++;
            }
        }

        // ==========================================
        // FUNGSI UTAMA NAVIGASI TOMBOL (CLEAN)
        // ==========================================

        private void Dashboard_Navigate()
        {
            DashboardAdmin fitura = new DashboardAdmin();
            fitura.Show();
            this.Hide();
        }

        private void KelolaInventori_Navigate()
        {
            Fitur1AdminKelolaInventoriToko fitur1a = new Fitur1AdminKelolaInventoriToko();
            fitur1a.Show();
            this.Hide();
        }

        private void LaporanPenjualan_Navigate()
        {
            Fitur2AdminLihatLaporanPenjualan fitur2a = new Fitur2AdminLihatLaporanPenjualan();
            fitur2a.Show();
            this.Hide();
        }

        private void RiwayatHarga_Navigate()
        {
            Fitur3AdminLihatRiwayatHarga fitur3a = new Fitur3AdminLihatRiwayatHarga();
            fitur3a.Show();
            this.Hide();
        }

        private void Bundling_Navigate()
        {
            Fitur5AdminBundling fitur5a = new Fitur5AdminBundling();
            fitur5a.Show();
            this.Hide();
        }

        private void LaporanKeuangan_Navigate()
        {
            Fitur6AdminLaporanKeuangan fitur6a = new Fitur6AdminLaporanKeuangan();
            fitur6a.Show();
            this.Hide();
        }

        private void ProdukTerlaris_Navigate()
        {
            Fitur7AdminLihatProdukTerlaris fitur7a = new Fitur7AdminLihatProdukTerlaris();
            fitur7a.Show();
            this.Hide();
        }

        // ==========================================
        // EVENT HANDLER (MENGANTISIPASI DESIGNER CLONE)
        // ==========================================

        private void button1_Click(object sender, EventArgs e) => Dashboard_Navigate();

        private void button2_Click(object sender, EventArgs e) => KelolaInventori_Navigate();
        private void button2_Click_1(object sender, EventArgs e) => KelolaInventori_Navigate();
        private void button2_Click_2(object sender, EventArgs e) => KelolaInventori_Navigate();

        private void button3_Click(object sender, EventArgs e) => LaporanPenjualan_Navigate();
        private void button3_Click_1(object sender, EventArgs e) => LaporanPenjualan_Navigate();

        private void button4_Click(object sender, EventArgs e) => RiwayatHarga_Navigate();
        private void button4_Click_1(object sender, EventArgs e) => RiwayatHarga_Navigate();
        private void button4_Click_2(object sender, EventArgs e) => RiwayatHarga_Navigate();

        // FIX BUG: Tombol 5 sekarang hanya merefresh data, bukan menumpuk form baru!
        private void button5_Click(object sender, EventArgs e)
        {
            LoadDataBarang();
        }

        private void button6_Click(object sender, EventArgs e) => Bundling_Navigate();

        private void button7_Click(object sender, EventArgs e) => LaporanKeuangan_Navigate();
        private void button7_Click_1(object sender, EventArgs e) => LaporanKeuangan_Navigate();

        private void button8_Click(object sender, EventArgs e) => ProdukTerlaris_Navigate();
        private void button8_Click_1(object sender, EventArgs e) => ProdukTerlaris_Navigate();

        private void button10_Click(object sender, EventArgs e) => Bundling_Navigate();
        private void button10_Click_1(object sender, EventArgs e) => Bundling_Navigate();

        // Tombol 9: Logout Humanis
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
                _Login formLogin = new _Login();
                formLogin.ShowDialog();
                this.Close();
            }
        }
    }
}