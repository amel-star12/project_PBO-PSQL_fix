using System;
using System.Data;
using System.Windows.Forms;
using System.Globalization;
using RetailSync.Controllers;

namespace RetailSync
{
    public partial class Fitur6ManagerFiturMonitoring : Form
    {
        private MonitoringController _controller;

        public Fitur6ManagerFiturMonitoring()
        {
            // Panggil controller di awal
            _controller = new MonitoringController();

            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;

            // Matikan AutoGenerate agar kita bisa isi baris secara manual dengan rapi
            dataGridView1.AutoGenerateColumns = false;

            // Event Listeners
            this.Load += FiturMonitoring_Load;
            dateTimePicker1.ValueChanged += FilterTanggal_ValueChanged;
            dateTimePicker2.ValueChanged += FilterTanggal_ValueChanged;
        }

        private void FiturMonitoring_Load(object sender, EventArgs e)
        {
            // Filter Default: Tanggal 1 bulan ini s/d hari ini
            dateTimePicker1.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dateTimePicker2.Value = DateTime.Now;

            LoadDataKeuangan();
        }

        private void FilterTanggal_ValueChanged(object sender, EventArgs e)
        {
            LoadDataKeuangan();
        }

        private void LoadDataKeuangan()
        {
            if (_controller == null) return;

            DateTime tglAwal = dateTimePicker1.Value.Date;
            DateTime tglAkhir = dateTimePicker2.Value.Date.AddDays(1).AddTicks(-1);

            // 1. Ambil hitungan angka finansial dari Controller
            decimal totalPemasukkan = _controller.GetTotalPemasukkan(tglAwal, tglAkhir);
            decimal totalPengeluaran = _controller.GetTotalPengeluaran(tglAwal, tglAkhir);

            decimal labaBersih = totalPemasukkan - totalPengeluaran;
            decimal saldoAkhir = labaBersih;

            // 2. Tampilkan ke Kartu Ringkasan Atas
            CultureInfo cultureInfoId = new CultureInfo("id-ID");

            label3.Text = totalPemasukkan.ToString("C0", cultureInfoId);   // Total Pemasukkan
            label8.Text = totalPengeluaran.ToString("C0", cultureInfoId);  // Total Pengeluaran

            // INI DIA KUNCI PERBAIKANNYA: Menggunakan label17, BUKAN label16!
            label17.Text = labaBersih.ToString("C0", cultureInfoId);       // Laba Bersih

            label20.Text = saldoAkhir.ToString("C0", cultureInfoId);       // Saldo Akhir

            // 3. TAMPILKAN GABUNGAN MUTASI TRANSAKSI KE DATAGRIDVIEW
            dataGridView1.DataSource = null;
            dataGridView1.Rows.Clear();

            DataTable dtRiwayat = _controller.GetRiwayatKeuangan(tglAwal, tglAkhir);

            if (dtRiwayat != null && dtRiwayat.Rows.Count > 0)
            {
                foreach (DataRow row in dtRiwayat.Rows)
                {
                    string tanggal = row["tanggal"] != DBNull.Value ? row["tanggal"].ToString() : "-";
                    string kategori = row["kategori"] != DBNull.Value ? row["kategori"].ToString() : "-";
                    string deskripsi = row["deskripsi"] != DBNull.Value ? row["deskripsi"].ToString() : "-";

                    decimal pemasukkan = row["pemasukkan"] != DBNull.Value ? Convert.ToDecimal(row["pemasukkan"]) : 0;
                    decimal pengeluaran = row["pengeluaran"] != DBNull.Value ? Convert.ToDecimal(row["pengeluaran"]) : 0;

                    string saldo = row["saldo"] != DBNull.Value ? row["saldo"].ToString() : "-";
                    string metode = row["metode"] != DBNull.Value ? row["metode"].ToString() : "-";

                    string formatPemasukkan = pemasukkan > 0 ? $"Rp {pemasukkan:N0}" : "Rp 0";
                    string formatPengeluaran = pengeluaran > 0 ? $"Rp {pengeluaran:N0}" : "Rp 0";

                    // 7 Variabel ini sudah 100% klop dengan 7 kolom di Designer kamu
                    dataGridView1.Rows.Add(
                        tanggal,
                        kategori,
                        deskripsi,
                        formatPemasukkan,
                        formatPengeluaran,
                        saldo,
                        metode
                    );
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DashboardManager fiturm = new DashboardManager();
            fiturm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e) { }
        private void button6_Click(object sender, EventArgs e) { }
        private void button7_Click(object sender, EventArgs e) { }
        private void button8_Click(object sender, EventArgs e) { }
        private void button9_Click(object sender, EventArgs e) { }
        private void button10_Click(object sender, EventArgs e) { }

        private void button7_Click_1(object sender, EventArgs e)
        {
            Update_Stok_Otomatis fitur3m = new Update_Stok_Otomatis();
            fitur3m.Show();
            this.Hide();
        }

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
                _Login formLogin = new _Login();
                formLogin.ShowDialog();
                this.Close();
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
    }
}