namespace Perpustakaan_Aksata_Baru_2
{
    partial class PeminjamanBuku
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
            this.dgvDetailPinjam = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtNamaAnggota = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtCatatan = new System.Windows.Forms.RichTextBox();
            this.dtpTglKembali = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpTglPinjam = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblStokHasil = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtJudulBuku = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnSimpan = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetailPinjam)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvDetailPinjam
            // 
            this.dgvDetailPinjam.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetailPinjam.Location = new System.Drawing.Point(47, 248);
            this.dgvDetailPinjam.Name = "dgvDetailPinjam";
            this.dgvDetailPinjam.RowHeadersWidth = 51;
            this.dgvDetailPinjam.RowTemplate.Height = 24;
            this.dgvDetailPinjam.Size = new System.Drawing.Size(599, 126);
            this.dgvDetailPinjam.TabIndex = 23;
            this.dgvDetailPinjam.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDetailPinjam_CellContentClick);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightSalmon;
            this.panel1.Controls.Add(this.txtNamaAnggota);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(47, 29);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(255, 82);
            this.panel1.TabIndex = 24;
            // 
            // txtNamaAnggota
            // 
            this.txtNamaAnggota.Location = new System.Drawing.Point(132, 49);
            this.txtNamaAnggota.Name = "txtNamaAnggota";
            this.txtNamaAnggota.Size = new System.Drawing.Size(110, 22);
            this.txtNamaAnggota.TabIndex = 7;
            this.txtNamaAnggota.TextChanged += new System.EventHandler(this.txtNamaAnggota_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label2.Location = new System.Drawing.Point(12, 49);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(114, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nama Anggota :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label1.Location = new System.Drawing.Point(12, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(132, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Pencarian Anggota";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.LightSalmon;
            this.panel2.Controls.Add(this.txtCatatan);
            this.panel2.Controls.Add(this.dtpTglKembali);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.dtpTglPinjam);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Location = new System.Drawing.Point(308, 29);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(338, 172);
            this.panel2.TabIndex = 25;
            // 
            // txtCatatan
            // 
            this.txtCatatan.Location = new System.Drawing.Point(143, 106);
            this.txtCatatan.Name = "txtCatatan";
            this.txtCatatan.Size = new System.Drawing.Size(186, 57);
            this.txtCatatan.TabIndex = 25;
            this.txtCatatan.Text = "";
            this.txtCatatan.TextChanged += new System.EventHandler(this.txtCatatan_TextChanged);
            // 
            // dtpTglKembali
            // 
            this.dtpTglKembali.Location = new System.Drawing.Point(143, 74);
            this.dtpTglKembali.Name = "dtpTglKembali";
            this.dtpTglKembali.Size = new System.Drawing.Size(186, 22);
            this.dtpTglKembali.TabIndex = 24;
            this.dtpTglKembali.ValueChanged += new System.EventHandler(this.dtpTglKembali_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label6.Location = new System.Drawing.Point(15, 105);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 18);
            this.label6.TabIndex = 8;
            this.label6.Text = "Catatan :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label3.Location = new System.Drawing.Point(12, 74);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(125, 18);
            this.label3.TabIndex = 23;
            this.label3.Text = "Tanggal Kembali :";
            // 
            // dtpTglPinjam
            // 
            this.dtpTglPinjam.Location = new System.Drawing.Point(143, 38);
            this.dtpTglPinjam.Name = "dtpTglPinjam";
            this.dtpTglPinjam.Size = new System.Drawing.Size(186, 22);
            this.dtpTglPinjam.TabIndex = 22;
            this.dtpTglPinjam.ValueChanged += new System.EventHandler(this.dtpTglPinjam_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label4.Location = new System.Drawing.Point(12, 38);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(117, 18);
            this.label4.TabIndex = 1;
            this.label4.Text = "Tanggal Pinjam :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label5.Location = new System.Drawing.Point(12, 14);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(137, 18);
            this.label5.TabIndex = 0;
            this.label5.Text = "Waktu Peminjaman";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.LightSalmon;
            this.panel3.Controls.Add(this.lblStokHasil);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Controls.Add(this.txtJudulBuku);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Location = new System.Drawing.Point(47, 119);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(255, 82);
            this.panel3.TabIndex = 25;
            // 
            // lblStokHasil
            // 
            this.lblStokHasil.AutoSize = true;
            this.lblStokHasil.Location = new System.Drawing.Point(65, 59);
            this.lblStokHasil.Name = "lblStokHasil";
            this.lblStokHasil.Size = new System.Drawing.Size(51, 16);
            this.lblStokHasil.TabIndex = 10;
            this.lblStokHasil.Text = "label11";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label9.Location = new System.Drawing.Point(12, 57);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(47, 18);
            this.label9.TabIndex = 8;
            this.label9.Text = "Stok :";
            // 
            // txtJudulBuku
            // 
            this.txtJudulBuku.Location = new System.Drawing.Point(132, 29);
            this.txtJudulBuku.Name = "txtJudulBuku";
            this.txtJudulBuku.Size = new System.Drawing.Size(110, 22);
            this.txtJudulBuku.TabIndex = 7;
            this.txtJudulBuku.TextChanged += new System.EventHandler(this.txtJudulBuku_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label7.Location = new System.Drawing.Point(12, 29);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(89, 18);
            this.label7.TabIndex = 1;
            this.label7.Text = "Judul Buku :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label8.Location = new System.Drawing.Point(12, 6);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(112, 18);
            this.label8.TabIndex = 0;
            this.label8.Text = "Pencarian Buku";
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.OrangeRed;
            this.btnCancel.Location = new System.Drawing.Point(489, 207);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(157, 35);
            this.btnCancel.TabIndex = 27;
            this.btnCancel.Text = "Cancel Tranksaksi";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.Khaki;
            this.btnEdit.Location = new System.Drawing.Point(269, 207);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(157, 35);
            this.btnEdit.TabIndex = 28;
            this.btnEdit.Text = "Edit Tranksaksi";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnSimpan
            // 
            this.btnSimpan.BackColor = System.Drawing.Color.PaleGreen;
            this.btnSimpan.Location = new System.Drawing.Point(47, 207);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(157, 35);
            this.btnSimpan.TabIndex = 29;
            this.btnSimpan.Text = "Simpan Tranksaksi";
            this.btnSimpan.UseVisualStyleBackColor = false;
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
            // 
            // PeminjamanBuku
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnSimpan);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.dgvDetailPinjam);
            this.Controls.Add(this.panel1);
            this.Name = "PeminjamanBuku";
            this.Size = new System.Drawing.Size(679, 410);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetailPinjam)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDetailPinjam;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtNamaAnggota;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtpTglKembali;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpTglPinjam;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.RichTextBox txtCatatan;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtJudulBuku;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Label lblStokHasil;
        private System.Windows.Forms.Button btnSimpan;
    }
}
