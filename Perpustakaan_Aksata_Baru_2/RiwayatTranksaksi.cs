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
    public partial class RiwayatTranksaksi : UserControl
    {
        // ================================================================
        // 1. VARIABEL STATE & KONSTRUKTOR
        // ================================================================

        private string loggedInUserId = string.Empty;
        // Asumsi: Tarif denda harian (hanya dipakai untuk peminjaman aktif/terlambat)
        private const decimal DENDA_PER_HARI = 1000m;

        // Asumsi nama label denda Anda: lblTotalDenda
        // Jika nama label denda Anda berbeda (misal lblTotalDendaPotensial), ganti di semua tempat.
        private const string LABEL_TOTAL_DENDA_NAME = "lblTotalDenda";

        public RiwayatTranksaksi()
        {
            InitializeComponent();
            this.Load += RiwayatTranksaksi_Load;
            InitializeFilter();
        }

        // ⭐ METHOD PERBAIKAN 1: Menerima ID dan Memuat Data
        public void SetUserIdAndLoadData(string userId)
        {
            this.loggedInUserId = userId;
            LoadRiwayatTransaksi();
        }

        private void RiwayatTranksaksi_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(loggedInUserId))
            {
                LoadRiwayatTransaksi();
            }
        }

        private void InitializeFilter()
        {
            if (cbFilterStatus != null)
            {
                cbFilterStatus.Items.Clear();
                cbFilterStatus.Items.Add("Semua Transaksi");
                cbFilterStatus.Items.Add("Aktif/Terlambat (Belum Kembali)");
                cbFilterStatus.Items.Add("Selesai (Sudah Kembali)");
                cbFilterStatus.SelectedIndex = 0;
            }
        }

        // ================================================================
        // 2. LOGIKA UTAMA: MEMUAT RIWAYAT
        // ================================================================

        // ⭐ METHOD PERBAIKAN 2: Memuat Ulang Riwayat Transaksi
        public void LoadRiwayatTransaksi()
        {
            if (string.IsNullOrEmpty(loggedInUserId))
            {
                if (dgvRiwayat != null) dgvRiwayat.DataSource = null;
                UpdateTotalDenda(0);
                return;
            }

            string filterCondition = GetFilterCondition();

            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                DataTable dt = new DataTable();
                try
                {
                    conn.Open();

                    string query = $@"
                        SELECT
                            P.peminjaman_id,
                            B.buku_judul AS 'Judul Buku',
                            P.peminjaman_tgl_pinjam AS 'Tgl Pinjam',
                            P.peminjaman_tgl_kembali AS 'Jatuh Tempo',
                            
                            -- ⭐ Denda yang sudah dicatat/dikenakan (dari kolom yang ada)
                            ISNULL(P.peminjaman_denda, 0) AS DendaTercatat,
                            
                            -- Menghitung HariTerlambat HANYA untuk yang masih aktif (untuk denda potensial)
                            CASE
                                WHEN P.peminjaman_status_kembali = 0 AND P.peminjaman_tgl_kembali < GETDATE()
                                THEN DATEDIFF(day, P.peminjaman_tgl_kembali, GETDATE())
                                ELSE 0 
                            END AS HariTerlambatPotensial, 
                            
                            -- Status Peminjaman Tampilan
                            CASE
                                WHEN P.peminjaman_status_kembali = 1 THEN 'SUDAH KEMBALI'
                                WHEN P.peminjaman_status_kembali = 0 AND P.peminjaman_tgl_kembali < GETDATE() THEN 'TERLAMBAT'
                                ELSE 'AKTIF'
                            END AS 'Status Peminjaman'
                            
                        FROM peminjaman P
                        JOIN peminjaman_detail PD ON P.peminjaman_id = PD.peminjaman_id
                        JOIN buku B ON PD.buku_id = B.buku_id
                        WHERE P.peminjaman_user_id = @userId {filterCondition}
                        ORDER BY P.peminjaman_tgl_pinjam DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", loggedInUserId);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);

                        if (dgvRiwayat != null)
                        {
                            dgvRiwayat.DataSource = dt;

                            // Sembunyikan kolom ID dan perhitungan internal
                            if (dgvRiwayat.Columns.Contains("peminjaman_id")) dgvRiwayat.Columns["peminjaman_id"].Visible = false;
                            if (dgvRiwayat.Columns.Contains("HariTerlambatPotensial")) dgvRiwayat.Columns["HariTerlambatPotensial"].Visible = false;
                            if (dgvRiwayat.Columns.Contains("DendaTercatat")) dgvRiwayat.Columns["DendaTercatat"].Visible = false;

                            dgvRiwayat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                            HighlightRiwayat();
                        }

                        // Hitung dan tampilkan total denda
                        CalculateTotalDenda(dt);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal memuat riwayat transaksi: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    UpdateTotalDenda(0);
                }
            }
        }

        // ================================================================
        // 3. FUNGSI UTILITY & HANDLER
        // ================================================================

        private string GetFilterCondition()
        {
            if (cbFilterStatus == null || cbFilterStatus.SelectedIndex == 0)
            {
                return ""; // Semua Transaksi
            }
            else if (cbFilterStatus.SelectedIndex == 1)
            {
                return "AND P.peminjaman_status_kembali = 0"; // Aktif/Terlambat
            }
            else if (cbFilterStatus.SelectedIndex == 2)
            {
                return "AND P.peminjaman_status_kembali = 1"; // Selesai
            }
            return "";
        }

        private void CalculateTotalDenda(DataTable dt)
        {
            decimal totalDenda = 0m;

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    // Ambil denda dari kolom DendaTercatat (untuk yang sudah selesai)
                    decimal dendaTercatat = 0m;
                    if (row["DendaTercatat"] != DBNull.Value)
                    {
                        dendaTercatat = Convert.ToDecimal(row["DendaTercatat"]);
                    }

                    // Ambil denda potensial (untuk yang masih aktif/terlambat)
                    int hariTerlambatPotensial = 0;
                    if (row["HariTerlambatPotensial"] != DBNull.Value)
                    {
                        hariTerlambatPotensial = Convert.ToInt32(row["HariTerlambatPotensial"]);
                    }

                    // Logika: Denda adalah denda yang tercatat (jika sudah selesai)
                    // ATAU denda potensial (jika masih aktif dan terlambat)
                    if (hariTerlambatPotensial > 0)
                    {
                        // Denda potensial = Hari terlambat * Tarif
                        totalDenda += hariTerlambatPotensial * DENDA_PER_HARI;
                    }
                    else if (dendaTercatat > 0)
                    {
                        // Denda final yang sudah dibayar/dicatat
                        totalDenda += dendaTercatat;
                    }
                }
            }
            UpdateTotalDenda(totalDenda);
        }

        private void UpdateTotalDenda(decimal totalDenda)
        {
            // Asumsi nama label denda Anda: lblTotalDenda
            Control[] controls = this.Controls.Find(LABEL_TOTAL_DENDA_NAME, true);
            if (controls.Length > 0 && controls[0] is Label lblTotalDenda)
            {
                lblTotalDenda.Text = string.Format(
                    CultureInfo.GetCultureInfo("id-ID"), "Rp {0:N0}", totalDenda);
            }
        }

        private void HighlightRiwayat()
        {
            if (dgvRiwayat == null || dgvRiwayat.Rows.Count == 0) return;

            foreach (DataGridViewRow row in dgvRiwayat.Rows)
            {
                if (row.Cells["Status Peminjaman"].Value != null)
                {
                    string status = row.Cells["Status Peminjaman"].Value.ToString();
                    if (status == "TERLAMBAT")
                    {
                        row.DefaultCellStyle.BackColor = Color.LightCoral;
                        row.DefaultCellStyle.ForeColor = Color.DarkRed;
                    }
                    else if (status == "SUDAH KEMBALI")
                    {
                        row.DefaultCellStyle.BackColor = Color.LightGreen;
                        row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                    }
                    else
                    {
                        row.DefaultCellStyle.BackColor = Color.White;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                    }
                }
            }
        }

        // ================================================================
        // 4. EVENT HANDLER
        // ================================================================

        private void cbFilterStatus_SelectedIndexChanged(object sender, EventArgs e) { }

        private void btnTerapkanFilter_Click(object sender, EventArgs e)
        {
            LoadRiwayatTransaksi();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (cbFilterStatus != null) cbFilterStatus.SelectedIndex = 0;
            LoadRiwayatTransaksi();
        }

        private void lblTotalDendaPotensial_Click(object sender, EventArgs e) { }

        private void dgvRiwayat_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}