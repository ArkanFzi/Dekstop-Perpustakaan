using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Perpustakaan_Aksata_Baru_2
{
    public partial class StatistikSiswa : UserControl
    {
        // ================================================================
        // 1. VARIABEL STATE & KONSTRUKTOR
        // ================================================================

        private string loggedInUserId = string.Empty;

        public StatistikSiswa()
        {
            InitializeComponent();
        }

        public void SetUserIdAndLoadData(string userId)
        {
            this.loggedInUserId = userId;
            LoadStatistik();
        }

        // ================================================================
        // 2. LOGIKA UTAMA: MEMUAT STATISTIK
        // ================================================================

        private void LoadStatistik()
        {
            if (string.IsNullOrEmpty(loggedInUserId))
            {
                // Reset label jika ID kosong
                UpdateLabel(lblTotalPinjam, "0");
                UpdateLabel(lblStatusDenda, "N/A");
                UpdateLabel(lblTglBergabung, "N/A");
                return;
            }

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();

                    // --- 1. Total Buku Yang Pernah Dipinjam (Aktif + Selesai) ---
                    int totalPinjam = GetScalarValue(conn, @"
                        SELECT COUNT(PD.peminjaman_detail_id) 
                        FROM peminjaman P 
                        JOIN peminjaman_detail PD ON P.peminjaman_id = PD.peminjaman_id
                        WHERE P.peminjaman_user_id = @userId",
                        "@userId", loggedInUserId);
                    UpdateLabel(lblTotalPinjam, totalPinjam.ToString());

                    // --- 2. Status Denda (Perhitungan Denda Potensial) ---
                    // Cek apakah ada buku yang JATUH TEMPO dan BELUM kembali
                    int totalTerlambat = GetScalarValue(conn, @"
                        SELECT COUNT(peminjaman_id) 
                        FROM peminjaman 
                        WHERE peminjaman_user_id = @userId 
                        AND peminjaman_status_kembali = 0 
                        AND peminjaman_tgl_kembali < GETDATE()",
                        "@userId", loggedInUserId);

                    if (totalTerlambat > 0)
                    {
                        // ⭐ Panggil dengan ukuran font 9f ⭐
                        UpdateLabel(lblStatusDenda, $"MEMILIKI DENDA ({totalTerlambat} buku terlambat)", Color.Red, 9f);
                    }
                    else
                    {
                        // ⭐ Panggil dengan ukuran font 9f ⭐
                        UpdateLabel(lblStatusDenda, "TIDAK ADA DENDA AKTIF", Color.Green, 7f);
                    }

                    // --- 3. Tanggal Bergabung ---
                    // Karena kolom tidak ada di dbo.users, kita tampilkan status saja.
                    // ⭐ Panggil dengan ukuran font 9f ⭐
                    UpdateLabel(lblTglBergabung, "Data tidak tersedia", null, 9f);

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal memuat statistik: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ================================================================
        // 3. FUNGSI HELPER
        // ================================================================

        private int GetScalarValue(SqlConnection conn, string query, string paramName, string paramValue)
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue(paramName, paramValue);
                object result = cmd.ExecuteScalar();
                return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
            }
        }

        // Helper untuk update label (termasuk ukuran font opsional)
        private void UpdateLabel(Label labelControl, string text, Color? color = null, float? fontSize = null)
        {
            if (labelControl != null)
            {
                labelControl.Text = text;

                if (color.HasValue)
                {
                    labelControl.ForeColor = color.Value;
                }
                else
                {
                    labelControl.ForeColor = SystemColors.ControlText;
                }

                // Mengubah ukuran font secara programatis
                if (fontSize.HasValue)
                {
                    labelControl.Font = new Font(labelControl.Font.FontFamily, fontSize.Value, labelControl.Font.Style);
                }
                else
                {
                    // Pastikan font dikembalikan ke ukuran default jika tidak ditentukan (misal 12pt)
                    // Jika Anda ingin font default yang berbeda, ganti nilai 12f ini.
                    labelControl.Font = new Font(labelControl.Font.FontFamily, 12f, labelControl.Font.Style);
                }
            }
        }

        // ================================================================
        // 4. EVENT HANDLER (Dibiarkan kosong)
        // ================================================================

        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void lblTotalPinjam_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void lblStatusDenda_Click(object sender, EventArgs e) { }
        private void lblTglBergabung_Click(object sender, EventArgs e) { }
    }
}