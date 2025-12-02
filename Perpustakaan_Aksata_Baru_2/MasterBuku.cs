using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Perpustakaan_Aksata_Baru_2
{
    public partial class MasterBuku : UserControl
    {
        // GANTIKAN DENGAN KODE KONEKSI ANDA (ASUMSI SAMA DENGAN MASTER ANGGOTA)
        // Pastikan Koneksi.conn didefinisikan di class lain.
        // private const string ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\PerpustakaanDB.mdf;Integrated Security=True"; 

        private string selectedBukuId = string.Empty;

        public MasterBuku()
        {
            InitializeComponent();
            this.Load += MasterBuku_Load;
        }

        private void MasterBuku_Load(object sender, EventArgs e)
        {
            LoadComboBoxData();
            LoadBukuData();
            ClearForm();
        }

        // ----------------------------------------------------------------
        // FUNGSI MEMUAT DATA COMBOBOX
        // ----------------------------------------------------------------
        private void LoadComboBoxData()
        {
            PopulateComboBox(cmbPenulis, "penulis", "penulis_id", "penulis_nama");
            PopulateComboBox(cmbKategori, "kategori", "kategori_id", "kategori_nama");
            PopulateComboBox(cmbPenerbit, "penerbit", "penerbit_id", "penerbit_nama");
            PopulateComboBox(cmbRak, "rak", "rak_id", "rak_nama");
        }

        private void PopulateComboBox(ComboBox cmb, string tableName, string valueMember, string displayMember)
        {
            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    string query = $"SELECT {valueMember}, {displayMember} FROM {tableName}";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmb.DataSource = dt;
                    cmb.ValueMember = valueMember;
                    cmb.DisplayMember = displayMember;
                    cmb.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Gagal memuat data {tableName}: {ex.Message}. Pastikan Koneksi.conn benar dan tabel ada.", "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ----------------------------------------------------------------
        // FUNGSI MEMUAT DATA KE DATAGRIDVIEW (READ)
        // ----------------------------------------------------------------
        private void LoadBukuData(string searchTerm = "")
        {
            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            b.buku_id, b.buku_judul, b.buku_isbn, b.buku_thnterbit, b.buku_stok,
                            p.penulis_nama, k.kategori_nama, pb.penerbit_nama, r.rak_nama,
                            b.buku_penulis_id, b.buku_kategori_id, b.buku_penerbit_id, b.buku_rak_id
                        FROM buku b
                        JOIN penulis p ON b.buku_penulis_id = p.penulis_id
                        JOIN kategori k ON b.buku_kategori_id = k.kategori_id
                        JOIN penerbit pb ON b.buku_penerbit_id = pb.penerbit_id
                        JOIN rak r ON b.buku_rak_id = r.rak_id";

                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        query += " WHERE b.buku_judul LIKE @search OR b.buku_isbn LIKE @search";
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
                        dgvBuku.DataSource = dt;

                        // Sembunyikan kolom ID dan FKs
                        if (dgvBuku.Columns.Contains("buku_id")) dgvBuku.Columns["buku_id"].Visible = false;
                        if (dgvBuku.Columns.Contains("buku_penulis_id")) dgvBuku.Columns["buku_penulis_id"].Visible = false;
                        if (dgvBuku.Columns.Contains("buku_kategori_id")) dgvBuku.Columns["buku_kategori_id"].Visible = false;
                        if (dgvBuku.Columns.Contains("buku_penerbit_id")) dgvBuku.Columns["buku_penerbit_id"].Visible = false;
                        if (dgvBuku.Columns.Contains("buku_rak_id")) dgvBuku.Columns["buku_rak_id"].Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal memuat data buku: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ----------------------------------------------------------------
        // FUNGSI UTILITY & HELPER
        // ----------------------------------------------------------------

        private void ClearForm()
        {
            txtJudul.Clear();
            txtISBN.Clear();
            txtTahunTerbit.Clear();
            numStok.Value = 0; // KARENA NUMERICUPDOWN

            cmbPenulis.SelectedIndex = -1;
            cmbKategori.SelectedIndex = -1;
            cmbPenerbit.SelectedIndex = -1;
            cmbRak.SelectedIndex = -1;
            txtSearch.Clear();

            selectedBukuId = string.Empty;
            txtISBN.Enabled = true;

            txtJudul.Focus();
        }

        private string GenerateBukuId()
        {
            return "BOK" + DateTime.Now.Ticks.ToString().Substring(10, 5);
        }

        // ----------------------------------------------------------------
        // EVENT DATAGRIDVIEW CLICK 
        // ----------------------------------------------------------------

        private void dgvBuku_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBuku.Rows[e.RowIndex];

                selectedBukuId = row.Cells["buku_id"].Value.ToString();

                txtJudul.Text = row.Cells["buku_judul"].Value.ToString();
                txtISBN.Text = row.Cells["buku_isbn"].Value.ToString();
                txtTahunTerbit.Text = row.Cells["buku_thnterbit"].Value.ToString();

                // KARENA NUMERICUPDOWN
                if (row.Cells["buku_stok"].Value != DBNull.Value)
                {
                    numStok.Value = Convert.ToInt32(row.Cells["buku_stok"].Value);
                }

                cmbPenulis.SelectedValue = row.Cells["buku_penulis_id"].Value;
                cmbKategori.SelectedValue = row.Cells["buku_kategori_id"].Value;
                cmbPenerbit.SelectedValue = row.Cells["buku_penerbit_id"].Value;
                cmbRak.SelectedValue = row.Cells["buku_rak_id"].Value;

                txtISBN.Enabled = false;
            }
        }

        // ----------------------------------------------------------------
        // EVENT TOMBOL INSERT (CREATE)
        // ----------------------------------------------------------------
        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtJudul.Text) || string.IsNullOrEmpty(txtISBN.Text) ||
                cmbPenulis.SelectedIndex == -1 || cmbKategori.SelectedIndex == -1)
            {
                MessageBox.Show("Judul, ISBN, Penulis, dan Kategori wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newId = GenerateBukuId();

            string query = @"INSERT INTO buku (buku_id, buku_judul, buku_isbn, buku_thnterbit, buku_stok, buku_penulis_id, buku_kategori_id, buku_penerbit_id, buku_rak_id) 
                             VALUES (@id, @judul, @isbn, @thnterbit, @stok, @penulis, @kategori, @penerbit, @rak)";

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", newId);
                        cmd.Parameters.AddWithValue("@judul", txtJudul.Text);
                        cmd.Parameters.AddWithValue("@isbn", txtISBN.Text);
                        cmd.Parameters.AddWithValue("@thnterbit", txtTahunTerbit.Text);

                        // PERBAIKAN: Menggunakan numStok.Value
                        cmd.Parameters.AddWithValue("@stok", numStok.Value);

                        cmd.Parameters.AddWithValue("@penulis", cmbPenulis.SelectedValue.ToString());
                        cmd.Parameters.AddWithValue("@kategori", cmbKategori.SelectedValue.ToString());
                        cmd.Parameters.AddWithValue("@penerbit", cmbPenerbit.SelectedValue.ToString());
                        cmd.Parameters.AddWithValue("@rak", cmbRak.SelectedValue.ToString());

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Buku berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBukuData();
                        ClearForm();
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627)
                    {
                        MessageBox.Show("ISBN atau ID sudah ada.", "Gagal Tambah", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (string.IsNullOrEmpty(selectedBukuId))
            {
                MessageBox.Show("Pilih buku yang ingin diubah dari tabel.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtJudul.Text) || cmbPenulis.SelectedIndex == -1)
            {
                MessageBox.Show("Judul dan Penulis wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"UPDATE buku SET 
                             buku_judul = @judul, 
                             buku_thnterbit = @thnterbit, 
                             buku_stok = @stok,
                             buku_penulis_id = @penulis, 
                             buku_kategori_id = @kategori, 
                             buku_penerbit_id = @penerbit,
                             buku_rak_id = @rak
                             WHERE buku_id = @id";

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedBukuId);
                        cmd.Parameters.AddWithValue("@judul", txtJudul.Text);
                        cmd.Parameters.AddWithValue("@thnterbit", txtTahunTerbit.Text);

                        // PERBAIKAN: Menggunakan numStok.Value
                        cmd.Parameters.AddWithValue("@stok", numStok.Value);

                        cmd.Parameters.AddWithValue("@penulis", cmbPenulis.SelectedValue.ToString());
                        cmd.Parameters.AddWithValue("@kategori", cmbKategori.SelectedValue.ToString());
                        cmd.Parameters.AddWithValue("@penerbit", cmbPenerbit.SelectedValue.ToString());
                        cmd.Parameters.AddWithValue("@rak", cmbRak.SelectedValue.ToString());

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Data buku berhasil diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBukuData();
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
            if (string.IsNullOrEmpty(selectedBukuId))
            {
                MessageBox.Show("Pilih buku yang ingin dihapus dari tabel.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Apakah Anda yakin ingin menghapus buku ini?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string query = "DELETE FROM buku WHERE buku_id = @id";

                using (SqlConnection conn = new SqlConnection(Koneksi.conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedBukuId);
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Buku berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadBukuData();
                            ClearForm();
                        }
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 547)
                        {
                            MessageBox.Show("Gagal menghapus buku. Buku ini memiliki riwayat transaksi peminjaman dan tidak dapat dihapus.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            LoadBukuData(txtSearch.Text);
        }

        // ----------------------------------------------------------------
        // EVENT LAINNYA
        // ----------------------------------------------------------------
        private void txtJudul_TextChanged(object sender, EventArgs e) { }
        private void txtISBN_TextChanged(object sender, EventArgs e) { }
        private void txtTahunTerbit_TextChanged(object sender, EventArgs e) { }
        private void numStok_ValueChanged(object sender, EventArgs e) { }
        private void cmbPenulis_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cmbKategori_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cmbPenerbit_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cmbRak_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}