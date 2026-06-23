using RetailSync.Views.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RetailSync.Controllers; // <-- Tambahan ini agar bisa memanggil DashboardController

namespace RetailSync
{
    public partial class DashboardManager : Form
    {
        public DashboardManager()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private void DashboardManager_Load(object sender, EventArgs e)
        {
            // 1. Panggil Controller
            DashboardController dashboardCtrl = new DashboardController();

            // 2. Tarik Data Statistik
            dashboardCtrl.LoadDashboardData(
                out decimal jualHari,
                out int trxHari,
                out int stokMenipis,
                out int stokHabis,
                out int totalProduk,
                out decimal jualBulan,
                out int trxBulan
            );

            // 3. Tampilkan ke Label UI Sesuai Urutan Anda

            // --- BARIS ATAS ---
            label3.Text = "Rp" + jualHari.ToString("N0"); // Penjualan Hari Ini
            label8.Text = trxHari.ToString();             // Transaksi Hari Ini
            label14.Text = stokMenipis.ToString();        // Stok Menipis (Stok 1 hingga 10)
            label18.Text = stokHabis.ToString();          // Stok Habis (Stok 0)

            // --- BARIS BAWAH ---
            label22.Text = totalProduk.ToString();        // Total Variasi Produk
            label26.Text = "Rp" + jualBulan.ToString("N0"); // Penjualan Bulan Ini
            label30.Text = trxBulan.ToString();           // Transaksi Bulan Ini
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Fitur1ManagerInventori fitur1m = new Fitur1ManagerInventori();
            fitur1m.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Fitur2ManagerTransaksiKasir fitur2m = new Fitur2ManagerTransaksiKasir();
            fitur2m.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Update_Stok_Otomatis fitur3m = new Update_Stok_Otomatis();
            fitur3m.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Fitur4ManagerLaporanHarian fitur4m = new Fitur4ManagerLaporanHarian();
            fitur4m.Show();
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Fitur5ManagerFiturKelolaPesanan fitur5m = new Fitur5ManagerFiturKelolaPesanan();
            fitur5m.Show();
            this.Hide();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Fitur6ManagerFiturMonitoring fitur5m = new Fitur6ManagerFiturMonitoring();
            fitur5m.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // DIBIARKAN KOSONG: Agar tidak terjadi error di halaman Form Designer
        }

        private void button11_Click(object sender, EventArgs e)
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
}