using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Perpustakaan_Aksata_Baru_2
{
    public partial class PeminjamanBuku : UserControl
    {
        // Variabel ID disesuaikan dengan skema user_id dan buku_id
        private string selectedUserId = string.Empty;
        private string selectedBukuId = string.Empty;
        private string selectedPeminjamanId = string.Empty;
        private int currentStok = 0;

        // Konstanta untuk kolom peminjaman
        private const string COL_STATUS_KEMBALI = "peminjaman_status_kembali";
        private const string COL_NOTE = "peminjaman_note";
        private const string COL_USER_ID_FK = "peminjaman_user_id";

        public PeminjamanBuku()
        {
            InitializeComponent();
            // Semua koneksi event dipertahankan dari kode Anda:
            this.Load += PeminjamanBuku_Load;
            if (dgvDetailPinjam != null) dgvDetailPinjam.CellClick += dgvDetailPinjam_CellContentClick;
            if (btnSimpan != null) btnSimpan.Click += btnSimpan_Click;
            if (btnEdit != null) btnEdit.Click += btnEdit_Click;
            if (btnCancel != null) btnCancel.Click += btnCancel_Click;
            if (txtNamaAnggota != null) txtNamaAnggota.TextChanged += txtNamaAnggota_TextChanged;
            if (txtJudulBuku != null) txtJudulBuku.TextChanged += txtJudulBuku_TextChanged;

            // Event lain yang mungkin terhubung di Designer:
            if (dtpTglPinjam != null) dtpTglPinjam.ValueChanged += dtpTglPinjam_ValueChanged;
            if (dtpTglKembali != null) dtpTglKembali.ValueChanged += dtpTglKembali_ValueChanged;
            if (txtCatatan != null) txtCatatan.TextChanged += txtCatatan_TextChanged;
        }

        private void PeminjamanBuku_Load(object sender, EventArgs e)
        {
            ClearForm();
            LoadPeminjamanData();
        }

        // ================================================================
        // ✅ MEKANISME REFRESH DATA PUBLIC (dipanggil dari DashboardAdmin)
        // ================================================================

        /// <summary>
        /// Method ini dipanggil dari luar (DashboardAdmin) untuk memaksa DataGrid memuat ulang data.
        /// </summary>
        public void LoadDataPeminjaman()
        {
            LoadPeminjamanData();
        }

        // ----------------------------------------------------------------
        // FUNGSI UTILITY & HELPER (TIDAK BERUBAH)
        // ----------------------------------------------------------------

        private void ClearForm()
        {
            // Semua kontrol dipertahankan namanya seperti yang Anda berikan
            txtNamaAnggota.Clear();
            txtJudulBuku.Clear();
            txtCatatan.Clear();

            // if (label12 != null) label12.Text = "0"; // Disesuaikan dengan asumsi label Anda

            selectedUserId = string.Empty;
            selectedBukuId = string.Empty;
            selectedPeminjamanId = string.Empty;
            currentStok = 0;

            dtpTglPinjam.Value = DateTime.Now.Date;
            dtpTglKembali.Value = DateTime.Now.Date.AddDays(7);

            txtNamaAnggota.Focus();
        }

        private string GeneratePeminjamanId()
        {
            // Logika ID unik dipertahankan
            return "PJ" + DateTime.Now.Ticks.ToString().Substring(10, 5);
        }

        // ----------------------------------------------------------------
        // FUNGSI LOAD DATA TRANSAKSI (READ)
        // ----------------------------------------------------------------
        private void LoadPeminjamanData(string searchTerm = "")
        {
            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    string query = $@"
                        SELECT 
                            P.peminjaman_id, 
                            U.user_nama AS Nama_Anggota, 
                            B.buku_judul AS Judul_Buku,
                            P.peminjaman_tgl_pinjam, 
                            P.peminjaman_tgl_kembali,
                            P.{COL_STATUS_KEMBALI} 
                        FROM peminjaman P
                        JOIN users U ON P.{COL_USER_ID_FK} = U.user_id 
                        JOIN peminjaman_detail PD ON P.peminjaman_id = PD.peminjaman_id
                        JOIN buku B ON PD.buku_id = B.buku_id
                        WHERE P.{COL_STATUS_KEMBALI} = 0 -- 0 berarti 'Dipinjam'
                    ";

                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        query += " AND (U.user_nama LIKE @search OR B.buku_judul LIKE @search)";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrEmpty(searchTerm))
                        {
                            cmd.Parameters.AddWithValue("@search", "%" + searchTerm + "%");
                        }

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dgvDetailPinjam != null)
                        {
                            dgvDetailPinjam.DataSource = dt;

                            if (dgvDetailPinjam.Columns.Contains("peminjaman_id"))
                            {
                                dgvDetailPinjam.Columns["peminjaman_id"].Visible = false;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal memuat data peminjaman: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadDetailPeminjaman(string pid)
        {
            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    string query = $@"
                        SELECT 
                            U.user_id, U.user_nama, 
                            B.buku_id, B.buku_judul, B.buku_stok,
                            P.peminjaman_tgl_pinjam, P.peminjaman_tgl_kembali, P.{COL_NOTE}
                        FROM peminjaman P
                        JOIN users U ON P.{COL_USER_ID_FK} = U.user_id
                        JOIN peminjaman_detail PD ON P.peminjaman_id = PD.peminjaman_id
                        JOIN buku B ON PD.buku_id = B.buku_id
                        WHERE P.peminjaman_id = @pid
                    ";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@pid", pid);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                selectedPeminjamanId = pid;
                                selectedUserId = reader["user_id"].ToString();
                                selectedBukuId = reader["buku_id"].ToString();
                                currentStok = Convert.ToInt32(reader["buku_stok"]);

                                if (txtNamaAnggota != null) txtNamaAnggota.Text = reader["user_nama"].ToString();
                                if (txtJudulBuku != null) txtJudulBuku.Text = reader["buku_judul"].ToString();

                                if (txtCatatan != null) txtCatatan.Text = reader[COL_NOTE] == DBNull.Value ? "" : reader[COL_NOTE].ToString();

                                if (dtpTglPinjam != null) dtpTglPinjam.Value = Convert.ToDateTime(reader["peminjaman_tgl_pinjam"]);
                                if (dtpTglKembali != null) dtpTglKembali.Value = Convert.ToDateTime(reader["peminjaman_tgl_kembali"]);

                                // if (label12 != null) label12.Text = currentStok.ToString(); 
                            }
                            else
                            {
                                ClearForm();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal memuat detail peminjaman: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        // ----------------------------------------------------------------
        // EVENT HANDLER PENCARIAN (TIDAK BERUBAH)
        // ----------------------------------------------------------------

        private void txtNamaAnggota_TextChanged(object sender, EventArgs e)
        {
            selectedUserId = string.Empty;
            if (txtNamaAnggota == null || string.IsNullOrEmpty(txtNamaAnggota.Text)) return;

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT TOP 1 user_id FROM users WHERE user_nama = @nama";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nama", txtNamaAnggota.Text);
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            selectedUserId = result.ToString();
                        }
                    }
                }
                catch (Exception ex) { /* Abaikan error pada TextChanged jika tidak fatal */ }
            }
        }

        private void txtJudulBuku_TextChanged(object sender, EventArgs e)
        {
            selectedBukuId = string.Empty;
            currentStok = 0;
            // if (label12 != null) label12.Text = "0"; 

            if (txtJudulBuku == null || string.IsNullOrEmpty(txtJudulBuku.Text)) return;

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT TOP 1 buku_id, buku_stok FROM buku WHERE buku_judul = @judul";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@judul", txtJudulBuku.Text);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                selectedBukuId = reader["buku_id"].ToString();
                                currentStok = Convert.ToInt32(reader["buku_stok"]);
                                // if (label12 != null) label12.Text = currentStok.ToString();
                            }
                        }
                    }
                }
                catch (Exception ex) { /* Abaikan error pada TextChanged jika tidak fatal */ }
            }
        }

        // ----------------------------------------------------------------
        // EVENT TOMBOL CRUD (TIDAK BERUBAH)
        // ----------------------------------------------------------------

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedUserId))
            {
                MessageBox.Show("Anggota tidak ditemukan. Masukkan Nama Anggota yang benar.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(selectedBukuId))
            {
                MessageBox.Show("Buku tidak ditemukan. Masukkan Judul Buku yang benar.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (currentStok <= 0)
            {
                MessageBox.Show("Stok buku kosong atau habis.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dtpTglKembali.Value.Date <= dtpTglPinjam.Value.Date)
            {
                MessageBox.Show("Tanggal kembali harus lebih dari tanggal pinjam.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newPeminjamanId = GeneratePeminjamanId();

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                SqlTransaction trans = null;
                try
                {
                    conn.Open();
                    trans = conn.BeginTransaction();

                    // 1. INSERT ke tabel peminjaman
                    string insertPeminjamanQuery = $@"
                        INSERT INTO peminjaman (
                            peminjaman_id, {COL_USER_ID_FK}, peminjaman_tgl_pinjam, 
                            peminjaman_tgl_kembali, {COL_STATUS_KEMBALI}, {COL_NOTE}, peminjaman_denda
                        ) 
                        VALUES (
                            @pid, @uid, @tgl_pinjam, @tgl_kembali, 0, @note, NULL
                        )";

                    using (SqlCommand cmd = new SqlCommand(insertPeminjamanQuery, conn, trans))
                    {
                        cmd.Parameters.AddWithValue("@pid", newPeminjamanId);
                        cmd.Parameters.AddWithValue("@uid", selectedUserId);
                        cmd.Parameters.AddWithValue("@tgl_pinjam", dtpTglPinjam.Value.Date);
                        cmd.Parameters.AddWithValue("@tgl_kembali", dtpTglKembali.Value.Date);
                        cmd.Parameters.AddWithValue("@note", string.IsNullOrEmpty(txtCatatan.Text) ? (object)DBNull.Value : txtCatatan.Text);
                        cmd.ExecuteNonQuery();
                    }

                    // 2. INSERT ke tabel peminjaman_detail
                    string insertDetailQuery = @"
                        INSERT INTO peminjaman_detail (peminjaman_detail_id, peminjaman_id, buku_id) 
                        VALUES (@pdet_id, @pid, @bid)";

                    using (SqlCommand cmd = new SqlCommand(insertDetailQuery, conn, trans))
                    {
                        cmd.Parameters.AddWithValue("@pdet_id", "PD" + newPeminjamanId);
                        cmd.Parameters.AddWithValue("@pid", newPeminjamanId);
                        cmd.Parameters.AddWithValue("@bid", selectedBukuId);
                        cmd.ExecuteNonQuery();
                    }


                    // 3. UPDATE STOK BUKU (-1)
                    string updateStokQuery = "UPDATE buku SET buku_stok = buku_stok - 1 WHERE buku_id = @bid AND buku_stok > 0";

                    using (SqlCommand cmd = new SqlCommand(updateStokQuery, conn, trans))
                    {
                        cmd.Parameters.AddWithValue("@bid", selectedBukuId);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            throw new Exception("Gagal mengurangi stok. Stok mungkin sudah habis atau ID buku tidak valid.");
                        }
                    }

                    trans.Commit();

                    MessageBox.Show("Peminjaman berhasil disimpan. Stok buku berkurang 1.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadPeminjamanData();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    trans?.Rollback();
                    MessageBox.Show("Gagal menyimpan transaksi: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedPeminjamanId))
            {
                MessageBox.Show("Pilih transaksi peminjaman dari tabel di bawah untuk diedit.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dtpTglKembali.Value.Date <= dtpTglPinjam.Value.Date)
            {
                MessageBox.Show("Tanggal kembali harus lebih dari tanggal pinjam.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = $@"
                UPDATE peminjaman SET 
                peminjaman_tgl_kembali = @tgl_kembali, 
                {COL_NOTE} = @note
                WHERE peminjaman_id = @pid AND {COL_STATUS_KEMBALI} = 0
            ";

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@pid", selectedPeminjamanId);
                        cmd.Parameters.AddWithValue("@tgl_kembali", dtpTglKembali.Value.Date);
                        cmd.Parameters.AddWithValue("@note", string.IsNullOrEmpty(txtCatatan.Text) ? (object)DBNull.Value : txtCatatan.Text);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Transaksi berhasil diperbarui.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadPeminjamanData();
                            ClearForm();
                        }
                        else
                        {
                            MessageBox.Show("Gagal memperbarui. Transaksi mungkin sudah dikembalikan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal mengubah transaksi: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedPeminjamanId) || string.IsNullOrEmpty(selectedBukuId))
            {
                MessageBox.Show("Pilih transaksi peminjaman dari tabel di bawah untuk dibatalkan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Apakah Anda yakin ingin membatalkan transaksi peminjaman ini? Stok buku akan dikembalikan.", "Konfirmasi Batal", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(Koneksi.conn))
                {
                    SqlTransaction trans = null;
                    try
                    {
                        conn.Open();
                        trans = conn.BeginTransaction();

                        // Cek status, hanya batalkan yang statusnya 0 (Dipinjam)
                        string checkStatusQuery = $"SELECT {COL_STATUS_KEMBALI} FROM peminjaman WHERE peminjaman_id = @pid";
                        using (SqlCommand cmdCheck = new SqlCommand(checkStatusQuery, conn, trans))
                        {
                            cmdCheck.Parameters.AddWithValue("@pid", selectedPeminjamanId);
                            object statusResult = cmdCheck.ExecuteScalar();
                            // Jika statusResult adalah 1 (True), batalkan.
                            if (statusResult != null && Convert.ToBoolean(statusResult))
                            {
                                throw new Exception("Transaksi sudah dikembalikan, tidak bisa dibatalkan.");
                            }
                        }

                        // 1. DELETE dari peminjaman_detail (harus duluan karena FK)
                        string deleteDetailQuery = "DELETE FROM peminjaman_detail WHERE peminjaman_id = @pid";
                        using (SqlCommand cmd = new SqlCommand(deleteDetailQuery, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@pid", selectedPeminjamanId);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. DELETE transaksi peminjaman
                        string deleteQuery = "DELETE FROM peminjaman WHERE peminjaman_id = @pid";
                        using (SqlCommand cmd = new SqlCommand(deleteQuery, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@pid", selectedPeminjamanId);
                            cmd.ExecuteNonQuery();
                        }

                        // 3. UPDATE STOK BUKU (+1)
                        string updateStokQuery = "UPDATE buku SET buku_stok = buku_stok + 1 WHERE buku_id = @bid";

                        using (SqlCommand cmd = new SqlCommand(updateStokQuery, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@bid", selectedBukuId);
                            cmd.ExecuteNonQuery();
                        }

                        trans.Commit();

                        MessageBox.Show("Transaksi peminjaman berhasil dibatalkan. Stok buku dikembalikan 1.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadPeminjamanData();
                        ClearForm();
                    }
                    catch (Exception ex)
                    {
                        trans?.Rollback();
                        MessageBox.Show("Gagal membatalkan transaksi: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // ----------------------------------------------------------------
        // EVENT DATAGRIDVIEW CLICK (TIDAK BERUBAH)
        // ----------------------------------------------------------------
        private void dgvDetailPinjam_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvDetailPinjam != null)
            {
                DataGridViewRow row = dgvDetailPinjam.Rows[e.RowIndex];

                if (dgvDetailPinjam.Columns.Contains("peminjaman_id") && row.Cells["peminjaman_id"].Value != null)
                {
                    selectedPeminjamanId = row.Cells["peminjaman_id"].Value.ToString();

                    // Muat detail untuk mengisi form
                    LoadDetailPeminjaman(selectedPeminjamanId);
                }
                else
                {
                    ClearForm();
                }
            }
        }

        // ----------------------------------------------------------------
        // EVENT LAINNYA (DIPERTAHANKAN)
        // ----------------------------------------------------------------
        private void dtpTglPinjam_ValueChanged(object sender, EventArgs e) { }
        private void dtpTglKembali_ValueChanged(object sender, EventArgs e) { }
        private void txtCatatan_TextChanged(object sender, EventArgs e) { }
    }
}