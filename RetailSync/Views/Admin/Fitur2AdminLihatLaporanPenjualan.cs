using RetailSync.Controllers;
using RetailSync.Views.Admin;
using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace RetailSync
{
    public partial class Fitur2AdminLihatLaporanPenjualan : Form
    {
        private LaporanPenjualanController _controller;

        public Fitur2AdminLihatLaporanPenjualan()
        {
            InitializeComponent();
            _controller = new LaporanPenjualanController();

            // Cukup panggil satu kali saja
            this.WindowState = FormWindowState.Maximized;

            // Mapping kolom DataGridView ke Controller
            dataGridView1.AutoGenerateColumns = false;
            colNo.DataPropertyName = "no_urut";
            colWaktu.DataPropertyName = "waktu_transaksi";
            colKasir.DataPropertyName = "kasir_id";
            colProduk.DataPropertyName = "nama_produk";
            colTotal.DataPropertyName = "total_harga";
        }

        private void FiturLaporan_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;
            LoadDataLaporan();
        }

        private void FilterTanggal_ValueChanged(object sender, EventArgs e)
        {
            LoadDataLaporan();
        }

        private void LoadDataLaporan()
        {
            DateTime tglMulai = dateTimePicker1.Value.Date;
            DateTime tglAkhir = dateTimePicker2.Value.Date.AddDays(1).AddTicks(-1);

            DataTable dtRiwayat = _controller.GetRiwayatPenjualan(tglMulai, tglAkhir);
            int totalTransaksi = _controller.GetTotalTransaksi(tglMulai, tglAkhir);
            decimal totalPemasukkan = _controller.GetTotalPemasukkan(tglMulai, tglAkhir);

            dataGridView1.DataSource = dtRiwayat;

            if (dataGridView1.Columns["colTotal"] != null)
            {
                dataGridView1.Columns["colTotal"].DefaultCellStyle.Format = "N0";
            }

            // Implementasi Label sudah SANGAT TEPAT 👍
            CultureInfo cultureInfoId = new CultureInfo("id-ID");
            label3.Text = totalTransaksi.ToString() + " Transaksi";
            label6.Text = totalPemasukkan.ToString("C0", cultureInfoId);
        }

        // ==========================================
        // FUNGSI UTAMA NAVIGASI TOMBOL (CLEAN)
        // ==========================================
        private void Dashboard_Navigate() { new DashboardAdmin().Show(); this.Hide(); }
        private void KelolaInventori_Navigate() { new Fitur1AdminKelolaInventoriToko().Show(); this.Hide(); }
        private void RiwayatHarga_Navigate() { new Fitur3AdminLihatRiwayatHarga().Show(); this.Hide(); }
        private void BarangTidakLaku_Navigate() { new Fitur4AdminCekBarangTidakLaku().Show(); this.Hide(); }
        private void Bundling_Navigate() { new Fitur5AdminBundling().Show(); this.Hide(); }
        private void LaporanKeuangan_Navigate() { new Fitur6AdminLaporanKeuangan().Show(); this.Hide(); }
        private void ProdukTerlaris_Navigate() { new Fitur7AdminLihatProdukTerlaris().Show(); this.Hide(); }

        // ==========================================
        // EVENT HANDLER TOMBOL
        // ==========================================
        private void button1_Click(object sender, EventArgs e) => Dashboard_Navigate();

        private void button2_Click(object sender, EventArgs e) => KelolaInventori_Navigate();
        private void button2_Click_1(object sender, EventArgs e) => KelolaInventori_Navigate();
        private void button2_Click_2(object sender, EventArgs e) => KelolaInventori_Navigate();

        // FIX BUG: Tombol 3 (form ini sendiri) sekarang hanya me-refresh data
        private void button3_Click(object sender, EventArgs e) => LoadDataLaporan();

        private void button4_Click(object sender, EventArgs e) => RiwayatHarga_Navigate();
        private void button4_Click_1(object sender, EventArgs e) => RiwayatHarga_Navigate();

        private void button5_Click(object sender, EventArgs e) => BarangTidakLaku_Navigate();
        private void button5_Click_1(object sender, EventArgs e) => BarangTidakLaku_Navigate();

        private void button6_Click(object sender, EventArgs e) => Bundling_Navigate();
        private void button6_Click_1(object sender, EventArgs e) => Bundling_Navigate();

        private void button7_Click(object sender, EventArgs e) => LaporanKeuangan_Navigate();
        private void button7_Click_1(object sender, EventArgs e) => LaporanKeuangan_Navigate();

        private void button8_Click(object sender, EventArgs e) => ProdukTerlaris_Navigate();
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

        // Empty event handlers dibiarkan saja agar tidak error di Designer
        private void button10_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
    }
}