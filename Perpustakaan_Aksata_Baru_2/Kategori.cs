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
    // Nama class disesuaikan menjadi Kategori
    public partial class Kategori : UserControl
    {
        // Variabel untuk menyimpan ID kategori yang sedang dipilih
        private string selectedKategoriId = string.Empty;

        public Kategori()
        {
            InitializeComponent();
            // Menambahkan event handler Load di konstruktor jika tidak otomatis
            this.Load += Kategori_Load;
        }

        // ----------------------------------------------------------------
        // FUNGSI MEMUAT DATA KE DATAGRIDVIEW (READ)
        // ----------------------------------------------------------------
        private void LoadKategoriData(string searchTerm = "")
        {
            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT kategori_id, kategori_nama FROM kategori";

                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        query += " WHERE kategori_nama LIKE @search";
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
                        dgvKategori.DataSource = dt;

                        // Sembunyikan kolom ID
                        if (dgvKategori.Columns.Contains("kategori_id"))
                        {
                            dgvKategori.Columns["kategori_id"].Visible = false;
                        }

                        dgvKategori.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal memuat data kategori: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ----------------------------------------------------------------
        // FUNGSI UTILITY & HELPER
        // ----------------------------------------------------------------

        private void ClearForm()
        {
            txtNamaKategori.Clear();
            txtSearch.Clear();
            selectedKategoriId = string.Empty;
            txtNamaKategori.Focus();
        }

        private string GenerateKategoriId()
        {
            // WARNING: Ganti ini dengan logika Generate ID yang benar (query ke DB untuk ID terakhir)
            return "KTG" + DateTime.Now.Ticks.ToString().Substring(10, 5);
        }

        // ----------------------------------------------------------------
        // EVENT HANDLER DARI STRUKTUR ANDA
        // ----------------------------------------------------------------

        private void Kategori_Load(object sender, EventArgs e)
        {
            LoadKategoriData();
            ClearForm();
        }

        // Diasumsikan ini adalah event handler untuk txtSearch
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Asumsi txtSearch memiliki event handler ini
            // Ganti txtSearch.Text dengan textBox1.Text jika Anda benar-benar menggunakan nama textBox1
            LoadKategoriData(txtSearch.Text);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // Tidak perlu ada kode di sini, biasanya untuk custom drawing
        }


        // ----------------------------------------------------------------
        // EVENT DATAGRIDVIEW CLICK (LOAD DATA KE FORM UNTUK UPDATE/DELETE)
        // Anda perlu membuat event ini secara manual di designer
        // ----------------------------------------------------------------
        private void dgvKategori_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKategori.Rows[e.RowIndex];

                selectedKategoriId = row.Cells["kategori_id"].Value.ToString();

                txtNamaKategori.Text = row.Cells["kategori_nama"].Value.ToString();
            }
        }

        // ----------------------------------------------------------------
        // EVENT TOMBOL INSERT (CREATE)
        // ----------------------------------------------------------------
        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNamaKategori.Text))
            {
                MessageBox.Show("Nama kategori wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newId = GenerateKategoriId();

            string query = @"INSERT INTO kategori (kategori_id, kategori_nama) 
                             VALUES (@id, @nama)";

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", newId);
                        cmd.Parameters.AddWithValue("@nama", txtNamaKategori.Text);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Kategori berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadKategoriData();
                        ClearForm();
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627)
                    {
                        MessageBox.Show("ID atau Nama kategori sudah ada.", "Gagal Tambah", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (string.IsNullOrEmpty(selectedKategoriId))
            {
                MessageBox.Show("Pilih kategori yang ingin diubah dari tabel.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtNamaKategori.Text))
            {
                MessageBox.Show("Nama kategori wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"UPDATE kategori SET 
                             kategori_nama = @nama
                             WHERE kategori_id = @id";

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedKategoriId);
                        cmd.Parameters.AddWithValue("@nama", txtNamaKategori.Text);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Data kategori berhasil diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadKategoriData();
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
            if (string.IsNullOrEmpty(selectedKategoriId))
            {
                MessageBox.Show("Pilih kategori yang ingin dihapus dari tabel.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Apakah Anda yakin ingin menghapus kategori ini?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string query = "DELETE FROM kategori WHERE kategori_id = @id";

                using (SqlConnection conn = new SqlConnection(Koneksi.conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedKategoriId);
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Kategori berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadKategoriData();
                            ClearForm();
                        }
                    }
                    catch (SqlException ex)
                    {
                        // Error 547: Foreign Key constraint (jika kategori masih digunakan oleh buku)
                        if (ex.Number == 547)
                        {
                            MessageBox.Show("Gagal menghapus kategori. Kategori ini masih memiliki buku terdaftar dan tidak dapat dihapus.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show("Gagal menghapus data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        // Event handler yang tidak digunakan tapi ada di struktur Anda
        private void txtNamaKategori_TextChanged(object sender, EventArgs e) { }
    }
}