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
            DateTime endDate = dateTimePicker2.Value;

            // Validasi: Cegah user memasukkan range waktu terbalik (misal Dari tgl 20 S/d tgl 10)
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

            // Update Label Rekapitulasi (Sesuai penamaan di Designer-mu: label2 & label8)
            label2.Text = totalTransaksi.ToString() + " Trx";
            label8.Text = "Rp " + totalPemasukan.ToString("N0");
        }

        // --- Event handler untuk tombol abaikan dulu sesuai instruksi ---
        private void button5_Click(object sender, EventArgs e)
        {
            // TODO: Logika navigasi ditaruh di sini nanti
        }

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

        private void button7_Click_1(object sender, EventArgs e)
        {
            Update_Stok_Otomatis fitur3m = new Update_Stok_Otomatis();
            fitur3m.Show();
            this.Hide();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Update_Stok_Otomatis fitur3m = new Update_Stok_Otomatis();
            fitur3m.Show();
            this.Hide();
        }

        private void button8_Click_1(object sender, EventArgs e)
        {
            Fitur4ManagerLaporanHarian fitur4m = new Fitur4ManagerLaporanHarian();
            fitur4m.Show();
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

        private void Fitur2ManagerTransaksiKasir_Load_1(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Fitur2Transaksi fiturtambah = new Fitur2Transaksi();
            fiturtambah.Show();
        }
    }
}