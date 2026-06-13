using RetailSync.Controllers; // Ini untuk memanggil Controller yang sudah diperbaiki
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

            this.WindowState = FormWindowState.Maximized;
            // Mapping kolom DataGridView ke Controller
            dataGridView1.AutoGenerateColumns = false;
            colNo.DataPropertyName = "no_urut";
            colWaktu.DataPropertyName = "waktu_transaksi";
            colKasir.DataPropertyName = "kasir_id";
            colProduk.DataPropertyName = "nama_produk";
            colTotal.DataPropertyName = "total_harga";

            this.WindowState = FormWindowState.Maximized;
        }

        // Method ini yang dicari oleh file Designer Anda (Error CS1061)
        private void FiturLaporan_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;
            LoadDataLaporan();
        }

        // Method ini juga yang dicari oleh kalender dateTimePicker Anda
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

            CultureInfo cultureInfoId = new CultureInfo("id-ID");
            label3.Text = totalTransaksi.ToString() + " Transaksi";
            label6.Text = totalPemasukkan.ToString("C0", cultureInfoId);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DashboardAdmin fitura = new DashboardAdmin();
            fitura.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
    
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Fitur2AdminLihatLaporanPenjualan fitur2a = new Fitur2AdminLihatLaporanPenjualan();
            fitur2a.Show();
            this.Hide();
        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Fitur3AdminLihatRiwayatHarga fitur3a = new Fitur3AdminLihatRiwayatHarga();
            fitur3a.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Fitur4AdminCekBarangTidakLaku fitur4a = new Fitur4AdminCekBarangTidakLaku();
            fitur4a.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Fitur5AdminBundling fitur5a = new Fitur5AdminBundling();
            fitur5a.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Fitur6AdminLaporanKeuangan fitur6a = new Fitur6AdminLaporanKeuangan();
            fitur6a.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Fitur7AdminLihatProdukTerlaris fitur7a = new Fitur7AdminLihatProdukTerlaris();
            fitur7a.Show();
            this.Hide();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            {
                // 1. Munculkan dialog konfirmasi dengan kata-kata yang lebih "humanis"
                DialogResult pilihan = MessageBox.Show(
                    "Yakin nih mau keluar dari sistem? \nPastikan semua kerjaan hari ini sudah tersimpan, ya! 👀",
                    "Konfirmasi Keluar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2 // Fokus otomatis ke tombol 'No' biar nggak salah pencet
                );

                // 2. Jika user mengklik 'Yes'
                if (pilihan == DialogResult.Yes)
                {
                    // Sembunyikan form admin saat ini
                    this.Hide();

                    // Buka kembali halaman Login (GANTI 'FormLogin' dengan nama form login asli Anda)
                    _Login formLogin = new _Login();
                    formLogin.ShowDialog();

                    // Tutup form admin sepenuhnya dari memory setelah form login ditutup
                    this.Close();
                }
            }
        }

        private void button2_Click_2(object sender, EventArgs e)
        {
            Fitur1AdminKelolaInventoriToko fitur1a = new Fitur1AdminKelolaInventoriToko();
            fitur1a.Show();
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

        private void button8_Click_1(object sender, EventArgs e)
        {
            Fitur7AdminLihatProdukTerlaris fitur7a = new Fitur7AdminLihatProdukTerlaris();
            fitur7a.Show();
            this.Hide();
        }
    }
}