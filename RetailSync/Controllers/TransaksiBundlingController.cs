using Npgsql;
using RetailSync.Helpers;
using System;
using System.Data;
using System.Windows.Forms;

namespace RetailSync.Controllers
{
    public class TransaksiBundlingController
    {
        // 1. Fungsi mengambil paket bundling aktif
        public DataTable GetPaketAktif()
        {
            DataTable dt = new DataTable();
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                string query = "SELECT id_paket, nama_paket, harga_paket FROM paket_bundling WHERE is_aktif = TRUE;";
                using var cmd = new NpgsqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat paket bundling: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        // 2. Fungsi Simpan Transaksi Bundling yang sudah diperbaiki (Sinkron dengan Laporan Keuangan)
        public bool SimpanTransaksiBundling(int idKasir, DataTable keranjangBelanja, decimal grandTotal)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            using var tx = conn.BeginTransaction();

            try
            {
                // LANGKAH A: Catat transaksi induk (Mengisi tabel transaksi agar Laporan Keuangan Admin terisi)
                string sqlTransaksi = @"INSERT INTO transaksi (id_pengguna, total) 
                                        VALUES (@idKasir, @total) RETURNING id_transaksi;";
                using var cmdTransaksi = new NpgsqlCommand(sqlTransaksi, conn, tx);
                cmdTransaksi.Parameters.AddWithValue("@idKasir", idKasir);
                cmdTransaksi.Parameters.AddWithValue("@total", grandTotal);

                int idTransaksiBaru = Convert.ToInt32(cmdTransaksi.ExecuteScalar());

                // LANGKAH B: Iterasi isi keranjang bundling kasir
                foreach (DataRow row in keranjangBelanja.Rows)
                {
                    int idPaket = Convert.ToInt32(row["id_paket"]);
                    int qtyPaketDibeli = Convert.ToInt32(row["qty_paket"]);

                    // LANGKAH C: Ambil daftar produk penyusun paket tersebut, lengkap dengan harga_jual aslinya
                    string sqlItemPaket = @"SELECT ip.id_produk, ip.jumlah, p.harga_jual 
                                            FROM item_paket ip
                                            JOIN produk p ON ip.id_produk = p.id_produk
                                            WHERE ip.id_paket = @idPaket;";

                    using var cmdItem = new NpgsqlCommand(sqlItemPaket, conn, tx);
                    cmdItem.Parameters.AddWithValue("@idPaket", idPaket);

                    DataTable dtProdukDalamPaket = new DataTable();
                    using (var readerItem = cmdItem.ExecuteReader())
                    {
                        dtProdukDalamPaket.Load(readerItem);
                    }

                    // LANGKAH D: Masukkan ke detail item_transaksi dan kurangi stok produk satuan
                    foreach (DataRow drProduk in dtProdukDalamPaket.Rows)
                    {
                        int idProduk = Convert.ToInt32(drProduk["id_produk"]);
                        int qtyPerPaket = Convert.ToInt32(drProduk["jumlah"]);
                        decimal hargaJualAsli = Convert.ToDecimal(drProduk["harga_jual"]);

                        // Menghitung total qty riil produk yang keluar gudang
                        int totalPotongStok = qtyPerPaket * qtyPaketDibeli;

                        // 1. Update stok produk ke tabel 'produk'
                        string sqlUpdateStok = @"UPDATE produk SET stok = stok - @potong 
                                                 WHERE id_produk = @idProduk AND stok >= @potong;";
                        using var cmdUpdate = new NpgsqlCommand(sqlUpdateStok, conn, tx);
                        cmdUpdate.Parameters.AddWithValue("@potong", totalPotongStok);
                        cmdUpdate.Parameters.AddWithValue("@idProduk", idProduk);

                        int rowsAffected = cmdUpdate.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            // Trigger Rollback otomatis jika ada salah satu item yang kehabisan stok sebelum dibeli
                            throw new Exception($"Stok produk dengan ID {idProduk} tidak mencukupi untuk memenuhi Paket Bundling!");
                        }

                        // 2. Insert ke item_transaksi dengan nominal harga asli agar kalkulasi performa produk terlaris tetap valid
                        decimal subtotalItem = hargaJualAsli * totalPotongStok;

                        string sqlInsertDetail = @"INSERT INTO item_transaksi (id_transaksi, id_produk, jumlah, harga_satuan, subtotal, id_paket) 
                                                   VALUES (@idTrx, @idProd, @qty, @harga, @subtotal, @idPaket);";

                        using var cmdInsert = new NpgsqlCommand(sqlInsertDetail, conn, tx);
                        cmdInsert.Parameters.AddWithValue("@idTrx", idTransaksiBaru);
                        cmdInsert.Parameters.AddWithValue("@idProd", idProduk);
                        cmdInsert.Parameters.AddWithValue("@qty", totalPotongStok);
                        cmdInsert.Parameters.AddWithValue("@harga", hargaJualAsli);
                        cmdInsert.Parameters.AddWithValue("@subtotal", subtotalItem);
                        cmdInsert.Parameters.AddWithValue("@idPaket", idPaket);

                        cmdInsert.ExecuteNonQuery();
                    }
                }

                // Jika seluruh rangkaian eksekusi aman tanpa hambatan, simpan permanen ke DB
                tx.Commit();
                return true;
            }
            catch (Exception ex)
            {
                // Jika terjadi error, kembalikan kondisi database ke semula sebelum tombol simpan diklik
                tx.Rollback();
                MessageBox.Show("Gagal menyimpan transaksi bundling: \n" + ex.Message, "Error Transaksi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}