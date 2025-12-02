using System;
using System.Data;
using System.Data.SqlClient; // Wajib untuk koneksi SQL Server
using System.Windows.Forms;

namespace Perpustakaan_Aksata_Baru_2
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            // Tidak ada logika yang dibutuhkan di sini
        }

        // ----------------------------------------------------------------
        // EVENT UNTUK TOMBOL REGISTER (Asumsi nama tombol: btnRegister)
        // ----------------------------------------------------------------

          

        // ----------------------------------------------------------------
        // METHOD UNTUK MENGHASILKAN USER ID BARU (USR0001, USR0002, ...)
        // ----------------------------------------------------------------
        private string GenerateUserId()
        {
            string newId = null;
            // Ambil ID terbesar saat ini
            string query = "SELECT TOP 1 user_id FROM users ORDER BY user_id DESC";

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        string lastId = result.ToString(); // Contoh: USR0003
                        // Asumsi format selalu 'USR' diikuti 4 digit
                        int number = int.Parse(lastId.Substring(3));
                        number++;
                        newId = "USR" + number.ToString("D4"); // Format kembali jadi USR0004
                    }
                    else
                    {
                        // Jika tabel users kosong
                        newId = "USR0001";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal mengambil ID terakhir: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
            }
            return newId;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Login formLogin = new Login();

            // 2. Tampilkan Form Login
            formLogin.Show();

            // 3. Opsional: Sembunyikan form Login saat Register dibuka (asumsi ini ada di FormLogin.cs)
            this.Hide();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRegister_Click_1(object sender, EventArgs e)
        {
            // 1. Ambil data dari TextBox
            // Asumsi nama TextBox sesuai dengan input form register:
            string nama = txtNama.Text.Trim();
            string username = txtUsername.Text.Trim();
            string alamat = txtAlamat.Text.Trim();
            string email = txtEmail.Text.Trim();
            string notelp = txtTelp.Text.Trim();
            string password = txtPass.Text;

            // 2. Validasi input
            if (string.IsNullOrEmpty(nama) || string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(notelp) ||
                string.IsNullOrEmpty(alamat) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Semua kolom wajib diisi untuk mendaftar.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Generate ID User Baru
            string newUserId = GenerateUserId();
            if (newUserId == null)
            {
                MessageBox.Show("Gagal membuat User ID baru. Pendaftaran dibatalkan.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 4. Query INSERT
            string query = @"
                INSERT INTO users (user_id, user_nama, user_alamat, user_username, user_email, user_notelp, user_password, user_level) 
                VALUES (@id, @nama, @alamat, @username, @email, @notelp, @password, 'anggota')";
            // Level otomatis diset sebagai 'anggota'

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Mencegah SQL Injection menggunakan parameter
                        cmd.Parameters.AddWithValue("@id", newUserId);
                        cmd.Parameters.AddWithValue("@nama", nama);
                        cmd.Parameters.AddWithValue("@alamat", alamat);
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@notelp", notelp);
                        cmd.Parameters.AddWithValue("@password", password);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Pendaftaran Berhasil! Silakan Login dengan Username: " + username, "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Setelah berhasil, arahkan kembali ke Form Login
                        Login loginForm = new Login(); // Pastikan FormLogin ada di namespace ini
                        loginForm.Show();
                        this.Close(); // Tutup form Register

                    }
                }
                catch (SqlException ex)
                {
                    // Menangani error Duplicate Key (jika username/user_id sudah ada)
                    if (ex.Number == 2627)
                    {
                        MessageBox.Show("Username sudah digunakan. Mohon gunakan username lain.", "Gagal Register", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("Terjadi error database: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Terjadi kesalahan tak terduga: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

        // Opsional: Jika ada tombol kembali ke Login

    }
