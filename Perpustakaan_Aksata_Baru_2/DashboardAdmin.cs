using System;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
// ... (using lainnya)

namespace Perpustakaan_Aksata_Baru_2
{
    public partial class DashboardAdmin : Form
    {
        // ⚠️ ASUMSI NAMA KONTROL USER:
        // peminjamanBuku1 (Instance dari PeminjamanBuku di desain)
        // pengembalianBuku1 (Instance dari PengembalianBuku di desain)

        public DashboardAdmin()
        {
            InitializeComponent();

            // 🚀 PENTING: Hubungkan Referensi ke User Control Pengembalian 🚀
            // Memungkinkan PengembalianBuku memanggil balik DashboardAdmin
            if (this.pengembalianBuku1 != null) // Cek null untuk keamanan
            {
                this.pengembalianBuku1.SetDashboardReference(this);
            }

            // ⚠️ Kritis: Hubungkan Referensi PeminjamanBuku (JIKA diperlukan oleh PeminjamanBuku)
            // Ini diperlukan jika PeminjamanBuku juga perlu memanggil balik DashboardAdmin
            // if (this.peminjamanBuku1 != null)
            // {
            //     this.peminjamanBuku1.SetDashboardReference(this); 
            // }

            statistikAdmin1.BringToFront();
        }

        // ----------------------------------------------------------------
        // MEKANISME KOMUNIKASI UNTUK REFRESH DATA (DI MODIFIKASI)
        // ----------------------------------------------------------------

        /// <summary>
        /// Dipanggil dari PengembalianBuku setelah transaksi sukses. 
        /// Tugasnya adalah memerintahkan PeminjamanBuku dan PengembalianBuku untuk me-refresh DataGrid.
        /// </summary>
        /// 
        // Di file DashboardAdmin.cs (Tambahkan di dalam public partial class DashboardAdmin : Form)

        // Variabel state
        private string loggedInUserId;

        // ⭐ METHOD PERBAIKAN: Konstruktor yang menerima userId
        public DashboardAdmin(string userId)
        {
            InitializeComponent();
            this.loggedInUserId = userId;
            // Anda bisa memanggil method inisialisasi Admin UC di sini
        }
        // Catatan: Konstruktor default public DashboardAdmin() harus tetap ada.
        public void RefreshPeminjamanUC()
        {
            try
            {
                // 1. Refresh Data Grid di PeminjamanBuku (Agar status peminjaman hilang/berubah)
                // ⚠️ Mengganti RefreshDataGrid() menjadi LoadDataPeminjaman()
                if (this.peminjamanBuku1 != null)
                {
                    this.peminjamanBuku1.LoadDataPeminjaman();
                }

                // 2. Refresh Data Grid di PengembalianBuku (Agar transaksi yang baru selesai hilang dari daftar)
                if (this.pengembalianBuku1 != null)
                {
                    // ⚠️ Memanggil method publik yang ada di PengembalianBuku.cs
                    // Kita asumsikan LoadDataBelumKembali() bersifat publik atau kita buatkan wrapper.
                    this.pengembalianBuku1.LoadDataBelumKembali();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saat me-refresh data di User Controls: " + ex.Message, "Error Refresh", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ----------------------------------------------------------------
        // EVENT NAVIGASI & LOGOUT (TETAP SAMA, HANYA DIPERBAIKI PEMANGGILAN)
        // ----------------------------------------------------------------

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            statistikAdmin1.BringToFront();
        }

        private void btnNavMasterSiswa_Click(object sender, EventArgs e)
        {
            masterSiswa1.BringToFront();
        }

        private void btnNavMasterBuku_Click(object sender, EventArgs e)
        {
            masterBuku1.BringToFront();
        }

        // Master Penulis
        private void button1_Click(object sender, EventArgs e)
        {
            master_Penulis1.BringToFront();
        }

        // Master Kategori
        private void button2_Click(object sender, EventArgs e)
        {
            kategori1.BringToFront();
        }

        // Master Penerbit
        private void button3_Click(object sender, EventArgs e)
        {
            penerbit1.BringToFront();
        }

        // Master Rak
        private void button4_Click(object sender, EventArgs e)
        {
            masterRak1.BringToFront();
        }

        private void btnNavPeminjaman_Click(object sender, EventArgs e)
        {
            peminjamanBuku1.BringToFront();
            // Refresh data saat pindah ke menu Peminjaman untuk memastikan data terbaru
            // ⚠️ Mengganti RefreshDataGrid() menjadi LoadDataPeminjaman()
            this.peminjamanBuku1.LoadDataPeminjaman();
        }

        private void btnNavPengembalian_Click(object sender, EventArgs e)
        {
            pengembalianBuku1.BringToFront();
            // Panggil method untuk me-load data di PengembalianBuku saat dibuka
            this.pengembalianBuku1.LoadDataBelumKembali();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Apakah Anda yakin ingin keluar?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Model.name = null;
                Login loginForm = new Login();
                loginForm.Show();
                this.Close();
            }
        }

        private void kategori1_Load(object sender, EventArgs e)
        {
            // Event yang tidak terpakai, biarkan kosong.
        }
    }
}