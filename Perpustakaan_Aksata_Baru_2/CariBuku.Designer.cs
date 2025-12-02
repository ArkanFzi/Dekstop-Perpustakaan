namespace Perpustakaan_Aksata_Baru_2
{
    partial class CariBuku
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnCari = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnPinjamBuku = new System.Windows.Forms.Button();
            this.dtpTglKembali = new System.Windows.Forms.DateTimePicker();
            this.dtpTglPinjam = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblBukuID = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblStok = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblJudulBuku = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvBuku = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBuku)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.PeachPuff;
            this.panel1.Controls.Add(this.btnRefresh);
            this.panel1.Controls.Add(this.btnCari);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txtKeyword);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(34, 22);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(497, 111);
            this.panel1.TabIndex = 0;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(158, 70);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(75, 23);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnCari
            // 
            this.btnCari.Location = new System.Drawing.Point(27, 70);
            this.btnCari.Name = "btnCari";
            this.btnCari.Size = new System.Drawing.Size(75, 23);
            this.btnCari.TabIndex = 3;
            this.btnCari.Text = "Search";
            this.btnCari.UseVisualStyleBackColor = true;
            this.btnCari.Click += new System.EventHandler(this.btnCari_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 29);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Cari Buku :";
            // 
            // txtKeyword
            // 
            this.txtKeyword.Location = new System.Drawing.Point(94, 29);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(159, 22);
            this.txtKeyword.TabIndex = 1;
            this.txtKeyword.TextChanged += new System.EventHandler(this.txtKeyword_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(159, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Temukan Buku Favoritmu";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Bisque;
            this.panel2.Controls.Add(this.btnCancel);
            this.panel2.Controls.Add(this.btnPinjamBuku);
            this.panel2.Controls.Add(this.dtpTglKembali);
            this.panel2.Controls.Add(this.dtpTglPinjam);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.lblBukuID);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.lblStok);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.lblJudulBuku);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(34, 140);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(497, 142);
            this.panel2.TabIndex = 1;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(379, 107);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(112, 23);
            this.btnCancel.TabIndex = 16;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnPinjamBuku
            // 
            this.btnPinjamBuku.Location = new System.Drawing.Point(260, 107);
            this.btnPinjamBuku.Name = "btnPinjamBuku";
            this.btnPinjamBuku.Size = new System.Drawing.Size(113, 23);
            this.btnPinjamBuku.TabIndex = 5;
            this.btnPinjamBuku.Text = "Pinjam Buku";
            this.btnPinjamBuku.UseVisualStyleBackColor = true;
            this.btnPinjamBuku.Click += new System.EventHandler(this.btnPinjamBuku_Click);
            // 
            // dtpTglKembali
            // 
            this.dtpTglKembali.Enabled = false;
            this.dtpTglKembali.Location = new System.Drawing.Point(318, 70);
            this.dtpTglKembali.Name = "dtpTglKembali";
            this.dtpTglKembali.Size = new System.Drawing.Size(171, 22);
            this.dtpTglKembali.TabIndex = 15;
            this.dtpTglKembali.ValueChanged += new System.EventHandler(this.dtpTglKembali_ValueChanged);
            // 
            // dtpTglPinjam
            // 
            this.dtpTglPinjam.Enabled = false;
            this.dtpTglPinjam.Location = new System.Drawing.Point(318, 42);
            this.dtpTglPinjam.Name = "dtpTglPinjam";
            this.dtpTglPinjam.Size = new System.Drawing.Size(171, 22);
            this.dtpTglPinjam.TabIndex = 14;
            this.dtpTglPinjam.ValueChanged += new System.EventHandler(this.dtpTglPinjam_ValueChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(196, 68);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(116, 16);
            this.label9.TabIndex = 13;
            this.label9.Text = "Tanggal Kembali :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(186, 14);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(123, 16);
            this.label7.TabIndex = 12;
            this.label7.Text = "Waktu Peminjaman";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(196, 42);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(108, 16);
            this.label5.TabIndex = 11;
            this.label5.Text = "Tanggal Pinjam :";
            // 
            // lblBukuID
            // 
            this.lblBukuID.AutoSize = true;
            this.lblBukuID.Location = new System.Drawing.Point(91, 92);
            this.lblBukuID.Name = "lblBukuID";
            this.lblBukuID.Size = new System.Drawing.Size(11, 16);
            this.lblBukuID.TabIndex = 10;
            this.lblBukuID.Text = "-";
            this.lblBukuID.Click += new System.EventHandler(this.lblBukuID_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(25, 92);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(59, 16);
            this.label8.TabIndex = 9;
            this.label8.Text = "Buku ID :";
            // 
            // lblStok
            // 
            this.lblStok.AutoSize = true;
            this.lblStok.Location = new System.Drawing.Point(79, 66);
            this.lblStok.Name = "lblStok";
            this.lblStok.Size = new System.Drawing.Size(11, 16);
            this.lblStok.TabIndex = 8;
            this.lblStok.Text = "-";
            this.lblStok.Click += new System.EventHandler(this.lblStok_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(25, 66);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(40, 16);
            this.label6.TabIndex = 7;
            this.label6.Text = "Stok :";
            // 
            // lblJudulBuku
            // 
            this.lblJudulBuku.AutoSize = true;
            this.lblJudulBuku.Location = new System.Drawing.Point(79, 42);
            this.lblJudulBuku.Name = "lblJudulBuku";
            this.lblJudulBuku.Size = new System.Drawing.Size(11, 16);
            this.lblJudulBuku.TabIndex = 6;
            this.lblJudulBuku.Text = "-";
            this.lblJudulBuku.Click += new System.EventHandler(this.lblJudulBuku_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(25, 42);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 16);
            this.label4.TabIndex = 5;
            this.label4.Text = "Judul : ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(152, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "Detail & Aksi Peminjaman";
            // 
            // dgvBuku
            // 
            this.dgvBuku.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBuku.Location = new System.Drawing.Point(34, 288);
            this.dgvBuku.Name = "dgvBuku";
            this.dgvBuku.RowHeadersWidth = 51;
            this.dgvBuku.RowTemplate.Height = 24;
            this.dgvBuku.Size = new System.Drawing.Size(497, 150);
            this.dgvBuku.TabIndex = 2;
            this.dgvBuku.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBuku_CellContentClick);
            // 
            // CariBuku
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgvBuku);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "CariBuku";
            this.Size = new System.Drawing.Size(792, 452);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBuku)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnCari;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.Label lblJudulBuku;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpTglKembali;
        private System.Windows.Forms.DateTimePicker dtpTglPinjam;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblBukuID;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblStok;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnPinjamBuku;
        private System.Windows.Forms.DataGridView dgvBuku;
    }
}
