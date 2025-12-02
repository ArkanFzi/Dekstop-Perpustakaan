using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Perpustakaan_Aksata_Baru_2
{
    public partial class DashboardSiswa : Form
    {
        // ⭐ PENAMBAHAN 1: Variabel untuk menyimpan User ID
        private string loggedInUserId;

        public DashboardSiswa()
        {
            InitializeComponent();
            // Panggil method LoadData di constructor agar langsung tampil saat form dibuat
            statistikSiswa1.BringToFront();
            this.Load += DashboardSiswa_Load;
        }

        // ⭐ PENAMBAHAN 2: Konstruktor yang menerima 1 argumen (userId) untuk memperbaiki error di Login.cs
        public DashboardSiswa(string userId)
        {
            InitializeComponent();
            this.loggedInUserId = userId; // Simpan ID

            // Panggil method LoadData di constructor agar langsung tampil saat form dibuat
            statistikSiswa1.BringToFront();
            this.Load += DashboardSiswa_Load;

            // ⭐ PENAMBAHAN 3: Panggil method untuk menginisialisasi UC dengan ID
            InitializeUserControls(userId);
        }

        // ⭐ PENAMBAHAN 4: Method untuk Meneruskan User ID ke User Controls
        // Method ini hanya dipanggil sekali saat dashboard pertama kali dibuka
        private void InitializeUserControls(string userId)
        {
            // Asumsi setiap User Control memiliki method public void SetUserIdAndLoadData(string userId)

            // Set ID pada semua User Control yang ada
            if (statistikSiswa1 != null) statistikSiswa1.SetUserIdAndLoadData(userId);
            if (cariBuku1 != null) cariBuku1.SetUserId(userId); // CariBuku hanya perlu SetUserId
            if (peminjamanAktif1 != null) peminjamanAktif1.SetUserIdAndLoadData(userId);
            if (riwayatTranksaksi1 != null) riwayatTranksaksi1.SetUserIdAndLoadData(userId);
        }

        // ----------------------------------------------------------------
        // EVENT UTAMA: TAMPILKAN NAMA USER SAAT FORM DIMUAT
        // ----------------------------------------------------------------
        private void DashboardSiswa_Load(object sender, EventArgs e)
        {
            // Ambil nama dari Model class (session) yang disimpan saat login
            if (!string.IsNullOrEmpty(Model.name))
            {
                // Tampilkan nama di Label Selamat Datang
                lblWelcomeName.Text = "Selamat Datang, " + Model.name;
            }
            else
            {
                lblWelcomeName.Text = "Selamat Datang, Anggota";
            }
        }

        // ----------------------------------------------------------------
        // EVENT LOG OUT (Asumsi button4 adalah tombol Log Out)
        // ----------------------------------------------------------------
        private void button4_Click(object sender, EventArgs e)
        {
            // 1. Konfirmasi kepada pengguna
            DialogResult result = MessageBox.Show("Apakah Anda yakin ingin keluar?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // 2. Hapus Session (Mengosongkan Model.name)
                Model.name = null;

                // 3. Tampilkan Form Login
                // Pastikan nama class Login Anda benar (Login)
                Login loginForm = new Login();
                loginForm.Show();

                // 4. Tutup Form Dashboard saat ini
                this.Close();
            }
        }

        // ----------------------------------------------------------------
        // EVENT BAWAAN (Navigasi BringToFront tetap dipertahankan)
        // ----------------------------------------------------------------

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblWelcomeName_Click(object sender, EventArgs e)
        {

        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            // Muat ulang data Statistik
            if (statistikSiswa1 != null) statistikSiswa1.SetUserIdAndLoadData(loggedInUserId);
            statistikSiswa1.BringToFront();
        }

        private void btnCariBuku_Click(object sender, EventArgs e)
        {
            // Muat ulang data Cari Buku
            if (cariBuku1 != null) cariBuku1.LoadDaftarBuku(string.Empty);
            cariBuku1.BringToFront();
        }

        private void btnPeminjamanAktif_Click(object sender, EventArgs e)
        {
            // Muat ulang data Peminjaman Aktif
            if (peminjamanAktif1 != null) peminjamanAktif1.LoadPeminjamanAktif();
            peminjamanAktif1.BringToFront();
        }

        private void btnRiwayat_Click(object sender, EventArgs e)
        {
            // Muat ulang data Riwayat Transaksi
            if (riwayatTranksaksi1 != null) riwayatTranksaksi1.LoadRiwayatTransaksi();
            riwayatTranksaksi1.BringToFront();
        }
    }
}