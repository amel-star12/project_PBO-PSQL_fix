using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using RetailSync.Controllers;

namespace RetailSync
{
    public partial class Update_Stok_Otomatis : Form
    {
        private StokController _stokController;

        public Update_Stok_Otomatis()
        {
            InitializeComponent();
            _stokController = new StokController();

            this.WindowState = FormWindowState.Maximized;

            // Setup DataGridView
            dataGridView1.AutoGenerateColumns = false;
            colNo.DataPropertyName = "id_produk";
            colNamaProduk.DataPropertyName = "nama_produk";
            colKategori.DataPropertyName = "nama_kategori";
            colStokSaatIni.DataPropertyName = "stok";
            colPerubahanTerakhir.DataPropertyName = "perubahan_terakhir";
            colSumber.DataPropertyName = "sumber";
            colStatus.DataPropertyName = "status";

            // Rapikan item ComboBox dari awal (menghindari tumpang tindih dari Designer)
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new string[] { "Semua Status", "Tersedia", "Menipis", "Habis" });
            comboBox1.SelectedIndex = 0;

            comboBox2.Items.Clear();
            comboBox2.Items.AddRange(new string[] { "Semua Kategori", "Sembako", "Minuman", "Kebersihan", "Cemilan" });
            comboBox2.SelectedIndex = 0;

            // Daftarkan event Load dan interaksi filter
            this.Load += Update_Stok_Otomatis_Load;
            textBox1.TextChanged += TextBoxCari_TextChanged;
            comboBox1.SelectedIndexChanged += Filter_SelectedIndexChanged;
            comboBox2.SelectedIndexChanged += Filter_SelectedIndexChanged;
        }

        private void Update_Stok_Otomatis_Load(object sender, EventArgs e)
        {
            LoadSummaryDashboard();
            LoadDataGrid();
        }

        // Memuat 4 kotak informasi di bagian atas
        // --- FUNGSI UNTUK MENGHITUNG DAN MENGISI 4 KOTAK DASHBOARD ---
        private void LoadSummaryDashboard()
        {
            // Siapkan wadah untuk menampung hasil hitungan
            int totalProduk = 0;
            int stokMasuk = 0;
            int stokKeluar = 0;
            int stokMenipis = 0;

            // Minta controller untuk menghitungnya dari PostgreSQL
            _stokController.GetSummaryStok(out totalProduk, out stokMasuk, out stokKeluar, out stokMenipis);

            // 🎯 MASUKKAN HASILNYA KE LABEL (Sesuai nama dari kiri ke kanan)
            label3.Text = totalProduk.ToString();             // Kiri 1: Total Produk
            label24.Text = stokMasuk.ToString() + " Item";    // Kiri 2: Stok Masuk Hari Ini
            label25.Text = stokKeluar.ToString() + " Item";   // Kiri 3: Stok Keluar Hari Ini
            label26.Text = stokMenipis.ToString();            // Kiri 4: Stok Menipis

            // Efek visual tambahan: Jika ada stok menipis, jadikan angkanya warna merah!
            if (stokMenipis > 0)
            {
                label26.ForeColor = Color.Red;
            }
            else
            {
                label26.ForeColor = Color.Black;
            }
        }

        // Memuat ulang data DataGridView berdasarkan inputan user
        private void LoadDataGrid()
        {
            string keyword = textBox1.Text;
            string statusFilter = comboBox1.Text;
            string kategoriFilter = comboBox2.Text;

            DataTable dt = _stokController.GetDaftarStokOtomatis(keyword, statusFilter, kategoriFilter);
            dataGridView1.DataSource = dt;
        }

        // Event: Saat teks pencarian diketik
        private void TextBoxCari_TextChanged(object sender, EventArgs e)
        {
            LoadDataGrid();
        }

        // Event: Saat ComboBox Status atau Kategori diubah
        private void Filter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDataGrid();
        }

        // -------------------------------------------------------------
        // -------------------------------------------------------------
        private void label1_Click(object sender, EventArgs e) { }
        private void label17_Click(object sender, EventArgs e) { }
        private void label22_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text == "Cari Produk...")
            {
                textBox1.Text = "";
                textBox1.ForeColor = Color.Black;
            }
        }

        private void button5_Click(object sender, EventArgs e)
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

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Update_Stok_Otomatis_Load_1(object sender, EventArgs e)
        {

        }
    }
}