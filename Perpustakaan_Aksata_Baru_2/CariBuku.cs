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

namespace Perpustakaan_Aksata_Baru_2
{
    public partial class CariBuku : UserControl
    {
        // ================================================================
        // 1. VARIABEL STATE & KONSTANTA
        // ================================================================

        private string loggedInUserId = string.Empty; // Akan diisi oleh DashboardSiswa
        private string selectedBukuId = string.Empty;
        private int selectedBukuStok = 0;
        private const int MAX_PINJAM_DAYS = 7;

        // Konstruktor Default
        public CariBuku()
        {
            InitializeComponent();
            this.Load += CariBuku_Load;
            InitializeComponentLogic();
        }

        // Konstruktor yang menerima User ID dari Dashboard
        public CariBuku(string userId) : this()
        {
            this.loggedInUserId = userId;
        }

        private void InitializeComponentLogic()
        {
            // Asumsi nama komponen: dtpTglPinjam, dtpTglKembali
            if (dtpTglPinjam != null) dtpTglPinjam.Value = DateTime.Now.Date;
            if (dtpTglKembali != null) dtpTglKembali.Value = DateTime.Now.Date.AddDays(MAX_PINJAM_DAYS);
            ClearDetailForm();
        }

        private void CariBuku_Load(object sender, EventArgs e)
        {
            LoadDaftarBuku();
        }

        // ================================================================
        // 2. FUNGSI UTILITY & HELPER
        // ================================================================

        private void ClearDetailForm()
        {
            selectedBukuId = string.Empty;
            selectedBukuStok = 0;

            // Asumsi nama komponen: lblJudulBuku, lblStok, lblBukuID, btnPinjamBuku
            if (lblJudulBuku != null) lblJudulBuku.Text = "-";
            if (lblStok != null) lblStok.Text = "Stok: -";
            if (lblBukuID != null) lblBukuID.Text = "-";

            if (dtpTglPinjam != null) dtpTglPinjam.Value = DateTime.Now.Date;
            if (dtpTglKembali != null) dtpTglKembali.Value = DateTime.Now.Date.AddDays(MAX_PINJAM_DAYS);

            if (btnPinjamBuku != null)
            {
                btnPinjamBuku.Enabled = false;
                btnPinjamBuku.Text = "Pinjam Buku";
            }
        }

        // ================================================================
        // 3. METHOD PUBLIC (Dipanggil dari DashboardSiswa)
        // ================================================================

        // METHOD WAJIB 1: Mengatur User ID
        public void SetUserId(string userId)
        {
            this.loggedInUserId = userId;
        }

        // METHOD WAJIB 2: Memuat Ulang Data Katalog
        public void LoadDaftarBuku(string keyword = "")
        {
            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    string query = @"
                        SELECT
                            B.buku_id,
                            B.buku_judul AS 'Judul Buku',
                            P.penulis_nama AS 'Penulis',
                            K.kategori_nama AS 'Kategori',
                            PBT.penerbit_nama AS 'Penerbit',
                            R.rak_nama AS 'Lokasi Rak',
                            B.buku_stok AS 'Stok Tersedia'
                        FROM buku B
                        -- ⭐ PERBAIKAN KRITIS PADA KLAUSA JOIN UNTUK FOREIGN KEY YANG BENAR ⭐
                        JOIN penulis P ON B.buku_penulis_id = P.penulis_id
                        JOIN kategori K ON B.buku_kategori_id = K.kategori_id
                        JOIN penerbit PBT ON B.buku_penerbit_id = PBT.penerbit_id
                        JOIN rak R ON B.buku_rak_id = R.rak_id
                    ";

                    if (!string.IsNullOrEmpty(keyword))
                    {
                        query += @"
                            WHERE 
                                B.buku_judul LIKE @keyword OR
                                P.penulis_nama LIKE @keyword OR
                                PBT.penerbit_nama LIKE @keyword
                        ";
                    }

                    query += " ORDER BY B.buku_judul ASC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrEmpty(keyword))
                        {
                            cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                        }

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dgvBuku != null) // Asumsi nama DataGridView Anda
                        {
                            dgvBuku.DataSource = dt;
                            if (dgvBuku.Columns.Contains("buku_id")) dgvBuku.Columns["buku_id"].Visible = false;
                            dgvBuku.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal memuat data buku: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            ClearDetailForm();
        }

        // ================================================================
        // 4. EVENT HANDLER TRANSAKSI & PENCARIAN
        // ================================================================

        // Asumsi nama komponen: txtKeyword
        private void btnCari_Click(object sender, EventArgs e)
        {
            if (txtKeyword != null)
            {
                LoadDaftarBuku(txtKeyword.Text);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (txtKeyword != null) txtKeyword.Clear();
            LoadDaftarBuku();
        }

        private void txtKeyword_TextChanged(object sender, EventArgs e)
        {
            // Opsional: Langsung panggil pencarian saat teks berubah
            // LoadDaftarBuku(txtKeyword.Text);
        }

        private void dgvBuku_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBuku.Rows[e.RowIndex];

                // Pastikan kolom buku_id ada dan memiliki nilai
                if (row.Cells["buku_id"].Value == null) return;

                selectedBukuId = row.Cells["buku_id"].Value.ToString();
                string judul = row.Cells["Judul Buku"].Value.ToString();
                selectedBukuStok = Convert.ToInt32(row.Cells["Stok Tersedia"].Value);

                // Update Label Detail
                if (lblJudulBuku != null) lblJudulBuku.Text = judul;
                if (lblStok != null) lblStok.Text = $"Stok: {selectedBukuStok}";
                if (lblBukuID != null) lblBukuID.Text = selectedBukuId;

                // Atur tombol Pinjam
                if (btnPinjamBuku != null)
                {
                    btnPinjamBuku.Enabled = selectedBukuStok > 0;
                    btnPinjamBuku.Text = (selectedBukuStok > 0) ? "Pinjam Buku Ini" : "Stok Habis";
                }
            }
        }

        // Asumsi nama komponen: dtpTglPinjam, dtpTglKembali
        private void dtpTglPinjam_ValueChanged(object sender, EventArgs e) { }
        private void dtpTglKembali_ValueChanged(object sender, EventArgs e) { }

        private void btnPinjamBuku_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedBukuId) || string.IsNullOrEmpty(loggedInUserId) || selectedBukuStok <= 0)
            {
                MessageBox.Show("Silakan pilih buku yang valid dan pastikan Anda login.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime tglPinjam = dtpTglPinjam.Value.Date;
            DateTime tglKembali = dtpTglKembali.Value.Date;

            if (tglKembali <= tglPinjam)
            {
                MessageBox.Show("Tanggal kembali harus lebih dari tanggal pinjam.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show($"Konfirmasi peminjaman buku '{lblJudulBuku.Text}'?\nJatuh tempo: {tglKembali.ToShortDateString()}", "Konfirmasi Pinjam", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            SqlConnection conn = new SqlConnection(Koneksi.conn);
            SqlTransaction trans = null;

            try
            {
                conn.Open();
                trans = conn.BeginTransaction();

                // 1. Generate ID Peminjaman
                string peminjamanID = "PJ" + DateTime.Now.ToString("yyMMddHHmm") + new Random().Next(100, 999).ToString();

                // 2. INSERT ke dbo.peminjaman
                string insertPeminjamanQuery = @"
                    INSERT INTO dbo.peminjaman (peminjaman_id, peminjaman_user_id, peminjaman_tgl_pinjam, peminjaman_tgl_kembali, peminjaman_status_kembali)
                    VALUES (@id, @userId, @tglPinjam, @tglKembali, 0)";

                using (SqlCommand cmdPeminjaman = new SqlCommand(insertPeminjamanQuery, conn, trans))
                {
                    cmdPeminjaman.Parameters.AddWithValue("@id", peminjamanID);
                    cmdPeminjaman.Parameters.AddWithValue("@userId", loggedInUserId);
                    cmdPeminjaman.Parameters.AddWithValue("@tglPinjam", tglPinjam);
                    cmdPeminjaman.Parameters.AddWithValue("@tglKembali", tglKembali);
                    cmdPeminjaman.ExecuteNonQuery();
                }

                // 3. INSERT ke dbo.peminjaman_detail
                string insertDetailQuery = @"
                    INSERT INTO dbo.peminjaman_detail (peminjaman_id, buku_id)
                    VALUES (@peminjamanID, @bukuID)";

                using (SqlCommand cmdDetail = new SqlCommand(insertDetailQuery, conn, trans))
                {
                    cmdDetail.Parameters.AddWithValue("@peminjamanID", peminjamanID);
                    cmdDetail.Parameters.AddWithValue("@bukuID", selectedBukuId);
                    cmdDetail.ExecuteNonQuery();
                }

                // 4. UPDATE Stok Buku di dbo.buku
                string updateStokQuery = @"
                    UPDATE dbo.buku 
                    SET buku_stok = buku_stok - 1 
                    WHERE buku_id = @bukuID AND buku_stok > 0";

                using (SqlCommand cmdStok = new SqlCommand(updateStokQuery, conn, trans))
                {
                    cmdStok.Parameters.AddWithValue("@bukuID", selectedBukuId);
                    cmdStok.ExecuteNonQuery();
                }

                trans.Commit();

                MessageBox.Show("Peminjaman berhasil dicatat.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh tampilan
                LoadDaftarBuku(txtKeyword.Text);
            }
            catch (Exception ex)
            {
                trans?.Rollback();
                MessageBox.Show("Transaksi peminjaman gagal: " + ex.Message, "Error Transaksi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearDetailForm();
        }

        // ----------------------------------------------------------------
        // EVENT HANDLER LAIN (Dibiarkan kosong/apa adanya)
        // ----------------------------------------------------------------

        private void lblJudulBuku_Click(object sender, EventArgs e) { }
        private void lblStok_Click(object sender, EventArgs e) { }
        private void lblBukuID_Click(object sender, EventArgs e) { }
    }
}