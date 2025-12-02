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
    public partial class MasterSiswa : UserControl
    {
        // GANTI INI: Asumsikan Anda memiliki class static Koneksi dengan properti string conn
        // Jika tidak, ganti Koneksi.conn dengan string koneksi Anda.
        private const string ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\PerpustakaanDB.mdf;Integrated Security=True";

        // Menyimpan ID user yang sedang dipilih
        private string selectedUserId = string.Empty;

        public MasterSiswa()
        {
            InitializeComponent();
            this.Load += MasterSiswa_Load; // Memastikan event Load terpanggil
        }

        private void MasterSiswa_Load(object sender, EventArgs e)
        {
            // Panggil saat User Control dimuat
            LoadUserData();
            ClearForm();
        }

        // ----------------------------------------------------------------
        // FUNGSI MEMUAT DATA KE DATAGRIDVIEW (READ)
        // ----------------------------------------------------------------
        private void LoadUserData(string searchTerm = "")
        {
            // Pastikan Anda menggunakan class Koneksi Anda, atau ganti ConnectionString di atas
            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    // Seleksi semua kolom yang relevan dari tabel users dengan level 'anggota'
                    string query = "SELECT user_id, user_nama, user_alamat, user_username, user_email, user_notelp FROM users WHERE user_level = 'anggota'";

                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        // Menambahkan filter pencarian
                        query += " AND (user_nama LIKE @search OR user_username LIKE @search)";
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
                        dgvUsers.DataSource = dt;

                        // Sembunyikan kolom ID jika sudah dimuat
                        if (dgvUsers.Columns.Contains("user_id"))
                        {
                            dgvUsers.Columns["user_id"].Visible = false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal memuat data anggota: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ----------------------------------------------------------------
        // FUNGSI UTILITY & HELPER
        // ----------------------------------------------------------------

        private void ClearForm()
        {
            txtName.Clear();
            txtAddress.Clear();
            txtUsername.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtPassword.Clear();
            txtSearch.Clear();

            selectedUserId = string.Empty;

            // Aktifkan kembali input untuk INSERT baru
            txtUsername.Enabled = true;
            txtPassword.Enabled = true;

            txtName.Focus();
        }

        private string GenerateUserId()
        {
            // WARNING: Ganti ini dengan logika Generate ID yang benar (ambil ID terakhir dari DB + 1)
            // Ini adalah contoh sederhana yang *TIDAK* disarankan untuk Production, karena bisa duplikat.
            return "USR" + new Random().Next(1000, 9999).ToString();
        }

        // ----------------------------------------------------------------
        // EVENT DATAGRIDVIEW CLICK (LOAD DATA KE FORM UNTUK UPDATE/DELETE)
        // ----------------------------------------------------------------

        private void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Perhatikan: Gunakan dgvUsers_CellClick untuk deteksi yang lebih konsisten.
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUsers.Rows[e.RowIndex];

                // Pastikan kolom user_id ada (meski disembunyikan)
                selectedUserId = row.Cells["user_id"].Value.ToString();

                // Isi form dengan data yang dipilih
                txtName.Text = row.Cells["user_nama"].Value.ToString();
                txtAddress.Text = row.Cells["user_alamat"].Value.ToString();
                txtUsername.Text = row.Cells["user_username"].Value.ToString();
                txtEmail.Text = row.Cells["user_email"].Value.ToString();
                txtPhone.Text = row.Cells["user_notelp"].Value.ToString();

                // KOSONGKAN dan Nonaktifkan Password/Username untuk mencegah eksposur/perubahan tak terduga
                txtPassword.Clear();
                txtPassword.Enabled = false;
                txtUsername.Enabled = false;
            }
        }

        // ----------------------------------------------------------------
        // EVENT TOMBOL INSERT (CREATE)
        // ----------------------------------------------------------------
        private void btnInsert_Click(object sender, EventArgs e)
        {
            // Validasi input minimal
            if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtUsername.Text) ||
                string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Nama, Username, dan Password wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newId = GenerateUserId();

            string query = @"INSERT INTO users (user_id, user_nama, user_alamat, user_username, user_email, user_notelp, user_password, user_level) 
                             VALUES (@id, @nama, @alamat, @username, @email, @notelp, @password, 'anggota')";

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
                        cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                        cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@notelp", txtPhone.Text);
                        cmd.Parameters.AddWithValue("@password", txtPassword.Text); // Simpan password (mentah, tambahkan hashing di sini!)

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Anggota berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUserData();
                        ClearForm();
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627) // Error Duplicate Key
                    {
                        MessageBox.Show("Username atau ID sudah ada. Mohon periksa kembali.", "Gagal Tambah", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (string.IsNullOrEmpty(selectedUserId))
            {
                MessageBox.Show("Pilih anggota yang ingin diubah dari tabel.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtName.Text))
            {
                MessageBox.Show("Nama anggota wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Username TIDAK ikut di-update karena dinonaktifkan di CellClick
            string query = @"UPDATE users SET 
                             user_nama = @nama, 
                             user_alamat = @alamat, 
                             user_email = @email, 
                             user_notelp = @notelp
                             WHERE user_id = @id";

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedUserId);
                        cmd.Parameters.AddWithValue("@nama", txtName.Text);
                        cmd.Parameters.AddWithValue("@alamat", txtAddress.Text);
                        cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@notelp", txtPhone.Text);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Data anggota berhasil diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUserData();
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
            if (string.IsNullOrEmpty(selectedUserId))
            {
                MessageBox.Show("Pilih anggota yang ingin dihapus dari tabel.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Apakah Anda yakin ingin menghapus anggota ini?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string query = "DELETE FROM users WHERE user_id = @id";

                using (SqlConnection conn = new SqlConnection(Koneksi.conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedUserId);
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Anggota berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadUserData();
                            ClearForm();
                        }
                    }
                    catch (SqlException ex)
                    {
                        // Cek jika terjadi FK constraint error (jika anggota sudah pernah meminjam - Error 547)
                        if (ex.Number == 547)
                        {
                            MessageBox.Show("Gagal menghapus anggota. Anggota ini memiliki riwayat peminjaman buku dan tidak dapat dihapus sebelum riwayat transaksi dihapus.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            LoadUserData(txtSearch.Text);
        }

        // Event TextChanged lainnya (dibiarkan kosong)
        private void txtName_TextChanged(object sender, EventArgs e) { }
        private void txtAddress_TextChanged(object sender, EventArgs e) { }
        private void txtUsername_TextChanged(object sender, EventArgs e) { }
        private void txtEmail_TextChanged(object sender, EventArgs e) { }
        private void txtPhone_TextChanged(object sender, EventArgs e) { }
        private void txtPassword_TextChanged(object sender, EventArgs e) { }
    }
}