using RetailSync.Controllers;
using RetailSync.Views.Admin;
using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace RetailSync
{
    public partial class Fitur7AdminLihatProdukTerlaris : Form
    {
        private ProdukTerlarisController _controller;
        private CultureInfo cultureID = new CultureInfo("id-ID");

        public Fitur7AdminLihatProdukTerlaris()
        {
            InitializeComponent();
            _controller = new ProdukTerlarisController();
            this.WindowState = FormWindowState.Maximized;
            // Daftarkan event jika tanggal diubah otomatis refresh data
            dateTimePicker1.ValueChanged += DateTimePicker1_ValueChanged;
        }

        private void LihatProdukTerlaris_Load(object sender, EventArgs e)
        {
            LoadDataSesuaiTanggal();
        }

        private void DateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            LoadDataSesuaiTanggal();
        }

        private void LoadDataSesuaiTanggal()
        {
            DateTime tanggalPilihan = dateTimePicker1.Value;

            // 1. Load Data Ringkasan/Cards atas
            var ringkasan = _controller.GetRingkasanHariIni(tanggalPilihan);
            label3.Text = ringkasan.totalOmset.ToString("C0", cultureID); // Total Penjualan
            label8.Text = ringkasan.totalTransaksi.ToString() + " Transaksi"; // Total Transaksi
            label15.Text = ringkasan.totalProduk.ToString() + " Pcs"; // Total Produk

            // 2. Load Data Grid 1 (Produk Terlaris)
            DataTable dtProduk = _controller.GetProdukTerlaris(tanggalPilihan);
            dataGridView1.Rows.Clear();
            int no = 1;
            foreach (DataRow row in dtProduk.Rows)
            {
                decimal totalPenjualan = Convert.ToDecimal(row["total_penjualan"]);
                dataGridView1.Rows.Add(
                    no++,
                    row["nama_produk"].ToString(),
                    row["terjual"].ToString(),
                    totalPenjualan.ToString("C0", cultureID)
                );
            }

            // 3. Load Data Grid 2 (Detail Transaksi)
            DataTable dtTransaksi = _controller.GetDetailTransaksi(tanggalPilihan);
            dataGridView2.Rows.Clear();
            foreach (DataRow row in dtTransaksi.Rows)
            {
                // PERUBAHAN DI SINI: Sesuaikan dengan nama kolom yang benar dari PostgreSQL
                DateTime waktu = Convert.ToDateTime(row["waktu"]);
                decimal total = Convert.ToDecimal(row["total"]);

                dataGridView2.Rows.Add(
                    row["id_transaksi"].ToString(),
                    waktu.ToString("HH:mm:ss"),
                    row["pelanggan"].ToString(),
                    total.ToString("C0", cultureID),
                    row["nama_kasir"].ToString()
                );
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DashboardAdmin fitura = new DashboardAdmin();
            fitura.Show();
            this.Hide();
        }

        private void button10_Click(object sender, EventArgs e) { }
        private void button2_Click_1(object sender, EventArgs e) { }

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

        private void button6_Click_1(object sender, EventArgs e)
        {
            Fitur5AdminBundling fitur5a = new Fitur5AdminBundling();
            fitur5a.Show();
            this.Hide();
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            Fitur6AdminLaporanKeuangan fitur6a = new Fitur6AdminLaporanKeuangan();
            fitur6a.Show();
            this.Hide();
        }
    }
}