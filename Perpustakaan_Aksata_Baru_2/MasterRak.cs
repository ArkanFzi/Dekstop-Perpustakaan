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
    // Nama class fixed: MasterRak
    public partial class MasterRak : UserControl
    {
        // Variabel untuk menyimpan ID rak yang sedang dipilih
        private string selectedRakId = string.Empty;

        public MasterRak()
        {
            InitializeComponent();
            // Menghubungkan event Load saat User Control dibuat
            this.Load += MasterRak_Load;
        }

        private void MasterRak_Load(object sender, EventArgs e)
        {
            LoadRakData();
            ClearForm();
        }

        // ----------------------------------------------------------------
        // FUNGSI MEMUAT DATA KE DATAGRIDVIEW (READ)
        // ----------------------------------------------------------------
        private void LoadRakData(string searchTerm = "")
        {
            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    // Seleksi kolom sesuai tabel rak
                    string query = "SELECT rak_id, rak_nama, rak_lokasi, rak_kapasitas FROM rak";

                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        // Filter berdasarkan Nama atau Lokasi
                        query += " WHERE rak_nama LIKE @search OR rak_lokasi LIKE @search";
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
                        dgvRak.DataSource = dt;

                        // Sembunyikan kolom ID
                        if (dgvRak.Columns.Contains("rak_id"))
                        {
                            dgvRak.Columns["rak_id"].Visible = false;
                        }

                        dgvRak.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal memuat data rak: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ----------------------------------------------------------------
        // FUNGSI UTILITY & HELPER
        // ----------------------------------------------------------------

        private void ClearForm()
        {
            txtNamaRak.Clear();
            txtLokasiRak.Clear();
            txtKapasitas.Clear();
            txtSearch.Clear();

            selectedRakId = string.Empty;
            txtNamaRak.Focus();
        }

        private string GenerateRakId()
        {
            // WARNING: Ganti ini dengan logika Generate ID yang benar
            return "RK" + DateTime.Now.Ticks.ToString().Substring(10, 5);
        }

        private bool IsValidKapasitas(string kapasitas)
        {
            // Memastikan Kapasitas adalah angka
            return int.TryParse(kapasitas, out _);
        }

        // ----------------------------------------------------------------
        // EVENT DATAGRIDVIEW CLICK (LOAD DATA KE FORM UNTUK UPDATE/DELETE)
        // ----------------------------------------------------------------

        private void dgvRak_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRak.Rows[e.RowIndex];

                selectedRakId = row.Cells["rak_id"].Value.ToString();

                // Mengisi form dengan data yang dipilih
                txtNamaRak.Text = row.Cells["rak_nama"].Value.ToString();
                txtLokasiRak.Text = row.Cells["rak_lokasi"].Value.ToString();
                txtKapasitas.Text = row.Cells["rak_kapasitas"].Value.ToString();
            }
        }

        // ----------------------------------------------------------------
        // EVENT TOMBOL INSERT (CREATE)
        // ----------------------------------------------------------------
        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNamaRak.Text) || string.IsNullOrEmpty(txtLokasiRak.Text) || string.IsNullOrEmpty(txtKapasitas.Text))
            {
                MessageBox.Show("Nama Rak, Lokasi, dan Kapasitas wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!IsValidKapasitas(txtKapasitas.Text))
            {
                MessageBox.Show("Kapasitas harus berupa angka bilangan bulat.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newId = GenerateRakId();

            string query = @"INSERT INTO rak (rak_id, rak_nama, rak_lokasi, rak_kapasitas) 
                             VALUES (@id, @nama, @lokasi, @kapasitas)";

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", newId);
                        cmd.Parameters.AddWithValue("@nama", txtNamaRak.Text);
                        cmd.Parameters.AddWithValue("@lokasi", txtLokasiRak.Text);
                        cmd.Parameters.AddWithValue("@kapasitas", Convert.ToInt32(txtKapasitas.Text));

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Rak berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadRakData();
                        ClearForm();
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627)
                    {
                        MessageBox.Show("ID atau Nama Rak sudah ada.", "Gagal Tambah", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (string.IsNullOrEmpty(selectedRakId))
            {
                MessageBox.Show("Pilih rak yang ingin diubah dari tabel.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtNamaRak.Text) || string.IsNullOrEmpty(txtLokasiRak.Text) || string.IsNullOrEmpty(txtKapasitas.Text))
            {
                MessageBox.Show("Nama Rak, Lokasi, dan Kapasitas wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!IsValidKapasitas(txtKapasitas.Text))
            {
                MessageBox.Show("Kapasitas harus berupa angka bilangan bulat.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"UPDATE rak SET 
                             rak_nama = @nama, 
                             rak_lokasi = @lokasi, 
                             rak_kapasitas = @kapasitas
                             WHERE rak_id = @id";

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedRakId);
                        cmd.Parameters.AddWithValue("@nama", txtNamaRak.Text);
                        cmd.Parameters.AddWithValue("@lokasi", txtLokasiRak.Text);
                        cmd.Parameters.AddWithValue("@kapasitas", Convert.ToInt32(txtKapasitas.Text));

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Data rak berhasil diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadRakData();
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
            if (string.IsNullOrEmpty(selectedRakId))
            {
                MessageBox.Show("Pilih rak yang ingin dihapus dari tabel.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Apakah Anda yakin ingin menghapus rak ini?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string query = "DELETE FROM rak WHERE rak_id = @id";

                using (SqlConnection conn = new SqlConnection(Koneksi.conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedRakId);
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Rak berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadRakData();
                            ClearForm();
                        }
                    }
                    catch (SqlException ex)
                    {
                        // Error 547: Foreign Key constraint (jika rak masih digunakan oleh buku)
                        if (ex.Number == 547)
                        {
                            MessageBox.Show("Gagal menghapus rak. Rak ini masih menampung buku terdaftar dan tidak dapat dihapus.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            LoadRakData(txtSearch.Text);
        }

        // ----------------------------------------------------------------
        // EVENT LAINNYA (TIDAK ADA FUNGSI KHUSUS)
        // ----------------------------------------------------------------
        private void txtNamaRak_TextChanged(object sender, EventArgs e) { }
        private void txtLokasiRak_TextChanged(object sender, EventArgs e) { }
        private void txtKapasitas_TextChanged(object sender, EventArgs e) { }
    }
}