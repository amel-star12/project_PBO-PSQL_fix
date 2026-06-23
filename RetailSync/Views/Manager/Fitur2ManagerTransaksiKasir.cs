using System;
using System.Data;
using System.Windows.Forms;
using RetailSync.Controllers;
using RetailSync.Views.Manager;

namespace RetailSync
{
    public partial class Fitur2ManagerTransaksiKasir : Form
    {
        private TransaksiController _transaksiController;

        public Fitur2ManagerTransaksiKasir()
        {
            InitializeComponent();
            _transaksiController = new TransaksiController();

            this.WindowState = FormWindowState.Maximized;

            // Setup DataGridView agar tidak membuat kolom duplikat secara otomatis
            dataGridView1.AutoGenerateColumns = false;

            // Mapping Property Name sesuai dengan kolom AS (Alias) di Query SQL kita
            colNo.DataPropertyName = "no_nota";
            colWaktu.DataPropertyName = "waktu_transaksi";
            colKasir.DataPropertyName = "nama_kasir";
            colProduk.DataPropertyName = "detail_produk";
            colTotal.DataPropertyName = "total";

            // Pasang event agar data otomatis berubah ketika user mengubah tanggal
            dateTimePicker1.ValueChanged += DateTimePicker_ValueChanged;
            dateTimePicker2.ValueChanged += DateTimePicker_ValueChanged;

            // Panggil Load Event
            this.Load += Fitur2ManagerTransaksiKasir_Load;
        }

        private void Fitur2ManagerTransaksiKasir_Load(object sender, EventArgs e)
        {
            // Default: Tampilkan data dari awal bulan sampai hari ini
            dateTimePicker1.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dateTimePicker2.Value = DateTime.Now;

            LoadDataTransaksi();
        }

        private void DateTimePicker_ValueChanged(object sender, EventArgs e)
        {
            LoadDataTransaksi();
        }

        private void LoadDataTransaksi()
        {
            DateTime startDate = dateTimePicker1.Value;

            // Trik agar transaksi di hari yang sama pada jam malam tetap terbaca
            DateTime endDate = dateTimePicker2.Value.Date.AddDays(1).AddTicks(-1);

            // Validasi: Cegah user memasukkan range waktu terbalik
            if (startDate > endDate)
            {
                MessageBox.Show("Tanggal mulai tidak boleh lebih besar dari tanggal akhir.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int totalTransaksi = 0;
            decimal totalPemasukan = 0;

            // Ambil data melalui Controller
            DataTable dt = _transaksiController.GetRiwayatTransaksi(startDate, endDate, out totalTransaksi, out totalPemasukan);

            // Masukkan data ke tabel grid
            dataGridView1.DataSource = dt;

            // Format kolom Total menjadi nominal uang jika ada (Opsional tapi bagus)
            if (dataGridView1.Columns["colTotal"] != null)
            {
                dataGridView1.Columns["colTotal"].DefaultCellStyle.Format = "N0";
            }

            // Update Label Rekapitulasi
            label2.Text = totalTransaksi.ToString() + " Trx";
            label8.Text = "Rp " + totalPemasukan.ToString("N0");
        }

        // ==========================================
        // FUNGSI UTAMA NAVIGASI TOMBOL (CLEAN)
        // ==========================================
        private void Dashboard_Navigate() { new DashboardManager().Show(); this.Hide(); }
        private void UpdateStok_Navigate() { new Update_Stok_Otomatis().Show(); this.Hide(); }
        private void LaporanHarian_Navigate() { new Fitur4ManagerLaporanHarian().Show(); this.Hide(); }
        private void KelolaPesanan_Navigate() { new Fitur5ManagerFiturKelolaPesanan().Show(); this.Hide(); }
        private void Monitoring_Navigate() { new Fitur6ManagerFiturMonitoring().Show(); this.Hide(); }

        // ==========================================
        // EVENT HANDLER TOMBOL
        // ==========================================
        private void button2_Click(object sender, EventArgs e) => Dashboard_Navigate();

        // FIX UTAMA: Tombol Tambah Transaksi
        private void button3_Click(object sender, EventArgs e)
        {
            Fitur2Transaksi fiturtambah = new Fitur2Transaksi();

            // 1. Gunakan ShowDialog() agar form Manager ini menunggu sampai popup selesai
            fiturtambah.ShowDialog();

            // 2. Setelah popup ditutup (kasir selesai input), LANGSUNG REFRESH DATA!
            LoadDataTransaksi();
        }

        private void button7_Click_1(object sender, EventArgs e) => UpdateStok_Navigate();
        private void button1_Click_1(object sender, EventArgs e) => UpdateStok_Navigate();

        private void button8_Click_1(object sender, EventArgs e) => LaporanHarian_Navigate();
        private void button9_Click_1(object sender, EventArgs e) => KelolaPesanan_Navigate();
        private void button10_Click_1(object sender, EventArgs e) => Monitoring_Navigate();

        // Tombol Logout Manager
        private void button11_Click(object sender, EventArgs e)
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

        // Event kosong / duplikat dibiarkan untuk mencegah error di Designer
        private void button1_Click(object sender, EventArgs e) { }
        private void button5_Click(object sender, EventArgs e) { }
        private void button6_Click(object sender, EventArgs e) { }
        private void button7_Click(object sender, EventArgs e) { }
        private void button8_Click(object sender, EventArgs e) { }
        private void button9_Click(object sender, EventArgs e) { }
        private void button10_Click(object sender, EventArgs e) { }
        private void Fitur2ManagerTransaksiKasir_Load_1(object sender, EventArgs e) { }
        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e) { }

        private void button4_Click(object sender, EventArgs e)
        {
            Fitur2TransaksiBundling fiturtransaksibund = new Fitur2TransaksiBundling();
            fiturtransaksibund.ShowDialog();
            LoadDataTransaksi();
        }
    }
}