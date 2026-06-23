using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RetailSync.Controllers; // Memanggil InventoriController

namespace RetailSync.Views.Admin
{
    public partial class Fitur1AdminKelolaInventoriToko : Form
    {
        private InventoriController _controller;
        private int _idProdukTerpilih = 0;

        public Fitur1AdminKelolaInventoriToko()
        {
            InitializeComponent();

            _controller = new InventoriController();
            this.WindowState = FormWindowState.Maximized;

            // FIX: Pastikan pemasangan Event ini sesuai dengan fisik tombol di Designer Anda!
            // Di bawah ini diasumsikan b13=Tambah, b12=Edit, b11=Hapus, b10=Reset
            button13.Click += ButtonTambah_Click;     // button13 = Tombol Tambah
            button12.Click += ButtonEdit_Click;       // button12 = Tombol Edit
            button11.Click += ButtonHapus_Click;      // button11 = Tombol Hapus
            button10.Click += ButtonReset_Click;      // button10 = Tombol Clear/Reset

            textBox1.TextChanged += textBox1_TextChanged;
            dataGridView1.CellClick += DataGridView1_CellClick;
            checkBox1.CheckedChanged += CheckBoxKadaluarsa_CheckedChanged;

            this.Load += Fitur1AdminKelolaInventoriToko_Load;
        }

        private void Fitur1AdminKelolaInventoriToko_Load(object sender, EventArgs e)
        {
            LoadDataProduk();

            if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 0;
            if (comboBox2.Items.Count > 0) comboBox2.SelectedIndex = 0;
            dateTimePicker1.Enabled = false;
        }

        // ========================================================================
        // 1. BAGIAN LOGIKA CRUD INVENTORI
        // ========================================================================

        private void LoadDataProduk(string keyword = "")
        {
            dataGridView1.Rows.Clear();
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

                string statusInventori = "Aman";
                if (stok == 0) statusInventori = "Habis";
                else if (stok < 10) statusInventori = "Menipis";

                string kondisiExpired = "Tidak Ada";
                if (punyaExpired && tglExpiredDate.HasValue)
                {
                    TimeSpan selisih = tglExpiredDate.Value - DateTime.Now;
                    if (selisih.Days < 0) kondisiExpired = "KADALUARSA";
                    else if (selisih.Days <= 30) kondisiExpired = "Hampir Expired";
                    else kondisiExpired = "Aman";
                }

                dataGridView1.Rows.Add(id, nama, kategori, hargaBeli, hargaJual, stok, tglExpiredStr, statusInventori, kondisiExpired);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            LoadDataProduk(textBox1.Text);
        }

        private void CheckBoxKadaluarsa_CheckedChanged(object sender, EventArgs e)
        {
            dateTimePicker1.Enabled = checkBox1.Checked;
        }

        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // PASTIKAN: Nama kolom string ini ("colID", dll) sudah sesuai dengan name kolom di DataGridView Designer Anda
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
                    if (DateTime.TryParse(tglExp, out DateTime parsedDate))
                    {
                        dateTimePicker1.Value = parsedDate;
                    }
                }
            }
        }

        // TOMBOL TAMBAH DATA (button13)
        private void ButtonTambah_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text) || string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Mohon isi Nama, Harga Beli, dan Harga Jual terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validasi input angka aman agar tidak crash
            if (!decimal.TryParse(textBox3.Text, out decimal hargaBeli) || !decimal.TryParse(textBox4.Text, out decimal hargaJual))
            {
                MessageBox.Show("Harga Beli dan Harga Jual harus berupa angka valid tanpa huruf/simbol!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nama = textBox2.Text;
            string kategori = comboBox2.Text;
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

        // TOMBOL EDIT DATA (button12)
        private void ButtonEdit_Click(object sender, EventArgs e)
        {
            if (_idProdukTerpilih == 0)
            {
                MessageBox.Show("Pilih data di tabel terlebih dahulu yang ingin diedit!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validasi input angka aman agar tidak crash
            if (!decimal.TryParse(textBox3.Text, out decimal hargaBeli) || !decimal.TryParse(textBox4.Text, out decimal hargaJual))
            {
                MessageBox.Show("Harga Beli dan Harga Jual harus berupa angka valid!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nama = textBox2.Text;
            string kategori = comboBox2.Text;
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

        // TOMBOL HAPUS DATA (button11)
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

        // TOMBOL RESET DATA (button10)
        private void ButtonReset_Click(object sender, EventArgs e)
        {
            _idProdukTerpilih = 0;
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            numericUpDown1.Value = 0;
            if (comboBox2.Items.Count > 0) comboBox2.SelectedIndex = 0;
            checkBox1.Checked = false;
            dateTimePicker1.Value = DateTime.Now;
        }

        // ========================================================================
        // 2. BAGIAN NAVIGASI SIDEBAR
        // ========================================================================

        private void button1_Click(object sender, EventArgs e)
        {
            DashboardAdmin fitura = new DashboardAdmin();
            fitura.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e) { }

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

        // Method kosong bawaan designer dibiarkan agar tidak merusak file .designer.cs
        private void button3_Click(object sender, EventArgs e) { }
        private void button4_Click(object sender, EventArgs e) { }
        private void button5_Click(object sender, EventArgs e) { }
        private void button6_Click(object sender, EventArgs e) { }
        private void button7_Click(object sender, EventArgs e) { }
        private void button8_Click(object sender, EventArgs e) { }
        private void button10_Click(object sender, EventArgs e) { }
        private void button13_Click(object sender, EventArgs e) { }
        private void button12_Click(object sender, EventArgs e) { }
    }
}