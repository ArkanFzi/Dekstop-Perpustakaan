namespace Perpustakaan_Aksata_Baru_2
{
    partial class PeminjamanAktif
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvPinjamAktif = new System.Windows.Forms.DataGridView();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panelPeringatan = new System.Windows.Forms.Panel();
            this.lblTotalDendaPotensial = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblPinjamTerlambat = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTotalAktif = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblEditIdPeminjaman = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btnConfirmChange = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.cbBukuBaru = new System.Windows.Forms.ComboBox();
            this.lblBukuLama = new System.Windows.Forms.Label();
            this.lblTanggalJatuhTempo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPinjamAktif)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvPinjamAktif
            // 
            this.dgvPinjamAktif.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPinjamAktif.Location = new System.Drawing.Point(41, 248);
            this.dgvPinjamAktif.Name = "dgvPinjamAktif";
            this.dgvPinjamAktif.RowHeadersWidth = 51;
            this.dgvPinjamAktif.RowTemplate.Height = 24;
            this.dgvPinjamAktif.Size = new System.Drawing.Size(463, 151);
            this.dgvPinjamAktif.TabIndex = 0;
            this.dgvPinjamAktif.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPinjamAktif_CellContentClick);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(40, 219);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(75, 23);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkSalmon;
            this.panel1.Controls.Add(this.lblTanggalJatuhTempo);
            this.panel1.Controls.Add(this.lblBukuLama);
            this.panel1.Controls.Add(this.cbBukuBaru);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.lblEditIdPeminjaman);
            this.panel1.Controls.Add(this.panelPeringatan);
            this.panel1.Controls.Add(this.lblTotalDendaPotensial);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.lblPinjamTerlambat);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.lblTotalAktif);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Location = new System.Drawing.Point(41, 37);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(463, 174);
            this.panel1.TabIndex = 6;
            // 
            // panelPeringatan
            // 
            this.panelPeringatan.BackColor = System.Drawing.Color.Red;
            this.panelPeringatan.Location = new System.Drawing.Point(233, 17);
            this.panelPeringatan.Name = "panelPeringatan";
            this.panelPeringatan.Size = new System.Drawing.Size(217, 74);
            this.panelPeringatan.TabIndex = 14;
            // 
            // lblTotalDendaPotensial
            // 
            this.lblTotalDendaPotensial.AutoSize = true;
            this.lblTotalDendaPotensial.Location = new System.Drawing.Point(102, 75);
            this.lblTotalDendaPotensial.Name = "lblTotalDendaPotensial";
            this.lblTotalDendaPotensial.Size = new System.Drawing.Size(11, 16);
            this.lblTotalDendaPotensial.TabIndex = 13;
            this.lblTotalDendaPotensial.Text = "-";
            this.lblTotalDendaPotensial.Click += new System.EventHandler(this.lblTotalDendaPotensial_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 75);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(88, 16);
            this.label3.TabIndex = 11;
            this.label3.Text = "Total Denda :";
            // 
            // lblPinjamTerlambat
            // 
            this.lblPinjamTerlambat.AutoSize = true;
            this.lblPinjamTerlambat.Location = new System.Drawing.Point(136, 44);
            this.lblPinjamTerlambat.Name = "lblPinjamTerlambat";
            this.lblPinjamTerlambat.Size = new System.Drawing.Size(11, 16);
            this.lblPinjamTerlambat.TabIndex = 10;
            this.lblPinjamTerlambat.Text = "-";
            this.lblPinjamTerlambat.Click += new System.EventHandler(this.lblPinjamTerlambat_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 16);
            this.label1.TabIndex = 9;
            this.label1.Text = "Pinjam Terlambat : ";
            // 
            // lblTotalAktif
            // 
            this.lblTotalAktif.AutoSize = true;
            this.lblTotalAktif.Location = new System.Drawing.Point(88, 17);
            this.lblTotalAktif.Name = "lblTotalAktif";
            this.lblTotalAktif.Size = new System.Drawing.Size(11, 16);
            this.lblTotalAktif.TabIndex = 8;
            this.lblTotalAktif.Text = "-";
            this.lblTotalAktif.Click += new System.EventHandler(this.lblTotalAktif_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 17);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(72, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Total Aktif :";
            // 
            // lblEditIdPeminjaman
            // 
            this.lblEditIdPeminjaman.AutoSize = true;
            this.lblEditIdPeminjaman.Location = new System.Drawing.Point(8, 110);
            this.lblEditIdPeminjaman.Name = "lblEditIdPeminjaman";
            this.lblEditIdPeminjaman.Size = new System.Drawing.Size(104, 16);
            this.lblEditIdPeminjaman.TabIndex = 15;
            this.lblEditIdPeminjaman.Text = "ID Peminjaman :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(8, 141);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 16);
            this.label5.TabIndex = 16;
            this.label5.Text = "Judul Lama :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(230, 110);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(92, 16);
            this.label6.TabIndex = 17;
            this.label6.Text = "Jatuh Tempo :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(230, 141);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(107, 16);
            this.label7.TabIndex = 18;
            this.label7.Text = "Buku Pengganti :";
            // 
            // btnConfirmChange
            // 
            this.btnConfirmChange.Location = new System.Drawing.Point(274, 219);
            this.btnConfirmChange.Name = "btnConfirmChange";
            this.btnConfirmChange.Size = new System.Drawing.Size(114, 23);
            this.btnConfirmChange.TabIndex = 7;
            this.btnConfirmChange.Text = "Confirm Edit";
            this.btnConfirmChange.UseVisualStyleBackColor = true;
            this.btnConfirmChange.Click += new System.EventHandler(this.btnConfirmChange_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(390, 219);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(114, 23);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "Cancel Edit";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // cbBukuBaru
            // 
            this.cbBukuBaru.FormattingEnabled = true;
            this.cbBukuBaru.Location = new System.Drawing.Point(338, 139);
            this.cbBukuBaru.Name = "cbBukuBaru";
            this.cbBukuBaru.Size = new System.Drawing.Size(121, 24);
            this.cbBukuBaru.TabIndex = 19;
            this.cbBukuBaru.SelectedIndexChanged += new System.EventHandler(this.cbBukuBaru_SelectedIndexChanged);
            // 
            // lblBukuLama
            // 
            this.lblBukuLama.AutoSize = true;
            this.lblBukuLama.Location = new System.Drawing.Point(96, 142);
            this.lblBukuLama.Name = "lblBukuLama";
            this.lblBukuLama.Size = new System.Drawing.Size(11, 16);
            this.lblBukuLama.TabIndex = 20;
            this.lblBukuLama.Text = "-";
            this.lblBukuLama.Click += new System.EventHandler(this.lblBukuLama_Click);
            // 
            // lblTanggalJatuhTempo
            // 
            this.lblTanggalJatuhTempo.AutoSize = true;
            this.lblTanggalJatuhTempo.Location = new System.Drawing.Point(326, 110);
            this.lblTanggalJatuhTempo.Name = "lblTanggalJatuhTempo";
            this.lblTanggalJatuhTempo.Size = new System.Drawing.Size(11, 16);
            this.lblTanggalJatuhTempo.TabIndex = 21;
            this.lblTanggalJatuhTempo.Text = "-";
            this.lblTanggalJatuhTempo.Click += new System.EventHandler(this.lblTanggalJatuhTempo_Click);
            // 
            // PeminjamanAktif
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnConfirmChange);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.dgvPinjamAktif);
            this.Name = "PeminjamanAktif";
            this.Size = new System.Drawing.Size(792, 452);
            this.Load += new System.EventHandler(this.PeminjamanAktif_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPinjamAktif)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPinjamAktif;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panelPeringatan;
        private System.Windows.Forms.Label lblTotalDendaPotensial;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblPinjamTerlambat;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTotalAktif;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblEditIdPeminjaman;
        private System.Windows.Forms.Label lblTanggalJatuhTempo;
        private System.Windows.Forms.Label lblBukuLama;
        private System.Windows.Forms.ComboBox cbBukuBaru;
        private System.Windows.Forms.Button btnConfirmChange;
        private System.Windows.Forms.Button btnCancel;
    }
}
