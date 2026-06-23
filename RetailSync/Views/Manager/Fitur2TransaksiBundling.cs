using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using RetailSync.Controllers; // Memanggil folder controller Anda
using RetailSync.Models;      // Memanggil model PaketBundling Anda

namespace RetailSync.Views.Manager
{
    public partial class Fitur2TransaksiBundling : Form
    {
        // 1. Inisialisasi controller bundling yang Anda kirimkan
        private BundlingController bundlingCtrl = new BundlingController();
        private DataTable dtKeranjang;
        
        // Definisikan ID Kasir/Manager aktif di background (Sesuaikan session aplikasi Anda jika ada)
        private int idKasirAktif = 2; 

        public Fitur2TransaksiBundling()
        {
            InitializeComponent();
            InisialisasiAwalKeranjang();
        }

        // 2. ATUR DATA SOURCE UNTUK DATA GRID VIEW DESIGNER
        private void InisialisasiAwalKeranjang()
        {
            dtKeranjang = new DataTable();
            
            // Kolom rahasia di background untuk menyimpan ID paket untuk dilempar ke item_transaksi
            dtKeranjang.Columns.Add("id_paket", typeof(int)); 
            
            // Kolom yang dipetakan langsung ke DataGridViewTextBoxColumn milik Anda
            dtKeranjang.Columns.Add("Nama Paket Bundling", typeof(string));
            dtKeranjang.Columns.Add("HargaPaket", typeof(decimal));
            dtKeranjang.Columns.Add("Qty", typeof(int));
            dtKeranjang.Columns.Add("Subtotal", typeof(decimal));

            dataGridView1.DataSource = dtKeranjang;

            // Hubungkan kolom data table dengan DataGridViewTextBoxColumn yang Anda buat di designer
            CoIdNamaPaketBundling.DataPropertyName = "Nama Paket Bundling";
            ColHargaPaket.DataPropertyName = "HargaPaket";
            ColQty.DataPropertyName = "Qty";
            ColSub.DataPropertyName = "Subtotal";

            // Sembunyikan kolom ID paket otomatis dari pandangan mata Kasir
            if (dataGridView1.Columns.Contains("id_paket"))
            {
                dataGridView1.Columns["id_paket"].Visible = false;
            }

            // Atur nilai awal label grand total (label6)
            label6.Text = "Rp 0";
            numericUpDown1.Value = 1; // Default beli minimal 1
        }

        // 3. LOAD DATA: Mengisi ComboBox langsung dari BundlingController milik Anda
        private void Fitur2TransaksiBundling_Load(object sender, EventArgs e)
        {
            // Mengambil list dari fungsi GetSemuaPaket() yang Anda miliki
            List<PaketBundling> semuaPaket = bundlingCtrl.GetSemuaPaket();
            
            // Filter: Hanya paket bertatus "Aktif" yang boleh muncul di kasir transaksi
            List<PaketBundling> paketAktif = new List<PaketBundling>();
            foreach (var paket in semuaPaket)
            {
                if (paket.Status == "Aktif") // Mengikuti properti status model Anda
                {
                    paketAktif.Add(paket);
                }
            }

            // Bind data ke ComboBox1 milik Anda
            comboBox1.DataSource = paketAktif;
            comboBox1.DisplayMember = "NamaPaket"; // Sesuai nama properti di Model PaketBundling Anda
            comboBox1.ValueMember = "IdPaket";     // Sesuai nama properti di Model PaketBundling Anda
            
            comboBox1.SelectedIndex = -1; // Kosongkan pilihan di awal biar rapi
            comboBox1.Text = "Pilih Bundling";
        }

        // 4. BUTTON 3 (TAMBAH) CLICK: Memasukkan paket pilihan ke dalam Keranjang
        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1 || numericUpDown1.Value <= 0)
            {
                MessageBox.Show("Pilih paket bundling dan tentukan jumlah Qty terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ambil objek Model PaketBundling yang sedang dipilih di ComboBox
            PaketBundling paketTerpilih = (PaketBundling)comboBox1.SelectedItem;
            
            int idPaket = paketTerpilih.IdPaket;
            string namaPaket = paketTerpilih.NamaPaket;
            decimal hargaPaket = paketTerpilih.HargaPaket;
            int qty = Convert.ToInt32(numericUpDown1.Value);
            decimal subtotal = hargaPaket * qty;

            // Masukkan data baris baru ke keranjang belanja
            dtKeranjang.Rows.Add(idPaket, namaPaket, hargaPaket, qty, subtotal);
            
            HitungUlangGrandTotal();

            // Reset input combo dan numeric ke keadaan semula
            comboBox1.SelectedIndex = -1;
            comboBox1.Text = "Pilih Bundling";
            numericUpDown1.Value = 1;
        }

        // 5. HITUNG GRAND TOTAL: Menjumlahkan seluruh subtotal ke label6
        private void HitungUlangGrandTotal()
        {
            decimal totalAkhir = 0;
            foreach (DataRow row in dtKeranjang.Rows)
            {
                totalAkhir += Convert.ToDecimal(row["Subtotal"]);
            }
            
            // Format angka menjadi mata uang Rupiah (Contoh: Rp 150.000)
            label6.Text = "Rp " + totalAkhir.ToString("N0");
        }

        // 6. BUTTON 1 (SIMPAN) CLICK: Menyimpan transaksi bundling lengkap ke PostgreSQL
        private void button1_Click(object sender, EventArgs e)
        {
            if (dtKeranjang.Rows.Count == 0)
            {
                MessageBox.Show("Keranjang transaksi bundling masih kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal grandTotalTransaksi = 0;
            
            // Buat DataTable ringkas untuk dikirim ke sistem eksekusi transaksi database
            DataTable dtKirimSistem = new DataTable();
            dtKirimSistem.Columns.Add("id_paket", typeof(int));
            dtKirimSistem.Columns.Add("qty_paket", typeof(int));

            foreach (DataRow row in dtKeranjang.Rows)
            {
                grandTotalTransaksi += Convert.ToDecimal(row["Subtotal"]);
                dtKirimSistem.Rows.Add(row["id_paket"], row["Qty"]);
            }

            // Gunakan class TransaksiBundlingController untuk pemrosesan nota & pengurangan stok gudang
            TransaksiBundlingController transaksiCtrl = new TransaksiBundlingController();
            bool sukses = transaksiCtrl.SimpanTransaksiBundling(idKasirAktif, dtKirimSistem, grandTotalTransaksi);

            if (sukses)
            {
                MessageBox.Show("Transaksi paket bundling berhasil disimpan ke database!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Bersihkan lembar kerja kasir kembali ke nol
                dtKeranjang.Clear();
                label6.Text = "Rp 0";
            }
        }

        // 7. BUTTON 2 (BATAL) CLICK: Mengosongkan seluruh baris keranjang belanja
        private void button2_Click(object sender, EventArgs e)
        {
            if (dtKeranjang.Rows.Count > 0)
            {
                DialogResult konfirmasi = MessageBox.Show("Apakah Anda yakin ingin membatalkan transaksi bundling ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (konfirmasi == DialogResult.Yes)
                {
                    dtKeranjang.Clear();
                    label6.Text = "Rp 0";
                    comboBox1.SelectedIndex = -1;
                    comboBox1.Text = "Pilih Bundling";
                    numericUpDown1.Value = 1;
                }
            }
        }
    }
}