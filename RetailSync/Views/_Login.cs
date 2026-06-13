using System;
using System.Windows.Forms;
using RetailSync.Controllers;
using RetailSync.Models;
using RetailSync.Views.Admin;

namespace RetailSync
{
    public partial class _Login : Form
    {
        // Deklarasikan AutentikasiController sesuai milikmu
        private AutentikasiController _autentikasiController;

        public _Login()
        {
            InitializeComponent();
            // Inisialisasi controllernya
            _autentikasiController = new AutentikasiController();

            // TULIS KODE INI AGAR PASSWORD JADI BINTANG:
            TbPassword.PasswordChar = '*';

            this.WindowState = FormWindowState.Maximized;
        }

        // ==============================================================
        // EVENT UTAMA: TOMBOL LOGIN DIKLIK
        // ==============================================================
        private void button1_Click_2(object sender, EventArgs e)
        {
            try
            {
                // Jalankan fungsi Login bawaan controllermu yang mengembalikan objek Pengguna
                Pengguna userLogon = _autentikasiController.Login(TbUsername.Text, TbPassword.Text);

                // Jika userLogon tidak null, artinya username & password cocok dan aktif
                if (userLogon != null)
                {
                    // Tampilkan pesan menggunakan data yang otomatis tersimpan di UserContext
                    MessageBox.Show("Selamat Datang, " + UserContext.Nama + "!", "Login Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Arahkan ke form masing-masing berdasarkan nama role dari UserContext
                    if (UserContext.NamaRole == "Admin")
                    {
                        DashboardAdmin admin = new DashboardAdmin();
                        admin.Show();
                        this.Hide();
                    }
                    else if (UserContext.NamaRole == "Manager")
                    {
                        DashboardManager manager = new DashboardManager();
                        manager.Show();
                        this.Hide();
                    }
                }
                else
                {
                    MessageBox.Show("Username atau Password salah (atau akun Anda dinonaktifkan)!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan sistem: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==============================================================

        private void Form1_Load(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void panel3_Paint(object sender, PaintEventArgs e) { }
        private void panel3_Paint_1(object sender, PaintEventArgs e) { }
        private void TbUsername_TextChanged_2(object sender, EventArgs e) { }
        private void TbPassword_TextChanged_2(object sender, EventArgs e) { }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }
    }
}