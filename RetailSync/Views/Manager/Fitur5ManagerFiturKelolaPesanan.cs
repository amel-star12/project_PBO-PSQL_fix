using System;
using System.Data;
using System.Windows.Forms;
using RetailSync.Controllers;

namespace RetailSync
{
    public partial class Fitur5ManagerFiturKelolaPesanan : Form
    {
        private KelolaPesananController _controller;
        private DataTable _dtProdukCombo;

        public Fitur5ManagerFiturKelolaPesanan()
        {
            InitializeComponent();
            _controller = new KelolaPesananController();

            this.WindowState = FormWindowState.Maximized;
            // Mapping Kolom DataGridView 1 (Daftar Produk)
            dataGridView1.AutoGenerateColumns = false;
            colNo.DataPropertyName = "no_urut";
            colProduk.DataPropertyName = "nama_produk";
            colKategori.DataPropertyName = "nama_kategori";
            colStok.DataPropertyName = "stok";

            // Mapping Kolom DataGridView 2 (Riwayat Restock)
            dataGridView2.AutoGenerateColumns = false;
            colTanggal.DataPropertyName = "tanggal";
            colProdukRestock.DataPropertyName = "nama_produk";
            colJumlah.DataPropertyName = "jumlah";
            colStokLama.DataPropertyName = "stok_lama";
            colStokBaru.DataPropertyName = "stok_baru";

            // Pasang Event Listeners
            this.Load += Fitur5ManagerFiturKelolaPesanan_Load;
            textBox1.TextChanged += TextBox1_TextChanged;
            comboBox2.SelectedIndexChanged += ComboBox2_SelectedIndexChanged;
            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;
            button3.Click += Button3_Click;
        }

        private void Fitur5ManagerFiturKelolaPesanan_Load(object sender, EventArgs e)
        {
            // Pastikan combobox kategori tersetting default
            if (comboBox2.SelectedIndex == -1) comboBox2.SelectedIndex = 0;

            LoadDaftarProduk();
            LoadRiwayatRestock();
            LoadDropdownProdukRestock();
        }

        // --- 1. MEMUAT TABEL & DROPDOWN ---

        private void LoadDaftarProduk()
        {
            string search = textBox1.Text;
            string kategori = comboBox2.Text;
            dataGridView1.DataSource = _controller.GetDaftarProduk(search, kategori);
        }

        private void LoadRiwayatRestock()
        {
            dataGridView2.DataSource = _controller.GetRiwayatRestock();
        }

        private void LoadDropdownProdukRestock()
        {
            // Isi combobox produk untuk form restock (ComboBox1)
            _dtProdukCombo = _controller.GetDropdownProduk();
            comboBox1.DataSource = _dtProdukCombo;
            comboBox1.DisplayMember = "nama_produk";
            comboBox1.ValueMember = "id_produk";
            comboBox1.SelectedIndex = -1; // Kosongkan saat awal
            textBox2.Text = "";
            numericUpDown1.Value = 0;
        }

        // --- 2. EVENT PENCARIAN & FILTER ---

        private void TextBox1_TextChanged(object sender, EventArgs e)
        {
            // Fitur Live Search, refresh tabel saat user mengetik
            LoadDaftarProduk();
        }

        private void ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Refresh tabel saat user mengganti Kategori (Sembako, Minuman, dll)
            LoadDaftarProduk();
        }

        // --- 3. EVENT FORM RESTOCK (Pilih Produk & Simpan) ---

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Saat user memilih produk, tampilkan "Stok Saat ini" di textBox2 otomatis
            if (comboBox1.SelectedIndex != -1 && _dtProdukCombo != null)
            {
                DataRowView row = comboBox1.SelectedItem as DataRowView;
                if (row != null)
                {
                    textBox2.Text = row["stok"].ToString();
                }
            }
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            // Validasi Input
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Silakan pilih produk yang ingin di-restock!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int jumlahTambah = (int)numericUpDown1.Value;
            if (jumlahTambah <= 0)
            {
                MessageBox.Show("Jumlah stok yang ditambahkan harus lebih dari 0!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ambil Data Terpilih
            int idProduk = Convert.ToInt32(comboBox1.SelectedValue);
            int stokLama = Convert.ToInt32(textBox2.Text);

            // Eksekusi Controller
            bool sukses = _controller.SimpanRestock(idProduk, stokLama, jumlahTambah);

            if (sukses)
            {
                MessageBox.Show("Restock barang berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh Semua Data agar sinkron
                LoadDaftarProduk();
                LoadRiwayatRestock();
                LoadDropdownProdukRestock(); // Refresh agar stok saat ini di-update
            }
        }

        // Event bawaan navigasi (Bisa diisi nanti untuk pindah-pindah form)
        private void button7_Click(object sender, EventArgs e)
        {
            Update_Stok_Otomatis fitur3m = new Update_Stok_Otomatis();
            fitur3m.Show();
            this.Hide();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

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

        private void button10_Click_1(object sender, EventArgs e)
        {
            Fitur6ManagerFiturMonitoring fitur6m = new Fitur6ManagerFiturMonitoring();
            fitur6m.Show();
            this.Hide();
        }

        private void comboBox2_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}