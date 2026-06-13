using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using RetailSync.Controllers;

namespace RetailSync
{
    public partial class Fitur4ManagerLaporanHarian : Form
    {
        private LaporanController _laporanController;

        public Fitur4ManagerLaporanHarian()
        {
            InitializeComponent();
            _laporanController = new LaporanController();

            this.WindowState = FormWindowState.Maximized;
            // Setup DataGridView 1 (Produk Terlaris)
            dataGridView1.AutoGenerateColumns = false;
            colNo.DataPropertyName = "no_urut";
            colProduk.DataPropertyName = "nama_produk";
            colTerjual.DataPropertyName = "total_terjual";
            colTotalPenjualan.DataPropertyName = "total_penjualan";

            // Setup DataGridView 2 (Detail Transaksi)
            dataGridView2.AutoGenerateColumns = false;
            colNoTransaksi.DataPropertyName = "no_transaksi";
            colWaktu.DataPropertyName = "waktu_transaksi";
            colPelanggan.DataPropertyName = "pelanggan";
            colTotal.DataPropertyName = "total";
            colKasir.DataPropertyName = "nama_kasir";

            // Panggil saat load
            this.Load += Fitur4ManagerLaporanHarian_Load;
        }

        private void Fitur4ManagerLaporanHarian_Load(object sender, EventArgs e)
        {
            LoadSummaryDashboard();
            LoadDataTables();
        }

        // --- MENGISI 3 KOTAK DASHBOARD ---
        private void LoadSummaryDashboard()
        {
            decimal totalPenjualan;
            int totalTransaksi, produkTerjual;

            _laporanController.GetSummaryHarian(out totalPenjualan, out totalTransaksi, out produkTerjual);

            // Sesuai dengan penamaan di file Designer yang tadi Anda sebutkan
            label3.Text = "Rp " + totalPenjualan.ToString("N0");
            label8.Text = totalTransaksi.ToString() + " Trx";
            label14.Text = produkTerjual.ToString() + " Pcs";
        }

        // --- MENGISI KEDUA TABEL DATAGRIDVIEW ---
        private void LoadDataTables()
        {
            // Isi Tabel 1 (Produk Terlaris)
            DataTable dtTerlaris = _laporanController.GetProdukTerlarisHarian();
            dataGridView1.DataSource = dtTerlaris;

            // Format kolom mata uang di DataGridView1 (Total Penjualan)
            if (dataGridView1.Columns["colTotalPenjualan"] != null)
                dataGridView1.Columns["colTotalPenjualan"].DefaultCellStyle.Format = "N0";

            // Isi Tabel 2 (Detail Transaksi)
            DataTable dtTransaksi = _laporanController.GetDetailTransaksiHarian();
            dataGridView2.DataSource = dtTransaksi;

            // Format kolom mata uang di DataGridView2 (Total)
            if (dataGridView2.Columns["colTotal"] != null)
                dataGridView2.Columns["colTotal"].DefaultCellStyle.Format = "N0";
        }

        // (Event bawaan kosong, biarkan saja agar tidak error di Designer)
        private void label16_Click(object sender, EventArgs e) { }

        private void button2_Click(object sender, EventArgs e)
        {
            DashboardManager fiturm = new DashboardManager();
            fiturm.Show();
            this.Hide();
        }
        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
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

        private void button1_Click_1(object sender, EventArgs e)
        {
            Fitur1ManagerInventori fitur1m = new Fitur1ManagerInventori();
            fitur1m.Show();
            this.Hide();
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            Fitur2ManagerTransaksiKasir fitur2m = new Fitur2ManagerTransaksiKasir();
            fitur2m.Show();
            this.Hide();
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            Update_Stok_Otomatis fitur3m = new Update_Stok_Otomatis();
            fitur3m.Show();
            this.Hide();
        }

        private void button9_Click_1(object sender, EventArgs e)
        {
            Fitur5ManagerFiturKelolaPesanan fitur5m = new Fitur5ManagerFiturKelolaPesanan();
            fitur5m.Show();
            this.Hide();
        }

        private void button10_Click_1(object sender, EventArgs e)
        {
            Fitur6ManagerFiturMonitoring fitur6m = new Fitur6ManagerFiturMonitoring();
            fitur6m.Show();
            this.Hide();
        }
    }
}