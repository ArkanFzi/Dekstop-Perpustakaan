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
    public partial class PengembalianBuku : UserControl
    {
        // 1. Variabel Referensi ke Dashboard Admin
        private DashboardAdmin parentDashboard;

        // 2. Variabel State (disesuaikan dengan skema)
        private string selectedPeminjamanId = string.Empty;
        private string selectedBukuId = string.Empty;
        private DateTime tglJatuhTempo;
        private int dendaPerHari = 500; // Contoh nilai denda per hari
        private const string COL_STATUS_KEMBALI = "peminjaman_status_kembali";

        // ASUMSI NAMA KOMPONEN (dipertahankan seperti yang Anda sebutkan):
        // txtNamaAnggota (untuk pencarian), lblBukuID, txtDenda, txtCatatan
        // dataGridView1 (Data Grid Utama), dtpTglKembali
        // lblJatuhTempo, lblKeterlambatan, lblDendaTotal, lblTglPinjam, lblJudulBuku

        public PengembalianBuku()
        {
            InitializeComponent();

            // ✅ Event Handler yang sudah Anda definisikan dikoneksikan
            this.Load += PengembalianBuku_Load;
            if (txtNamaAnggota != null) txtNamaAnggota.TextChanged += txtNamaAnggota_TextChanged;
            if (dtpTglKembali != null) dtpTglKembali.ValueChanged += dtpTglKembali_ValueChanged;
            if (dataGridView1 != null) dataGridView1.CellClick += dataGridView1_CellContentClick;
            if (btnCari != null) btnCari.Click += btnCari_Click;
            if (btnConfirmPengembalian != null) btnConfirmPengembalian.Click += btnConfirmPengembalian_Click;

            // Event handler lain yang mungkin hanya label/textbox sederhana:
            // if (txtCatatan != null) txtCatatan.TextChanged += txtCatatan_TextChanged;
            // if (lblJatuhTempo != null) lblJatuhTempo.Click += lblJatuhTempo_Click;
            // if (lblDendaTotal != null) lblDendaTotal.Click += lblDendaTotal_Click;
            // if (lblKeterlambatan != null) lblKeterlambatan.Click += lblKeterlambatan_Click;
            // if (lblTglPinjam != null) lblTglPinjam.Click += lblTglPinjam_Click;
        }

        // 3. Method untuk Mengatur Referensi (Dipertahankan)
        public void SetDashboardReference(DashboardAdmin parent)
        {
            this.parentDashboard = parent;
        }

        // ----------------------------------------------------------------------
        // FUNGSI UTILITY & HELPER
        // ----------------------------------------------------------------------

        private void ClearForm()
        {
            selectedPeminjamanId = string.Empty;
            selectedBukuId = string.Empty;
            tglJatuhTempo = DateTime.MinValue;

            // Bersihkan semua kontrol input dan label info
            if (txtNamaAnggota != null) txtNamaAnggota.Clear();
            if (txtCatatan != null) txtCatatan.Clear();
            if (dtpTglKembali != null) dtpTglKembali.Value = DateTime.Now.Date;

            // Bersihkan label informasi
            if (lblJudulBuku != null) lblJudulBuku.Text = "-";
            if (lblTglPinjam != null) lblTglPinjam.Text = "-";
            if (lblJatuhTempo != null) lblJatuhTempo.Text = "-";
            if (lblKeterlambatan != null) lblKeterlambatan.Text = "0 Hari";
            if (lblDendaTotal != null) lblDendaTotal.Text = "Rp 0";
            if (lblBukuID != null) lblBukuID.Text = "";
            if (txtDenda != null) txtDenda.Text = "0"; // Asumsi txtDenda adalah textbox

            LoadDataBelumKembali(); // Refresh DataGrid setelah membersihkan
        }

        // ----------------------------------------------------------------------
        // FUNGSI LOAD DATA TRANSAKSI
        // ----------------------------------------------------------------------

        public void LoadDataBelumKembali(string searchName = "")
        {
            using (SqlConnection conn = new SqlConnection(Koneksi.conn))
            {
                try
                {
                    conn.Open();
                    string query = $@"
                        SELECT 
                            P.peminjaman_id, 
                            U.user_nama AS Nama_Anggota, 
                            B.buku_judul AS Judul_Buku,
                            P.peminjaman_tgl_pinjam AS Tgl_Pinjam, 
                            P.peminjaman_tgl_kembali AS Jatuh_Tempo,
                            B.buku_id,
                            P.peminjaman_user_id
                        FROM peminjaman P
                        JOIN users U ON P.peminjaman_user_id = U.user_id 
                        JOIN peminjaman_detail PD ON P.peminjaman_id = PD.peminjaman_id
                        JOIN buku B ON PD.buku_id = B.buku_id
                        WHERE P.{COL_STATUS_KEMBALI} = 0 -- Belum dikembalikan
                    ";

                    if (!string.IsNullOrEmpty(searchName))
                    {
                        query += " AND U.user_nama LIKE @search ";
                    }

                    query += " ORDER BY P.peminjaman_tgl_kembali ASC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrEmpty(searchName))
                        {
                            cmd.Parameters.AddWithValue("@search", "%" + searchName + "%");
                        }

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dataGridView1 != null)
                        {
                            dataGridView1.DataSource = dt;
                            // Sembunyikan kolom ID
                            if (dataGridView1.Columns.Contains("peminjaman_id")) dataGridView1.Columns["peminjaman_id"].Visible = false;
                            if (dataGridView1.Columns.Contains("buku_id")) dataGridView1.Columns["buku_id"].Visible = false;
                            if (dataGridView1.Columns.Contains("peminjaman_user_id")) dataGridView1.Columns["peminjaman_user_id"].Visible = false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal memuat data peminjaman: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ----------------------------------------------------------------------
        // FUNGSI PERHITUNGAN DENDA
        // ----------------------------------------------------------------------

        private int HitungDenda(DateTime tglJatuhTempo, DateTime tglKembali, int rateDendaPerHari)
        {
            if (tglKembali.Date <= tglJatuhTempo.Date)
            {
                return 0; // Tidak ada denda jika kembali tepat waktu atau lebih cepat
            }

            TimeSpan keterlambatan = tglKembali.Date - tglJatuhTempo.Date;
            int jumlahHari = keterlambatan.Days;

            if (lblKeterlambatan != null) lblKeterlambatan.Text = jumlahHari.ToString() + " Hari";

            return jumlahHari * rateDendaPerHari;
        }

        private void UpdateDendaDisplay()
        {
            if (tglJatuhTempo == DateTime.MinValue) return;

            DateTime tglKembali = dtpTglKembali.Value.Date;

            int denda = HitungDenda(tglJatuhTempo, tglKembali, dendaPerHari);

            // Update tampilan denda
            if (lblDendaTotal != null) lblDendaTotal.Text = string.Format("Rp {0:N0}", denda);
            if (txtDenda != null) txtDenda.Text = denda.ToString(); // Menyimpan denda sebagai string di textbox
        }

        // ----------------------------------------------------------------------
        // EVENT HANDLER YANG HILANG (DILENGKAPI)
        // ----------------------------------------------------------------------

        private void PengembalianBuku_Load(object sender, EventArgs e)
        {
            ClearForm();
            LoadDataBelumKembali();
        }

        private void txtNamaAnggota_TextChanged(object sender, EventArgs e)
        {
            // Tidak perlu implementasi real-time, gunakan tombol Cari
        }

        private void dtpTglKembali_ValueChanged(object sender, EventArgs e)
        {
            // Setiap kali tanggal kembali diubah, hitung ulang denda
            UpdateDendaDisplay();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1 != null)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                if (row.Cells["peminjaman_id"].Value != null &&
                    row.Cells["buku_id"].Value != null)
                {
                    selectedPeminjamanId = row.Cells["peminjaman_id"].Value.ToString();
                    selectedBukuId = row.Cells["buku_id"].Value.ToString();

                    // Ambil data untuk ditampilkan di form
                    string namaAnggota = row.Cells["Nama_Anggota"].Value.ToString();
                    string judulBuku = row.Cells["Judul_Buku"].Value.ToString();
                    DateTime tglPinjam = Convert.ToDateTime(row.Cells["Tgl_Pinjam"].Value);
                    tglJatuhTempo = Convert.ToDateTime(row.Cells["Jatuh_Tempo"].Value);

                    // Isi kontrol
                    if (txtNamaAnggota != null) txtNamaAnggota.Text = namaAnggota;
                    if (lblJudulBuku != null) lblJudulBuku.Text = judulBuku;
                    if (lblTglPinjam != null) lblTglPinjam.Text = tglPinjam.ToShortDateString();
                    if (lblJatuhTempo != null) lblJatuhTempo.Text = tglJatuhTempo.ToShortDateString();
                    if (lblBukuID != null) lblBukuID.Text = selectedBukuId; // Tampilkan ID buku

                    // Set tanggal kembali ke hari ini
                    if (dtpTglKembali != null) dtpTglKembali.Value = DateTime.Now.Date;

                    // Hitung dan tampilkan denda
                    UpdateDendaDisplay();
                }
                else
                {
                    ClearForm();
                    MessageBox.Show("Data transaksi tidak lengkap.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            if (txtNamaAnggota != null)
            {
                LoadDataBelumKembali(txtNamaAnggota.Text);
            }
        }

        // Event Handler yang mungkin hanya Label/Textbox (dibiarkan kosong sesuai permintaan):
        private void lblJatuhTempo_Click(object sender, EventArgs e) { }
        private void txtCatatan_TextChanged(object sender, EventArgs e) { }
        private void lblDendaTotal_Click(object sender, EventArgs e) { }
        private void lblKeterlambatan_Click(object sender, EventArgs e) { }
        private void lblTglPinjam_Click(object sender, EventArgs e) { }
        // ----------------------------------------------------------------------

        // ----------------------------------------------------------------------
        // Event Handler Utama: Konfirmasi Pengembalian
        // ----------------------------------------------------------------------
        private void btnConfirmPengembalian_Click(object sender, EventArgs e)
        {
            // Ambil data dinamis dari state dan control
            string peminjamanID = selectedPeminjamanId;
            string bukuID = selectedBukuId;

            if (string.IsNullOrEmpty(peminjamanID) || string.IsNullOrEmpty(bukuID))
            {
                MessageBox.Show("Mohon pilih data peminjaman dari tabel di bawah yang akan dikembalikan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ambil denda dari hasil perhitungan/textbox
            if (!int.TryParse(txtDenda.Text, out int dendaFinal))
            {
                dendaFinal = 0;
            }

            // Ambil catatan
            string note = txtCatatan.Text;

            DialogResult result = MessageBox.Show($"Konfirmasi Pengembalian?\nDenda: Rp {dendaFinal:N0}", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                SqlConnection conn = new SqlConnection(Koneksi.conn);
                SqlTransaction trans = null;

                try
                {
                    conn.Open();
                    trans = conn.BeginTransaction();

                    // Perintah 1: UPDATE Status Peminjaman di dbo.peminjaman
                    string updatePeminjamanQuery = @"
                        UPDATE dbo.peminjaman 
                        SET 
                            peminjaman_tgl_kembali = @tglKembali, 
                            peminjaman_status_kembali = 1, -- Set True (1)
                            peminjaman_denda = @denda, 
                            peminjaman_note = @note 
                        WHERE peminjaman_id = @id AND peminjaman_status_kembali = 0"; // Pastikan hanya yang belum kembali

                    using (SqlCommand cmdPeminjaman = new SqlCommand(updatePeminjamanQuery, conn, trans))
                    {
                        cmdPeminjaman.Parameters.AddWithValue("@tglKembali", dtpTglKembali.Value.Date); // Menggunakan Tgl Kembali yang dipilih
                        cmdPeminjaman.Parameters.AddWithValue("@denda", dendaFinal);
                        cmdPeminjaman.Parameters.AddWithValue("@note", string.IsNullOrEmpty(note) ? (object)DBNull.Value : note);
                        cmdPeminjaman.Parameters.AddWithValue("@id", peminjamanID);

                        int rowsAffected = cmdPeminjaman.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            throw new Exception("Transaksi sudah dikembalikan atau ID tidak ditemukan.");
                        }
                    }

                    // Perintah 2: UPDATE Stok Buku di dbo.buku (stok bertambah 1)
                    string updateStokQuery = @"
                        UPDATE dbo.buku 
                        SET buku_stok = buku_stok + 1 
                        WHERE buku_id = @bukuID";

                    using (SqlCommand cmdStok = new SqlCommand(updateStokQuery, conn, trans))
                    {
                        cmdStok.Parameters.AddWithValue("@bukuID", bukuID);
                        cmdStok.ExecuteNonQuery();
                    }

                    trans.Commit();

                    // --------------------------------------------------------
                    // 🚀 PENTING: Panggil Refresh Peminjaman di UserControl PeminjamanBuku
                    if (parentDashboard != null)
                    {
                        parentDashboard.RefreshPeminjamanUC();
                    }
                    // --------------------------------------------------------

                    MessageBox.Show("Pengembalian berhasil dikonfirmasi. Stok buku bertambah 1.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearForm(); // Membersihkan form dan me-refresh dgv Pengembalian
                }
                catch (Exception ex)
                {
                    trans?.Rollback();
                    MessageBox.Show("Terjadi Error pada transaksi: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (conn.State == ConnectionState.Open) conn.Close();
                }
            }
        }
    }
}