using RetailSync.Controllers;
using RetailSync.Models;
using RetailSync.Views.Admin;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace RetailSync
{
    public partial class Fitur6AdminLaporanKeuangan : Form
    {
        // Hubungkan ke Controller
        private readonly KeuanganController _keuanganController;

        // Simpan data master di memory form untuk mempermudah filter tombol (Semua/Pemasukkan/Pengeluaran)
        private List<KeuanganItem> _listMasterKeuangan;
        private string _filterStatus = "Semua"; // Default filter

        public Fitur6AdminLaporanKeuangan()
        {
            InitializeComponent();
            _keuanganController = new KeuanganController();
            _listMasterKeuangan = new List<KeuanganItem>();
            this.WindowState = FormWindowState.Maximized;
            // 1. Atur rentang tanggal default (Tanggal 1 bulan ini s/d hari ini)
            dateTimePicker1.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dateTimePicker2.Value = DateTime.Now;

            // 2. Event Handler saat tanggal diubah oleh user
            dateTimePicker1.ValueChanged += (s, e) => LoadDataDariDatabase();
            dateTimePicker2.ValueChanged += (s, e) => LoadDataDariDatabase();

            // 3. Event Handler untuk tombol filter (Semua, Pemasukkan, Pengeluaran) sesuai UI Anda
            button12.Click += (s, e) => { _filterStatus = "Semua"; BindDataToGrid(); };
            button10.Click += (s, e) => { _filterStatus = "Pemasukkan"; BindDataToGrid(); };
            button11.Click += (s, e) => { _filterStatus = "Pengeluaran"; BindDataToGrid(); };

            // Load data pertama kali saat form dibuka
            LoadDataDariDatabase();
        }

        /// <summary>
        /// Fungsi khusus mengambil data dari Controller (Database) berdasarkan tanggal
        /// </summary>
        private void LoadDataDariDatabase()
        {
            DateTime startDate = dateTimePicker1.Value.Date;
            DateTime endDate = dateTimePicker2.Value.Date.AddDays(1).AddTicks(-1); // Set ke 23:59:59

            // Panggil Controller untuk ambil data
            _listMasterKeuangan = _keuanganController.GetLaporanKeuangan(startDate, endDate);

            // Tampilkan ke Grid & hitung ringkasan Card
            BindDataToGrid();
        }

        /// <summary>
        /// Fungsi untuk menampilkan data ke DataGridView dan menghitung nilai di Card (Label)
        /// </summary>
        private void BindDataToGrid()
        {
            dataGridView1.Rows.Clear();
            CultureInfo cultureID = new CultureInfo("id-ID");

            decimal totalPemasukkan = 0;
            decimal totalPengeluaran = 0;
            decimal saldoBerjalan = 0;

            // Filter data berdasarkan tombol yang sedang aktif
            var dataTerfilter = _listMasterKeuangan;
            if (_filterStatus == "Pemasukkan")
            {
                dataTerfilter = _listMasterKeuangan.Where(x => x.Pemasukkan > 0).ToList();
            }
            else if (_filterStatus == "Pengeluaran")
            {
                dataTerfilter = _listMasterKeuangan.Where(x => x.Pengeluaran > 0).ToList();
            }

            // Loop dan masukkan ke DataGridView
            foreach (var item in dataTerfilter)
            {
                totalPemasukkan += item.Pemasukkan;
                totalPengeluaran += item.Pengeluaran;
                saldoBerjalan += (item.Pemasukkan - item.Pengeluaran);

                dataGridView1.Rows.Add(
                    item.Tanggal.ToString("dd-MM-yyyy HH:mm"),
                    item.Kategori,
                    item.Deskripsi,
                    item.Pemasukkan == 0 ? "-" : item.Pemasukkan.ToString("C0", cultureID),
                    item.Pengeluaran == 0 ? "-" : item.Pengeluaran.ToString("C0", cultureID),
                    saldoBerjalan.ToString("C0", cultureID),
                    item.Metode
                );
            }

            // Hitung Laba Bersih
            decimal labaBersih = totalPemasukkan - totalPengeluaran;

            // Tampilkan ke Label Ringkasan (Urut dari kiri ke kanan sesuai UI Card Anda)
            label3.Text = totalPemasukkan.ToString("C0", cultureID);  // Card Total Pemasukkan
            label8.Text = totalPengeluaran.ToString("C0", cultureID); // Card Total Pengeluaran
            label16.Text = labaBersih.ToString("C0", cultureID);       // Card Laba Bersih
            label20.Text = saldoBerjalan.ToString("C0", cultureID);    // Card Saldo Akhir

            // Mengubah warna teks Laba Bersih (Merah jika minus/rugi, Hijau jika untung)
            label16.ForeColor = labaBersih < 0 ? Color.Red : Color.Green;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DashboardAdmin fitura = new DashboardAdmin();
            fitura.Show();
            this.Hide();
        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }

        private void button2_Click_2(object sender, EventArgs e)
        {
            Fitur1AdminKelolaInventoriToko fitur1a = new Fitur1AdminKelolaInventoriToko();
            fitur1a.Show();
            this.Hide();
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

        private void button8_Click_1(object sender, EventArgs e)
        {
            Fitur7AdminLihatProdukTerlaris fitur7a = new Fitur7AdminLihatProdukTerlaris();
            fitur7a.Show();
            this.Hide();
        }

        private void label16_Click(object sender, EventArgs e)
        {

        }
    }
}