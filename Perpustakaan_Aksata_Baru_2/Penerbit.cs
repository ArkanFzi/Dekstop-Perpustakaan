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
    // Nama class fixed: Penerbit
    public partial class Penerbit : UserControl
    {
        // Variabel untuk menyimpan ID penerbit yang sedang dipilih
        private string selectedPenerbitId = string.Empty;

        public Penerbit()
        {
            InitializeComponent();
            // Menghubungkan event Load saat User Control dibuat
            this.Load += Penerbit_Load;
        }

        private void Penerbit_Load(object sender, EventArgs e)
        {
            LoadPenerbitData();
            ClearForm();
        }

        // ----------------------------------------------------------------
        // FUNGSI MEMUAT DATA KE DATAGRIDVIEW (READ)
        // ----------------------------------------------------------------
        private void LoadPenerbitData(string searchTerm = "")
        {
            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    // KOREKSI: Menggunakan nama kolom yang benar: penerbit_notelp
                    string query = "SELECT penerbit_id, penerbit_nama, penerbit_alamat, penerbit_notelp, penerbit_email FROM penerbit";

                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        // Filter berdasarkan Nama atau Alamat
                        query += " WHERE penerbit_nama LIKE @search OR penerbit_alamat LIKE @search";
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
                        dgvPenerbit.DataSource = dt;

                        // Sembunyikan kolom ID
                        if (dgvPenerbit.Columns.Contains("penerbit_id"))
                        {
                            dgvPenerbit.Columns["penerbit_id"].Visible = false;
                        }

                        dgvPenerbit.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal memuat data penerbit: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ----------------------------------------------------------------
        // FUNGSI UTILITY & HELPER
        // ----------------------------------------------------------------

        private void ClearForm()
        {
            txtName.Clear();    // Nama
            txtAddress.Clear(); // Alamat
            txtTelp.Clear();    // Telp
            txtEmail.Clear();   // Email
            txtSearch.Clear();  // Search

            selectedPenerbitId = string.Empty;
            txtName.Focus();
        }

        private string GeneratePenerbitId()
        {
            // WARNING: Ganti ini dengan logika Generate ID yang benar
            return "PBT" + DateTime.Now.Ticks.ToString().Substring(10, 5);
        }

        // ----------------------------------------------------------------
        // EVENT DATAGRIDVIEW CLICK (LOAD DATA KE FORM UNTUK UPDATE/DELETE)
        // ----------------------------------------------------------------

        private void dgvPenerbit_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPenerbit.Rows[e.RowIndex];

                selectedPenerbitId = row.Cells["penerbit_id"].Value.ToString();

                // Mengisi form dengan data yang dipilih
                txtName.Text = row.Cells["penerbit_nama"].Value.ToString();
                txtAddress.Text = row.Cells["penerbit_alamat"].Value.ToString();
                // KOREKSI: Menggunakan nama kolom yang benar: penerbit_notelp
                txtTelp.Text = row.Cells["penerbit_notelp"].Value.ToString();
                txtEmail.Text = row.Cells["penerbit_email"].Value.ToString();
            }
        }

        // ----------------------------------------------------------------
        // EVENT TOMBOL INSERT (CREATE)
        // ----------------------------------------------------------------
        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtAddress.Text))
            {
                MessageBox.Show("Nama dan Alamat wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newId = GeneratePenerbitId();

            // KOREKSI: Menggunakan nama kolom yang benar: penerbit_notelp
            string query = @"INSERT INTO penerbit (penerbit_id, penerbit_nama, penerbit_alamat, penerbit_notelp, penerbit_email) 
                             VALUES (@id, @nama, @alamat, @notelp, @email)";

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", newId);
                        cmd.Parameters.AddWithValue("@nama", txtName.Text);
                        cmd.Parameters.AddWithValue("@alamat", txtAddress.Text);
                        // KOREKSI: Parameter menggunakan notelp
                        cmd.Parameters.AddWithValue("@notelp", txtTelp.Text);
                        cmd.Parameters.AddWithValue("@email", txtEmail.Text);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Penerbit berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPenerbitData();
                        ClearForm();
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627)
                    {
                        MessageBox.Show("ID atau Nama Penerbit sudah ada.", "Gagal Tambah", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (string.IsNullOrEmpty(selectedPenerbitId))
            {
                MessageBox.Show("Pilih penerbit yang ingin diubah dari tabel.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtAddress.Text))
            {
                MessageBox.Show("Nama dan Alamat wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // KOREKSI: Menggunakan nama kolom yang benar: penerbit_notelp
            string query = @"UPDATE penerbit SET 
                             penerbit_nama = @nama, 
                             penerbit_alamat = @alamat, 
                             penerbit_notelp = @notelp,
                             penerbit_email = @email
                             WHERE penerbit_id = @id";

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedPenerbitId);
                        cmd.Parameters.AddWithValue("@nama", txtName.Text);
                        cmd.Parameters.AddWithValue("@alamat", txtAddress.Text);
                        // KOREKSI: Parameter menggunakan notelp
                        cmd.Parameters.AddWithValue("@notelp", txtTelp.Text);
                        cmd.Parameters.AddWithValue("@email", txtEmail.Text);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Data penerbit berhasil diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPenerbitData();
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
            if (string.IsNullOrEmpty(selectedPenerbitId))
            {
                MessageBox.Show("Pilih penerbit yang ingin dihapus dari tabel.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Apakah Anda yakin ingin menghapus penerbit ini?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string query = "DELETE FROM penerbit WHERE penerbit_id = @id";

                using (SqlConnection conn = new SqlConnection(Koneksi.conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedPenerbitId);
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Penerbit berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadPenerbitData();
                            ClearForm();
                        }
                    }
                    catch (SqlException ex)
                    {
                        // Error 547: Foreign Key constraint (jika penerbit masih digunakan oleh buku)
                        if (ex.Number == 547)
                        {
                            MessageBox.Show("Gagal menghapus penerbit. Penerbit ini masih memiliki buku terdaftar dan tidak dapat dihapus.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            LoadPenerbitData(txtSearch.Text);
        }

        // ----------------------------------------------------------------
        // EVENT LAINNYA (TIDAK ADA FUNGSI KHUSUS)
        // ----------------------------------------------------------------
        private void txtName_TextChanged(object sender, EventArgs e) { }
        private void txtAddress_TextChanged(object sender, EventArgs e) { }
        private void txtTelp_TextChanged(object sender, EventArgs e) { }
        private void txtEmail_TextChanged(object sender, EventArgs e) { }
    }
}