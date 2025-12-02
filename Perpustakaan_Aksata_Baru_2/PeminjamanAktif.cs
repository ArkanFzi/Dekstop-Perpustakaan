using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Drawing;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization; // Diperlukan untuk formatting mata uang

namespace Perpustakaan_Aksata_Baru_2
{
    public partial class PeminjamanAktif : UserControl
    {
        // ================================================================
        // 1. VARIABEL STATE & KONSTRUKTOR
        // ================================================================

        // Variabel state: Menyimpan ID Anggota yang login, diisi dari Dashboard
        private string loggedInUserId = string.Empty;

        // ⭐ VARIABEL STATE UNTUK EDIT MODE ⭐
        private string currentPeminjamanIdToEdit = string.Empty;

        // Konstanta denda (diambil dari logika LoadStatistikPeminjaman)
        private const decimal DENDA_PER_HARI = 1000m;

        // Konstruktor Default
        public PeminjamanAktif()
        {
            InitializeComponent();
            this.Load += PeminjamanAktif_Load;

            // ⭐ INISIALISASI EVENT HANDLER UNTUK FITUR EDIT (SESUAI NAMA BARU) ⭐
            if (dgvPinjamAktif != null)
            {
                // Menggunakan CellClick karena ini menangani klik di seluruh sel
                dgvPinjamAktif.CellClick += dgvPinjamAktif_CellClickForEdit;
            }
            if (btnConfirmChange != null) // Nama event handler Anda
            {
                btnConfirmChange.Click += btnConfirmChange_Click; // Menggunakan nama method dari event handler Anda
            }
            if (btnCancel != null) // Nama event handler Anda
            {
                btnCancel.Click += btnCancel_Click; // Menggunakan nama method dari event handler Anda
            }

            // Atur mode edit menjadi tersembunyi saat awal dimuat
            SetEditMode(false);
        }

        // ⭐ Konstruktor yang disarankan (untuk inisialisasi awal ID, dipanggil jika UC dibuat baru)
        public PeminjamanAktif(string userId) : this()
        {
            this.loggedInUserId = userId;
        }

        private void PeminjamanAktif_Load(object sender, EventArgs e)
        {
            // Muat data jika User Control dimuat langsung dan ID sudah ada
            if (!string.IsNullOrEmpty(loggedInUserId))
            {
                LoadPeminjamanAktif();
            }
        }

        private void PeminjamanAktif_Load_1(object sender, EventArgs e) { /* Placeholder */ }


        // ================================================================
        // 2. METHOD PUBLIC (Dipanggil dari DashboardSiswa)
        // ================================================================

        // ⭐ METHOD PERBAIKAN 1: Menerima ID dan Memuat Data (untuk kompatibilitas Dashboard)
        public void SetUserIdAndLoadData(string userId)
        {
            this.loggedInUserId = userId;
            LoadPeminjamanAktif(); // Muat data segera setelah ID di-set
        }

        // ⭐ METHOD PERBAIKAN 2: Memuat Ulang Daftar Peminjaman Aktif (Logika Utama)
        public void LoadPeminjamanAktif()
        {
            if (string.IsNullOrEmpty(loggedInUserId))
            {
                if (dgvPinjamAktif != null) dgvPinjamAktif.DataSource = null;
                LoadStatistikPeminjaman(null); // Reset statistik jika ID kosong
                return;
            }

            // Pastikan mode edit dimatikan saat data dimuat ulang
            SetEditMode(false);

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                DataTable dt = new DataTable();
                try
                {
                    conn.Open();

                    // Query untuk mengambil peminjaman aktif (status_kembali = 0)
                    string query = @"
                        SELECT
                            P.peminjaman_id,
                            B.buku_judul AS 'Judul Buku',
                            P.peminjaman_tgl_pinjam AS 'Tanggal Pinjam',
                            P.peminjaman_tgl_kembali AS 'Jatuh Tempo',
                            -- Menghitung hari keterlambatan (0 atau positif jika terlambat)
                            CASE
                                WHEN P.peminjaman_tgl_kembali < GETDATE() 
                                THEN DATEDIFF(day, P.peminjaman_tgl_kembali, GETDATE()) 
                                ELSE 0 
                            END AS HariTerlambat, 
                            CASE
                                WHEN P.peminjaman_tgl_kembali < GETDATE() THEN 'TERLAMBAT'
                                ELSE 'AKTIF'
                            END AS 'Status Pinjam'
                        FROM peminjaman P
                        JOIN peminjaman_detail PD ON P.peminjaman_id = PD.peminjaman_id
                        JOIN buku B ON PD.buku_id = B.buku_id
                        WHERE P.peminjaman_user_id = @userId AND P.peminjaman_status_kembali = 0
                        ORDER BY P.peminjaman_tgl_kembali ASC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", loggedInUserId);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt); // Data terisi di sini

                        if (dgvPinjamAktif != null) // Asumsi nama DataGridView Anda
                        {
                            dgvPinjamAktif.DataSource = dt;

                            // Sembunyikan kolom yang tidak relevan
                            if (dgvPinjamAktif.Columns.Contains("peminjaman_id"))
                            {
                                dgvPinjamAktif.Columns["peminjaman_id"].Visible = false;
                            }
                            // HariTerlambat disembunyikan tapi diperlukan untuk perhitungan C#
                            if (dgvPinjamAktif.Columns.Contains("HariTerlambat"))
                            {
                                dgvPinjamAktif.Columns["HariTerlambat"].Visible = false;
                            }

                            dgvPinjamAktif.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                            HighlightTerlambat();
                        }

                        // ⭐ Panggil fungsi untuk mengisi label statistik
                        LoadStatistikPeminjaman(dt);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal memuat daftar peminjaman aktif: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    LoadStatistikPeminjaman(null); // Reset statistik jika error
                }
            }
        }

        // ================================================================
        // 3. LOGIKA STATISTIK & DENDA
        // ================================================================

        private void LoadStatistikPeminjaman(DataTable dtPeminjaman)
        {
            // const decimal DENDA_PER_HARI = 1000m; // Sudah didefinisikan sebagai field

            int totalAktif = 0;
            int pinjamTerlambat = 0;
            decimal totalDendaPotensial = 0m;

            // Hanya proses jika ada data
            if (dtPeminjaman != null && dtPeminjaman.Rows.Count > 0)
            {
                totalAktif = dtPeminjaman.Rows.Count;

                foreach (DataRow row in dtPeminjaman.Rows)
                {
                    int hariTerlambat = 0;
                    if (row["HariTerlambat"] != DBNull.Value)
                    {
                        hariTerlambat = Convert.ToInt32(row["HariTerlambat"]);
                    }

                    if (hariTerlambat > 0)
                    {
                        pinjamTerlambat++;
                        totalDendaPotensial += hariTerlambat * DENDA_PER_HARI;
                    }
                }
            }

            // ⭐ PENGISIAN LABEL STATISTIK ⭐
            if (lblTotalAktif != null)
            {
                lblTotalAktif.Text = totalAktif.ToString();
            }

            if (lblPinjamTerlambat != null)
            {
                lblPinjamTerlambat.Text = pinjamTerlambat.ToString();
            }

            if (lblTotalDendaPotensial != null)
            {
                // Format angka sebagai Rupiah
                lblTotalDendaPotensial.Text = string.Format(
                    CultureInfo.GetCultureInfo("id-ID"), "Rp {0:N0}", totalDendaPotensial);
            }
        }

        // ================================================================
        // 4. FUNGSI VISUAL DAN EVENT HANDLER
        // ================================================================

        private void HighlightTerlambat()
        {
            if (dgvPinjamAktif == null || dgvPinjamAktif.Rows.Count == 0) return;

            foreach (DataGridViewRow row in dgvPinjamAktif.Rows)
            {
                if (row.Cells["Status Pinjam"].Value != null &&
                    row.Cells["Status Pinjam"].Value.ToString() == "TERLAMBAT")
                {
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPeminjamanAktif();
        }

        private void dgvPinjamAktif_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Logika untuk menampilkan detail peminjaman yang diklik (jika diperlukan)
        }

        // ================================================================
        // 5. FITUR EDIT BUKU
        // ================================================================

        // ⭐ HELPER: Mengambil Buku ID dari peminjaman_detail ⭐
        private string GetBukuIdDariPeminjamanId(string peminjamanId)
        {
            if (string.IsNullOrEmpty(peminjamanId)) return string.Empty;

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    // Mengambil buku_id dari peminjaman_detail berdasarkan peminjaman_id
                    string query = @"SELECT buku_id FROM dbo.peminjaman_detail WHERE peminjaman_id = @peminjamanId";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@peminjamanId", peminjamanId);
                        return cmd.ExecuteScalar()?.ToString() ?? string.Empty;
                    }
                }
                catch
                {
                    return string.Empty;
                }
            }
        }

        // ⭐ FUNGSI BARU: Mengisi ComboBox Buku Pengganti (Menggunakan cbBukuBaru) ⭐
        private void LoadBukuPengganti(string bukuIdLama)
        {
            if (cbBukuBaru == null) return; // Menggunakan cbBukuBaru

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();

                    // Muat daftar buku yang tersedia, kecuali buku yang sedang dipinjam
                    string query = @"
                        SELECT buku_id, buku_judul 
                        FROM dbo.buku 
                        WHERE buku_stok > 0 AND buku_id <> @bukuIdLama 
                        ORDER BY buku_judul";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    // Pastikan @bukuIdLama selalu memiliki nilai (misal string kosong)
                    da.SelectCommand.Parameters.AddWithValue("@bukuIdLama", bukuIdLama ?? "");

                    DataTable dtBuku = new DataTable();
                    da.Fill(dtBuku);

                    cbBukuBaru.DataSource = dtBuku; // Menggunakan cbBukuBaru
                    cbBukuBaru.DisplayMember = "buku_judul";
                    cbBukuBaru.ValueMember = "buku_id";
                    cbBukuBaru.SelectedIndex = -1; // Kosongkan pilihan awal
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal memuat data buku pengganti: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ⭐ FUNGSI BARU: Mengatur mode Edit (Menampilkan/Menyembunyikan kontrol edit) ⭐
        private void SetEditMode(bool isEditing)
        {
            // ⭐ DISESUAIKAN DENGAN NAMA KONTROL ANDA: lblBukuLama, lblTanggalJatuhTempo, cbBukuBaru, btnConfirmChange, btnCancel ⭐
            // Asumsi lblEditIdPeminjaman adalah nama kontrol untuk ID yang diklik
            if (lblEditIdPeminjaman != null) lblEditIdPeminjaman.Visible = isEditing;
            if (lblTanggalJatuhTempo != null) lblTanggalJatuhTempo.Visible = isEditing;
            if (lblBukuLama != null) lblBukuLama.Visible = isEditing;
            if (cbBukuBaru != null) cbBukuBaru.Visible = isEditing;
            if (btnConfirmChange != null) btnConfirmChange.Visible = isEditing;
            if (btnCancel != null) btnCancel.Visible = isEditing;
        }

        // ⭐ HANDLER KLIK ROW UNTUK MENGAKTIFKAN EDIT MODE ⭐
        private void dgvPinjamAktif_CellClickForEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvPinjamAktif.Rows.Count <= e.RowIndex)
            {
                SetEditMode(false);
                return;
            }

            DataGridViewRow row = dgvPinjamAktif.Rows[e.RowIndex];

            // Ambil data yang diperlukan
            currentPeminjamanIdToEdit = row.Cells["peminjaman_id"].Value?.ToString();
            string judulLama = row.Cells["Judul Buku"].Value?.ToString();

            // Format tanggal Jatuh Tempo ke format yang lebih bersih
            string jatuhTempo = "N/A";
            if (row.Cells["Jatuh Tempo"].Value != null &&
                DateTime.TryParse(row.Cells["Jatuh Tempo"].Value.ToString(), out DateTime dtJatuhTempo))
            {
                jatuhTempo = dtJatuhTempo.ToString("dd/MM/yyyy");
            }

            string statusPinjam = row.Cells["Status Pinjam"].Value?.ToString();

            // Cek status, jangan izinkan ganti buku jika sudah terlambat
            if (statusPinjam == "TERLAMBAT")
            {
                MessageBox.Show("Tidak dapat mengganti buku karena status peminjaman sudah TERLAMBAT.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SetEditMode(false);
                return;
            }

            // Ambil buku_id lama (Memerlukan query terpisah)
            string bukuIdLama = GetBukuIdDariPeminjamanId(currentPeminjamanIdToEdit);

            // Tampilkan detail di UI (DISESUAIKAN DENGAN NAMA KONTROL ANDA)
            if (lblEditIdPeminjaman != null) lblEditIdPeminjaman.Text = currentPeminjamanIdToEdit;
            if (lblTanggalJatuhTempo != null) lblTanggalJatuhTempo.Text = jatuhTempo;
            if (lblBukuLama != null) lblBukuLama.Text = judulLama;

            LoadBukuPengganti(bukuIdLama);
            SetEditMode(true);
        }

        // ⭐ HANDLER KLIK TOMBOL CONFIRM EDIT (Menggunakan btnConfirmChange) ⭐
        private void btnConfirmChange_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentPeminjamanIdToEdit) || cbBukuBaru == null || cbBukuBaru.SelectedValue == null)
            {
                MessageBox.Show("Pilih peminjaman dan buku pengganti yang valid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string bukuIdBaru = cbBukuBaru.SelectedValue.ToString();
            string bukuIdLama = GetBukuIdDariPeminjamanId(currentPeminjamanIdToEdit);

            if (string.IsNullOrEmpty(bukuIdLama))
            {
                MessageBox.Show("Gagal mendapatkan Buku ID lama.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult dr = MessageBox.Show($"Yakin ingin mengganti buku peminjaman ID {currentPeminjamanIdToEdit}?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                if (ProcessGantiBuku(currentPeminjamanIdToEdit, bukuIdLama, bukuIdBaru))
                {
                    MessageBox.Show("Penggantian buku berhasil dan stok diperbarui.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    SetEditMode(false);
                    LoadPeminjamanAktif(); // Muat ulang data
                }
            }
        }

        // ⭐ HANDLER KLIK TOMBOL CANCEL EDIT (Menggunakan btnCancel) ⭐
        private void btnCancel_Click(object sender, EventArgs e)
        {
            SetEditMode(false);
            currentPeminjamanIdToEdit = string.Empty;
        }

        // ⭐ FUNGSI TRANSAKSI PENGGANTIAN BUKU ⭐
        private bool ProcessGantiBuku(string peminjamanId, string bukuIdLama, string bukuIdBaru)
        {
            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                SqlTransaction trans = null;
                try
                {
                    conn.Open();
                    trans = conn.BeginTransaction();

                    // 1. UPDATE peminjaman_detail: Ganti buku_id
                    string updateDetailQuery = @"
                        UPDATE dbo.peminjaman_detail 
                        SET buku_id = @bukuIdBaru 
                        WHERE peminjaman_id = @peminjamanId AND buku_id = @bukuIdLama";

                    using (SqlCommand cmdDetail = new SqlCommand(updateDetailQuery, conn, trans))
                    {
                        cmdDetail.Parameters.AddWithValue("@bukuIdBaru", bukuIdBaru);
                        cmdDetail.Parameters.AddWithValue("@peminjamanId", peminjamanId);
                        cmdDetail.Parameters.AddWithValue("@bukuIdLama", bukuIdLama);
                        cmdDetail.ExecuteNonQuery();
                    }

                    // 2. UPDATE STOK: Tambah stok buku lama
                    string tambahStokQuery = "UPDATE dbo.buku SET buku_stok = buku_stok + 1 WHERE buku_id = @bukuIdLama";
                    using (SqlCommand cmdStokLama = new SqlCommand(tambahStokQuery, conn, trans))
                    {
                        cmdStokLama.Parameters.AddWithValue("@bukuIdLama", bukuIdLama);
                        cmdStokLama.ExecuteNonQuery();
                    }

                    // 3. UPDATE STOK: Kurangi stok buku baru
                    string kurangiStokQuery = "UPDATE dbo.buku SET buku_stok = buku_stok - 1 WHERE buku_id = @bukuIdBaru";
                    using (SqlCommand cmdStokBaru = new SqlCommand(kurangiStokQuery, conn, trans))
                    {
                        cmdStokBaru.Parameters.AddWithValue("@bukuIdBaru", bukuIdBaru);
                        cmdStokBaru.ExecuteNonQuery();
                    }

                    trans.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    trans?.Rollback();
                    MessageBox.Show("Gagal memproses penggantian buku: " + ex.Message, "Error Transaksi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        // ================================================================
        // 6. EVENT HANDLER LAINNYA (DARI KODE ASLI)
        // ================================================================

        private void lblTotalAktif_Click(object sender, EventArgs e) { }
        private void lblPinjamTerlambat_Click(object sender, EventArgs e) { }
        private void lblTotalDendaPotensial_Click(object sender, EventArgs e) { }

        // Event handler yang disediakan di kode Anda, sekarang berisi logika display/selection
        private void lblBukuLama_Click(object sender, EventArgs e) { /* Sekarang lblBukuLama digunakan untuk menampilkan data */ }
        private void lblTanggalJatuhTempo_Click(object sender, EventArgs e) { /* Sekarang lblTanggalJatuhTempo digunakan untuk menampilkan data */ }
        private void cbBukuBaru_SelectedIndexChanged(object sender, EventArgs e) { /* Opsional: Logika jika pilihan ComboBox berubah */ }
    }
}