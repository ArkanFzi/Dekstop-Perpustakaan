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
    public partial class Master_Penulis : UserControl
    {
        // Variabel untuk menyimpan ID penulis yang sedang dipilih
        private string selectedPenulisId = string.Empty;

        public Master_Penulis()
        {
            InitializeComponent();
        }

        private void Master_Penulis_Load(object sender, EventArgs e)
        {
            LoadPenulisData();
            ClearForm();
        }

        // ----------------------------------------------------------------
        // FUNGSI MEMUAT DATA KE DATAGRIDVIEW (READ)
        // ----------------------------------------------------------------
        private void LoadPenulisData(string searchTerm = "")
        {
            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    // KOREKSI: Menggunakan nama kolom yang benar: penulis_tmpdlahir
                    string query = "SELECT penulis_id, penulis_nama, penulis_tmpdlahir, penulis_tgl_lahir FROM penulis";

                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        // KOREKSI: Menggunakan nama kolom yang benar: penulis_tmpdlahir
                        query += " WHERE penulis_nama LIKE @search OR penulis_tmpdlahir LIKE @search";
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
                        dgvPenulis.DataSource = dt;

                        // Sembunyikan kolom ID
                        if (dgvPenulis.Columns.Contains("penulis_id"))
                        {
                            dgvPenulis.Columns["penulis_id"].Visible = false;
                        }

                        // Format Tanggal Lahir 
                        if (dgvPenulis.Columns.Contains("penulis_tgl_lahir"))
                        {
                            dgvPenulis.Columns["penulis_tgl_lahir"].DefaultCellStyle.Format = "dd MMMM yyyy";
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal memuat data penulis: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ----------------------------------------------------------------
        // FUNGSI UTILITY & HELPER
        // ----------------------------------------------------------------

        private void ClearForm()
        {
            txtNama.Clear();
            txtTmptLahir.Clear();
            dtpTanggalLahir.Value = DateTime.Now;
            txtSearch.Clear();

            selectedPenulisId = string.Empty;
            txtNama.Focus();
        }

        private string GeneratePenulisId()
        {
            // Ganti ini dengan logika ID Generator Anda
            return "PNL" + DateTime.Now.Ticks.ToString().Substring(10, 5);
        }

        // ----------------------------------------------------------------
        // EVENT DATAGRIDVIEW CLICK (LOAD DATA KE FORM UNTUK UPDATE/DELETE)
        // ----------------------------------------------------------------

        private void dgvPenulis_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPenulis.Rows[e.RowIndex];

                selectedPenulisId = row.Cells["penulis_id"].Value.ToString();

                txtNama.Text = row.Cells["penulis_nama"].Value.ToString();
                // KOREKSI: Menggunakan nama kolom yang benar: penulis_tmpdlahir
                txtTmptLahir.Text = row.Cells["penulis_tmpdlahir"].Value.ToString();

                if (row.Cells["penulis_tgl_lahir"].Value != DBNull.Value)
                {
                    dtpTanggalLahir.Value = Convert.ToDateTime(row.Cells["penulis_tgl_lahir"].Value);
                }
            }
        }

        // ----------------------------------------------------------------
        // EVENT TOMBOL INSERT (CREATE)
        // ----------------------------------------------------------------
        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNama.Text))
            {
                MessageBox.Show("Nama penulis wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newId = GeneratePenulisId();

            // KOREKSI: Menggunakan nama kolom yang benar: penulis_tmpdlahir
            string query = @"INSERT INTO penulis (penulis_id, penulis_nama, penulis_tmpdlahir, penulis_tgl_lahir) 
                             VALUES (@id, @nama, @tempat, @tgl_lahir)";

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", newId);
                        cmd.Parameters.AddWithValue("@nama", txtNama.Text);
                        cmd.Parameters.AddWithValue("@tempat", txtTmptLahir.Text);
                        cmd.Parameters.AddWithValue("@tgl_lahir", dtpTanggalLahir.Value.Date);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Penulis berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPenulisData();
                        ClearForm();
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627)
                    {
                        MessageBox.Show("ID penulis sudah ada.", "Gagal Tambah", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("Terjadi error database: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // ----------------------------------------------------------------
        // EVENT TOMBOL EDIT (UPDATE)
        // ----------------------------------------------------------------
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedPenulisId))
            {
                MessageBox.Show("Pilih penulis yang ingin diubah dari tabel.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtNama.Text))
            {
                MessageBox.Show("Nama penulis wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // KOREKSI: Menggunakan nama kolom yang benar: penulis_tmpdlahir
            string query = @"UPDATE penulis SET 
                             penulis_nama = @nama, 
                             penulis_tmpdlahir = @tempat, 
                             penulis_tgl_lahir = @tgl_lahir
                             WHERE penulis_id = @id";

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedPenulisId);
                        cmd.Parameters.AddWithValue("@nama", txtNama.Text);
                        cmd.Parameters.AddWithValue("@tempat", txtTmptLahir.Text);
                        cmd.Parameters.AddWithValue("@tgl_lahir", dtpTanggalLahir.Value.Date);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Data penulis berhasil diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPenulisData();
                        ClearForm();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal mengubah data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ----------------------------------------------------------------
        // EVENT TOMBOL DELETE (DELETE)
        // ----------------------------------------------------------------
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedPenulisId))
            {
                MessageBox.Show("Pilih penulis yang ingin dihapus dari tabel.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Apakah Anda yakin ingin menghapus penulis ini?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string query = "DELETE FROM penulis WHERE penulis_id = @id";

                using (SqlConnection conn = new SqlConnection(Koneksi.conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedPenulisId);
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Penulis berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadPenulisData();
                            ClearForm();
                        }
                    }
                    catch (SqlException ex)
                    {
                        // Error 547: Foreign Key constraint (jika penulis sudah memiliki buku)
                        if (ex.Number == 547)
                        {
                            MessageBox.Show("Gagal menghapus penulis. Penulis ini masih memiliki buku terdaftar dan tidak dapat dihapus.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show("Gagal menghapus data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        // ----------------------------------------------------------------
        // EVENT PENCARIAN
        // ----------------------------------------------------------------
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadPenulisData(txtSearch.Text);
        }

        // ----------------------------------------------------------------
        // EVENT LAINNYA
        // ----------------------------------------------------------------
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void txtNama_TextChanged(object sender, EventArgs e) { }
        private void txtTmptLahir_TextChanged(object sender, EventArgs e) { }
        private void dtpTanggalLahir_ValueChanged(object sender, EventArgs e) { }
    }
}