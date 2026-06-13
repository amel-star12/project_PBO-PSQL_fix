using RetailSync.Controllers;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace RetailSync.Views.Manager
{
    public partial class Fitur2Transaksi : Form
    {
        private _TransaksiController _transaksiController;
        // Berdasarkan SQL pengguna (Manager Budi Santoso = id_pengguna 2)
        private const int ID_PENGGUNA_TETAP = 2;

        private decimal grandTotal = 0;

        public Fitur2Transaksi()
        {
            InitializeComponent();
            _transaksiController = new _TransaksiController();
            this.Load += Fitur2Transaksi_Load;
        }

        private void Fitur2Transaksi_Load(object sender, EventArgs e)
        {
            SetupTabelKeranjang();
            LoadProdukKeCombo();
        }

        private void SetupTabelKeranjang()
        {
            dataGridView1.Rows.Clear();
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
        }

        private void LoadProdukKeCombo()
        {
            List<ProdukPilihan> produkList = _transaksiController.GetProdukUntukCombo();

            comboBox1.Items.Clear();
            foreach (var prod in produkList)
            {
                comboBox1.Items.Add(prod);
            }
        }

        private void btnTambahKeranjang_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is ProdukPilihan produkTerpilih && numericUpDown1.Value > 0)
            {
                int qty = (int)numericUpDown1.Value;
                decimal subtotal = produkTerpilih.Harga * qty;

                dataGridView1.Rows.Add(produkTerpilih.IdProduk, produkTerpilih.NamaProduk, produkTerpilih.Harga, qty, subtotal);

                grandTotal += subtotal;
                label6.Text = $"Rp {grandTotal:N0}";

                comboBox1.SelectedIndex = -1;
                numericUpDown1.Value = 1;
            }
            else
            {
                MessageBox.Show("Silakan pilih produk dan tentukan jumlahnya!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void btnSimpan_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Keranjang belanja masih kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Membaca semua data (termasuk harga_satuan & subtotal) dari tabel UI
            List<ItemKeranjang> listBelanjaan = new List<ItemKeranjang>();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                listBelanjaan.Add(new ItemKeranjang
                {
                    IdProduk = Convert.ToInt32(row.Cells[0].Value),
                    Jumlah = Convert.ToInt32(row.Cells[3].Value),
                    HargaSatuan = Convert.ToDecimal(row.Cells[2].Value),
                    Subtotal = Convert.ToDecimal(row.Cells[4].Value)
                });
            }

            // Kirim ke controller: list belanjaan, ID Kasir, dan total tagihan nota
            bool sukses = _transaksiController.SimpanBanyakTransaksi(listBelanjaan, ID_PENGGUNA_TETAP, grandTotal);

            if (sukses)
            {
                MessageBox.Show("Transaksi berhasil disimpan ke database! 🎉", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdProduk(object sender, EventArgs e)
        {
            // Biarkan kosong
        }
        
    }
}