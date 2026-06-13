using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using RetailSync.Controllers;

namespace RetailSync
{
    public partial class Fitur1ManagerInventori : Form
    {
        private InventoriController _controller;
        private int _idProdukTerpilih = 0; // Untuk menyimpan ID produk saat mau diedit/dihapus

        public Fitur1ManagerInventori()
        {
            InitializeComponent();
            _controller = new InventoriController();

            this.WindowState = FormWindowState.Maximized;
        }

        // Dijalankan saat form pertama kali terbuka
        private void FiturInventori_Load(object sender, EventArgs e)
        {
            LoadDataProduk();
            comboBox1.SelectedIndex = 0; // Set filter ke "Semua"
            comboBox2.SelectedIndex = 0; // Set kategori default
            dateTimePicker1.Enabled = false; // Default mati, kecuali checkbox dicentang

            // Mendaftarkan event handler untuk tombol-tombol di dalam kode (menghindari error designer)
            button1.Click += ButtonTambah_Click;
            button2.Click += ButtonEdit_Click;
            button3.Click += ButtonHapus_Click;
            button4.Click += ButtonReset_Click;
            checkBox1.CheckedChanged += CheckBoxKadaluarsa_CheckedChanged;
            dataGridView1.CellClick += DataGridView1_CellClick;
        }

        // Fungsi utama untuk memuat data ke DataGridView
        private void LoadDataProduk(string keyword = "")
        {
            dataGridView1.Rows.Clear(); // Bersihkan isi tabel dulu
            DataTable dt = _controller.GetProduk(keyword);

            foreach (DataRow row in dt.Rows)
            {
                int id = Convert.ToInt32(row["id_produk"]);
                string nama = row["nama_produk"].ToString();
                string kategori = row["kategori"].ToString();
                decimal hargaBeli = Convert.ToDecimal(row["harga_beli"]);
                decimal hargaJual = Convert.ToDecimal(row["harga_jual"]);
                int stok = Convert.ToInt32(row["stok"]);
                bool punyaExpired = Convert.ToBoolean(row["punya_kadaluarsa"]);

                string tglExpiredStr = "-";
                DateTime? tglExpiredDate = null;
                if (punyaExpired && row["tgl_kadaluarsa"] != DBNull.Value)
                {
                    tglExpiredDate = Convert.ToDateTime(row["tgl_kadaluarsa"]);
                    tglExpiredStr = tglExpiredDate.Value.ToString("dd/MM/yyyy");
                }

                // Kalkulasi Status Inventori (Aman, Menipis, Habis)
                string statusInventori = "Aman";
                if (stok == 0) statusInventori = "Habis";
                else if (stok < 10) statusInventori = "Menipis"; // Anggap < 10 itu menipis

                // Kalkulasi Kondisi Expired (Aman, Hampir Expired, Expired)
                string kondisiExpired = "Tidak Ada";
                if (punyaExpired && tglExpiredDate.HasValue)
                {
                    TimeSpan selisih = tglExpiredDate.Value - DateTime.Now;
                    if (selisih.Days < 0) kondisiExpired = "KADALUARSA";
                    else if (selisih.Days <= 30) kondisiExpired = "Hampir Expired";
                    else kondisiExpired = "Aman";
                }

                // Masukkan data ke DataGridView
                dataGridView1.Rows.Add(id, nama, kategori, hargaBeli, hargaJual, stok, tglExpiredStr, statusInventori, kondisiExpired);
            }
        }

        // Event saat text pencarian (TextBox1) diketik
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            LoadDataProduk(textBox1.Text);
        }

        // Event saat CheckBox Punya Kadaluarsa di-klik
        private void CheckBoxKadaluarsa_CheckedChanged(object sender, EventArgs e)
        {
            dateTimePicker1.Enabled = checkBox1.Checked;
        }

        // Event saat baris di DataGridView di-klik (Memindahkan data ke form Edit)
        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                _idProdukTerpilih = Convert.ToInt32(row.Cells["colID"].Value);
                textBox2.Text = row.Cells["colNama"].Value.ToString();
                comboBox2.Text = row.Cells["colKategori"].Value.ToString();
                textBox3.Text = row.Cells["colHargaBeli"].Value.ToString();
                textBox4.Text = row.Cells["colHargaJual"].Value.ToString();
                numericUpDown1.Value = Convert.ToDecimal(row.Cells["colStok"].Value);

                string tglExp = row.Cells["colTglExpired"].Value.ToString();
                if (tglExp == "-")
                {
                    checkBox1.Checked = false;
                }
                else
                {
                    checkBox1.Checked = true;
                    // Format konversi menyesuaikan settingan komputermu, aman pakai ParseExact jika perlu
                    if (DateTime.TryParse(tglExp, out DateTime parsedDate))
                    {
                        dateTimePicker1.Value = parsedDate;
                    }
                }
            }
        }

        // TOMBOL 1: TAMBAH DATA (Button Biru '+')
        private void ButtonTambah_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text) || string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Mohon isi Nama, Harga Beli, dan Harga Jual terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nama = textBox2.Text;
            string kategori = comboBox2.Text;
            decimal hargaBeli = Convert.ToDecimal(textBox3.Text);
            decimal hargaJual = Convert.ToDecimal(textBox4.Text);
            int stok = (int)numericUpDown1.Value;
            bool punyaExpired = checkBox1.Checked;
            DateTime? tglExpired = punyaExpired ? dateTimePicker1.Value : (DateTime?)null;

            if (_controller.TambahProduk(nama, kategori, hargaBeli, hargaJual, stok, punyaExpired, tglExpired))
            {
                MessageBox.Show("Data produk berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ButtonReset_Click(sender, e);
                LoadDataProduk();
            }
        }

        // TOMBOL 2: EDIT DATA
        private void ButtonEdit_Click(object sender, EventArgs e)
        {
            if (_idProdukTerpilih == 0)
            {
                MessageBox.Show("Pilih data di tabel terlebih dahulu yang ingin diedit!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nama = textBox2.Text;
            string kategori = comboBox2.Text;
            decimal hargaBeli = Convert.ToDecimal(textBox3.Text);
            decimal hargaJual = Convert.ToDecimal(textBox4.Text);
            int stok = (int)numericUpDown1.Value;
            bool punyaExpired = checkBox1.Checked;
            DateTime? tglExpired = punyaExpired ? dateTimePicker1.Value : (DateTime?)null;

            if (_controller.EditProduk(_idProdukTerpilih, nama, kategori, hargaBeli, hargaJual, stok, punyaExpired, tglExpired))
            {
                MessageBox.Show("Data produk berhasil diubah!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ButtonReset_Click(sender, e);
                LoadDataProduk();
            }
        }

        // TOMBOL 3: HAPUS DATA (Button Merah Sampah)
        private void ButtonHapus_Click(object sender, EventArgs e)
        {
            if (_idProdukTerpilih == 0)
            {
                MessageBox.Show("Pilih data di tabel terlebih dahulu yang ingin dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var konfirmasi = MessageBox.Show("Yakin ingin menghapus produk ini?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (konfirmasi == DialogResult.Yes)
            {
                if (_controller.HapusProduk(_idProdukTerpilih))
                {
                    MessageBox.Show("Data produk berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ButtonReset_Click(sender, e);
                    LoadDataProduk();
                }
            }
        }

        // TOMBOL 4: RESET / CLEAR FORM
        private void ButtonReset_Click(object sender, EventArgs e)
        {
            _idProdukTerpilih = 0;
            textBox2.Clear(); // Nama
            textBox3.Clear(); // Harga Beli
            textBox4.Clear(); // Harga Jual
            numericUpDown1.Value = 0; // Stok
            comboBox2.SelectedIndex = 0; // Kategori
            checkBox1.Checked = false; // Expired Check
            dateTimePicker1.Value = DateTime.Now;
        }

        // (Abaikan ini, ini bawaan dari designer-mu yang kosong)
        private void label1_Click(object sender, EventArgs e) { }
        private void button5_Click(object sender, EventArgs e)
        {
            DashboardManager fiturm = new DashboardManager();
            fiturm.Show();
            this.Hide();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Fitur1ManagerInventori fitur1m = new Fitur1ManagerInventori();
            fitur1m.Show();
            this.Hide();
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
    }
}