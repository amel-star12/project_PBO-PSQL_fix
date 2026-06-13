using Npgsql;
using System;
using System.Collections.Generic;
using RetailSync.Helpers;

namespace RetailSync.Controllers
{
    // Model 1: Untuk mengisi dropdown (Pilihan Produk)
    public class ProdukPilihan
    {
        public int IdProduk { get; set; }
        public string NamaProduk { get; set; }
        public decimal Harga { get; set; }
        public override string ToString() => $"{NamaProduk} (Rp {Harga:N0})";
    }

    // Model 2: Keranjang Belanja (SUDAH DITAMBAHKAN HargaSatuan dan Subtotal)
    public class ItemKeranjang
    {
        public int IdProduk { get; set; }
        public int Jumlah { get; set; }
        public decimal HargaSatuan { get; set; }
        public decimal Subtotal { get; set; }
    }

    // Class Controller
    public class _TransaksiController
    {
        public List<ProdukPilihan> GetProdukUntukCombo()
        {
            List<ProdukPilihan> list = new List<ProdukPilihan>();

            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    // Ambil dari tabel sesuai skema database Anda
                    string sql = "SELECT id_produk, nama_produk, harga_jual FROM produk ORDER BY nama_produk ASC";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new ProdukPilihan
                            {
                                IdProduk = reader.GetInt32(0),
                                NamaProduk = reader.GetString(1),
                                Harga = reader.GetDecimal(2)
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("Gagal memuat produk: " + ex.Message, "Database Error");
                }
            }
            return list;
        }

        // FUNGSI SIMPAN: SUDAH DISESUAIKAN MENERIMA 3 ARGUMEN (List, int, decimal)
        public bool SimpanBanyakTransaksi(List<ItemKeranjang> daftarBelanja, int idPengguna, decimal totalSemua)
        {
            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    DateTime waktuSekarang = DateTime.Now;

                    using (NpgsqlTransaction transaction = conn.BeginTransaction())
                    {
                        // 1. Insert ke tabel Induk (transaksi) persis seperti file SQL Anda
                        string sqlTransaksi = @"
                            INSERT INTO transaksi (id_pengguna, total, waktu) 
                            VALUES (@idPengguna, @total, @waktu) RETURNING id_transaksi;";

                        int idTransaksiBaru;
                        using (NpgsqlCommand cmdTrans = new NpgsqlCommand(sqlTransaksi, conn, transaction))
                        {
                            cmdTrans.Parameters.AddWithValue("@idPengguna", idPengguna);
                            cmdTrans.Parameters.AddWithValue("@total", totalSemua);
                            cmdTrans.Parameters.AddWithValue("@waktu", waktuSekarang);

                            idTransaksiBaru = Convert.ToInt32(cmdTrans.ExecuteScalar());
                        }

                        // 2. Insert ke item_transaksi & Potong Stok Produk
                        foreach (var item in daftarBelanja)
                        {
                            string sqlItem = @"
                                INSERT INTO item_transaksi (id_transaksi, id_produk, jumlah, harga_satuan, subtotal) 
                                VALUES (@idTransaksi, @idProduk, @jumlah, @hargaSatuan, @subtotal)";

                            using (NpgsqlCommand cmdItem = new NpgsqlCommand(sqlItem, conn, transaction))
                            {
                                cmdItem.Parameters.AddWithValue("@idTransaksi", idTransaksiBaru);
                                cmdItem.Parameters.AddWithValue("@idProduk", item.IdProduk);
                                cmdItem.Parameters.AddWithValue("@jumlah", item.Jumlah);
                                cmdItem.Parameters.AddWithValue("@hargaSatuan", item.HargaSatuan);
                                cmdItem.Parameters.AddWithValue("@subtotal", item.Subtotal);
                                cmdItem.ExecuteNonQuery();
                            }

                            // Potong stok (ACID Compliant)
                            string sqlStok = "UPDATE produk SET stok = stok - @jumlah WHERE id_produk = @idProduk";
                            using (NpgsqlCommand cmdStok = new NpgsqlCommand(sqlStok, conn, transaction))
                            {
                                cmdStok.Parameters.AddWithValue("@jumlah", item.Jumlah);
                                cmdStok.Parameters.AddWithValue("@idProduk", item.IdProduk);
                                cmdStok.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("Gagal menyimpan transaksi: " + ex.Message, "Database Error");
                    return false;
                }
            }
        }
    }
}