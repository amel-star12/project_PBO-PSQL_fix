using RetailSync.Controllers;
using RetailSync.Views.Admin;
using System;
using System.Data;
using System.Windows.Forms;

namespace RetailSync
{
    public partial class Fitur3AdminLihatRiwayatHarga : Form
    {
        private RiwayatHargaController _controller;

        public Fitur3AdminLihatRiwayatHarga()
        {
            InitializeComponent();
            _controller = new RiwayatHargaController();

            this.WindowState = FormWindowState.Maximized;

            // Matikan auto generate agar format dari designer Anda tidak berantakan
            dataGridView1.AutoGenerateColumns = false;

            // =================================═════════════════════════════════
            // PROSES SINKRONISASI AMAN (Anti-NullReferenceException)
            // =================================═════════════════════════════════
            // Menghubungkan Kolom Form ke Kolom Query di Controller secara aman
            if (colTanggal != null) colTanggal.DataPropertyName = "tanggal_format";
            if (colProduk != null) colProduk.DataPropertyName = "nama_produk";
            if (colHargaLama != null) colHargaLama.DataPropertyName = "harga_lama";
            if (colHargabaru != null) colHargabaru.DataPropertyName = "harga_baru";
            if (ColPerubahan != null) ColPerubahan.DataPropertyName = "perubahan_harga"; // <-- Ditambahkan agar kolom selisih terisi
            if (colKeterangan != null) colKeterangan.DataPropertyName = "keterangan";

            // Jika variabel di atas ternyata null karena masalah desainer, kita mapping lewat Index secara internal sesuai urutan designer
            if (colTanggal == null && dataGridView1.Columns.Count >= 6)
            {
                dataGridView1.Columns[0].DataPropertyName = "tanggal_format";
                dataGridView1.Columns[1].DataPropertyName = "nama_produk";
                dataGridView1.Columns[2].DataPropertyName = "harga_lama";
                dataGridView1.Columns[3].DataPropertyName = "harga_baru";
                dataGridView1.Columns[4].DataPropertyName = "perubahan_harga"; // <-- Diperbaiki indeksnya
                dataGridView1.Columns[5].DataPropertyName = "keterangan";      // <-- Diperbaiki indeksnya
            }

            // Daftarkan event Load secara manual
            this.Load += Fitur3Admin_Load;
        }

        private void Fitur3Admin_Load(object sender, EventArgs e)
        {
            LoadDataRiwayat();
        }

        private void LoadDataRiwayat()
        {
            // Ambil data dari controller yang sudah sinkron
            DataTable dtRiwayat = _controller.GetRiwayatHarga();

            // Masukkan langsung sebagai sumber data grid
            dataGridView1.DataSource = dtRiwayat;
        }

        // ========================================================================
        // SIDEBAR NAVIGATION EVENTS
        // ========================================================================
        private void button1_Click(object sender, EventArgs e)
        {
            DashboardAdmin fitura = new DashboardAdmin();
            fitura.Show();
            this.Hide();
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

        private void button4_Click(object sender, EventArgs e) { } // Halaman ini sendiri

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

        private void button9_Click(object sender, EventArgs e)
        {
            DialogResult pilihan = MessageBox.Show(
                "Yakin nih mau keluar dari sistem? \nPastikan semua kerjaan hari ini sudah tersimpan, ya! 👀",
                "Konfirmasi Keluar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (pilihan == DialogResult.Yes)
            {
                this.Hide();
                _Login formLogin = new _Login();
                formLogin.ShowDialog();
                this.Close();
            }
        }

        private void button10_Click(object sender, EventArgs e)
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