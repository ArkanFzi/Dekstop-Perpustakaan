using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Security.Cryptography; // Opsional: Untuk hashing password
using System.Text; // Untuk encoding

namespace Perpustakaan_Aksata_Baru_2
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Event ini dijalankan saat form dimuat
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            // Event ini dijalankan saat panel2 digambar
        }

        // ----------------------------------------------------------------
        // HELPER METHOD: MENGAMBIL USER ID
        // ----------------------------------------------------------------

        /// <summary>
        /// Mengambil user_id dari database berdasarkan username yang diberikan.
        /// </summary>
        /// <param name="username">Username yang dicari.</param>
        /// <returns>user_id (string) jika ditemukan, atau null jika tidak ditemukan atau terjadi error.</returns>
        private string GetUserIdByUsername(string username)
        {
            string userId = null;
            string query = "SELECT user_id FROM users WHERE user_username = @username";

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            userId = result.ToString();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saat mengambil User ID: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return userId;
        }

        // ----------------------------------------------------------------
        // METHOD LOGIN UTAMA (Dipanggil oleh btnLogin_Click)
        // ---------------------------------------------------------------
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Register formRegister = new Register();
            formRegister.Show();
            this.Hide();
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            string userId = null; // Deklarasi untuk menyimpan user ID

            // Cek apakah kolom kosong
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Username dan Password tidak boleh kosong.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Query untuk mencari user dengan username dan password yang cocok
            string query = "SELECT user_nama, user_level FROM users WHERE user_username = @username AND user_password = @password";

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Mencegah SQL Injection dengan menggunakan parameter
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            // Login Berhasil
                            string userLevel = reader["user_level"].ToString().ToLower();
                            Model.name = reader["user_nama"].ToString();

                            // Ambil User ID menggunakan username (Perlu koneksi kedua atau ExecuteScalar terpisah)
                            // Catatan: Karena SqlDataReader sedang aktif, kita harus menutupnya dulu
                            reader.Close();
                            userId = GetUserIdByUsername(username);

                            if (userId == null)
                            {
                                MessageBox.Show("Gagal mengambil ID pengguna. Hubungi Administrator.", "Error Internal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            MessageBox.Show($"Selamat datang, {Model.name}! Login sebagai {userLevel}.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // 2. Tentukan halaman tujuan berdasarkan Level
                            if (userLevel == "admin")
                            {
                                DashboardAdmin dashboard = new DashboardAdmin(userId); // Asumsi Admin juga butuh ID
                                dashboard.Show();
                            }
                            else if (userLevel == "anggota")
                            {
                                // JIKA LEVEL ANGGOTA, TERUSKAN userId KE KONSTRUKTOR
                                DashboardSiswa dashboard = new DashboardSiswa(userId); // <<< USER ID DITERUSKAN
                                dashboard.Show();
                            }
                            else
                            {
                                MessageBox.Show("Level pengguna tidak dikenali. Hubungi Administrator.", "Error Level", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }

                            this.Hide(); // Sembunyikan form Login
                        }
                        else
                        {
                            // Login Gagal
                            reader.Close();
                            MessageBox.Show("Username atau Password salah.", "Gagal Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtPassword.Clear();
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Menangani error koneksi atau error database lainnya
                    MessageBox.Show("Terjadi error koneksi database: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}