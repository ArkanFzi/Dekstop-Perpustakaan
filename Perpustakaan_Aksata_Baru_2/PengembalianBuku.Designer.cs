namespace Perpustakaan_Aksata_Baru_2
{
    partial class PengembalianBuku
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
            this.btnConfirmPengembalian = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblKeterlambatan = new System.Windows.Forms.Label();
            this.lblDendaTotal = new System.Windows.Forms.Label();
            this.txtCatatan = new System.Windows.Forms.RichTextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dtpTglKembali = new System.Windows.Forms.DateTimePicker();
            this.lblJatuhTempo = new System.Windows.Forms.Label();
            this.lblTglPinjam = new System.Windows.Forms.Label();
            this.txtNamaAnggota = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnCari = new System.Windows.Forms.Button();
            this.lblJudulBuku = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblBukuID = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.txtDenda = new System.Windows.Forms.TextBox();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnConfirmPengembalian
            // 
            this.btnConfirmPengembalian.BackColor = System.Drawing.Color.YellowGreen;
            this.btnConfirmPengembalian.Location = new System.Drawing.Point(137, 243);
            this.btnConfirmPengembalian.Name = "btnConfirmPengembalian";
            this.btnConfirmPengembalian.Size = new System.Drawing.Size(157, 35);
            this.btnConfirmPengembalian.TabIndex = 33;
            this.btnConfirmPengembalian.Text = "Confirm Pengembalian";
            this.btnConfirmPengembalian.UseVisualStyleBackColor = false;
            this.btnConfirmPengembalian.Click += new System.EventHandler(this.btnConfirmPengembalian_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label6.Location = new System.Drawing.Point(15, 125);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 18);
            this.label6.TabIndex = 8;
            this.label6.Text = "Catatan :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label5.Location = new System.Drawing.Point(12, 6);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(201, 18);
            this.label5.TabIndex = 0;
            this.label5.Text = "Perhitungan dan pemrosesan";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.LightSalmon;
            this.panel2.Controls.Add(this.txtDenda);
            this.panel2.Controls.Add(this.lblKeterlambatan);
            this.panel2.Controls.Add(this.lblDendaTotal);
            this.panel2.Controls.Add(this.txtCatatan);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Location = new System.Drawing.Point(363, 33);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(276, 204);
            this.panel2.TabIndex = 32;
            // 
            // lblKeterlambatan
            // 
            this.lblKeterlambatan.AutoSize = true;
            this.lblKeterlambatan.Location = new System.Drawing.Point(132, 38);
            this.lblKeterlambatan.Name = "lblKeterlambatan";
            this.lblKeterlambatan.Size = new System.Drawing.Size(51, 16);
            this.lblKeterlambatan.TabIndex = 37;
            this.lblKeterlambatan.Text = "label13";
            this.lblKeterlambatan.Click += new System.EventHandler(this.lblKeterlambatan_Click);
            // 
            // lblDendaTotal
            // 
            this.lblDendaTotal.AutoSize = true;
            this.lblDendaTotal.Location = new System.Drawing.Point(116, 63);
            this.lblDendaTotal.Name = "lblDendaTotal";
            this.lblDendaTotal.Size = new System.Drawing.Size(51, 16);
            this.lblDendaTotal.TabIndex = 36;
            this.lblDendaTotal.Text = "label13";
            this.lblDendaTotal.Click += new System.EventHandler(this.lblDendaTotal_Click);
            // 
            // txtCatatan
            // 
            this.txtCatatan.Location = new System.Drawing.Point(88, 125);
            this.txtCatatan.Name = "txtCatatan";
            this.txtCatatan.Size = new System.Drawing.Size(172, 71);
            this.txtCatatan.TabIndex = 28;
            this.txtCatatan.Text = "";
            this.txtCatatan.TextChanged += new System.EventHandler(this.txtCatatan_TextChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label10.Location = new System.Drawing.Point(15, 61);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(96, 18);
            this.label10.TabIndex = 27;
            this.label10.Text = "Denda Total :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label9.Location = new System.Drawing.Point(15, 36);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(111, 18);
            this.label9.TabIndex = 26;
            this.label9.Text = "Keterlambatan :";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(40, 283);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(599, 114);
            this.dataGridView1.TabIndex = 29;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.LightSalmon;
            this.panel3.Controls.Add(this.lblBukuID);
            this.panel3.Controls.Add(this.label12);
            this.panel3.Controls.Add(this.lblJudulBuku);
            this.panel3.Controls.Add(this.label11);
            this.panel3.Controls.Add(this.dtpTglKembali);
            this.panel3.Controls.Add(this.lblJatuhTempo);
            this.panel3.Controls.Add(this.lblTglPinjam);
            this.panel3.Controls.Add(this.txtNamaAnggota);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Location = new System.Drawing.Point(40, 33);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(317, 204);
            this.panel3.TabIndex = 36;
            // 
            // dtpTglKembali
            // 
            this.dtpTglKembali.Location = new System.Drawing.Point(133, 177);
            this.dtpTglKembali.Name = "dtpTglKembali";
            this.dtpTglKembali.Size = new System.Drawing.Size(181, 22);
            this.dtpTglKembali.TabIndex = 35;
            this.dtpTglKembali.ValueChanged += new System.EventHandler(this.dtpTglKembali_ValueChanged);
            // 
            // lblJatuhTempo
            // 
            this.lblJatuhTempo.AutoSize = true;
            this.lblJatuhTempo.Location = new System.Drawing.Point(172, 89);
            this.lblJatuhTempo.Name = "lblJatuhTempo";
            this.lblJatuhTempo.Size = new System.Drawing.Size(51, 16);
            this.lblJatuhTempo.TabIndex = 34;
            this.lblJatuhTempo.Text = "label11";
            this.lblJatuhTempo.Click += new System.EventHandler(this.lblJatuhTempo_Click);
            // 
            // lblTglPinjam
            // 
            this.lblTglPinjam.AutoSize = true;
            this.lblTglPinjam.Location = new System.Drawing.Point(130, 63);
            this.lblTglPinjam.Name = "lblTglPinjam";
            this.lblTglPinjam.Size = new System.Drawing.Size(44, 16);
            this.lblTglPinjam.TabIndex = 33;
            this.lblTglPinjam.Text = "label1";
            this.lblTglPinjam.Click += new System.EventHandler(this.lblTglPinjam_Click);
            // 
            // txtNamaAnggota
            // 
            this.txtNamaAnggota.Location = new System.Drawing.Point(131, 32);
            this.txtNamaAnggota.Name = "txtNamaAnggota";
            this.txtNamaAnggota.Size = new System.Drawing.Size(100, 22);
            this.txtNamaAnggota.TabIndex = 32;
            this.txtNamaAnggota.TextChanged += new System.EventHandler(this.txtNamaAnggota_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label3.Location = new System.Drawing.Point(8, 177);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(125, 18);
            this.label3.TabIndex = 30;
            this.label3.Text = "Tanggal Kembali :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label8.Location = new System.Drawing.Point(7, 86);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(159, 18);
            this.label8.TabIndex = 29;
            this.label8.Text = "Tanggal Jatuh Tempo :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label4.Location = new System.Drawing.Point(7, 61);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(117, 18);
            this.label4.TabIndex = 27;
            this.label4.Text = "Tanggal Pinjam :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label7.Location = new System.Drawing.Point(7, 36);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(114, 18);
            this.label7.TabIndex = 26;
            this.label7.Text = "Nama Anggota :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label2.Location = new System.Drawing.Point(3, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(126, 18);
            this.label2.TabIndex = 0;
            this.label2.Text = "Detail Tranksaksi ";
            // 
            // btnCari
            // 
            this.btnCari.BackColor = System.Drawing.Color.Cornsilk;
            this.btnCari.Location = new System.Drawing.Point(40, 243);
            this.btnCari.Name = "btnCari";
            this.btnCari.Size = new System.Drawing.Size(75, 32);
            this.btnCari.TabIndex = 37;
            this.btnCari.Text = "Cari";
            this.btnCari.UseVisualStyleBackColor = false;
            this.btnCari.Click += new System.EventHandler(this.btnCari_Click);
            // 
            // lblJudulBuku
            // 
            this.lblJudulBuku.AutoSize = true;
            this.lblJudulBuku.Location = new System.Drawing.Point(171, 147);
            this.lblJudulBuku.Name = "lblJudulBuku";
            this.lblJudulBuku.Size = new System.Drawing.Size(51, 16);
            this.lblJudulBuku.TabIndex = 37;
            this.lblJudulBuku.Text = "label11";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label11.Location = new System.Drawing.Point(6, 144);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(89, 18);
            this.label11.TabIndex = 36;
            this.label11.Text = "Judul Buku :";
            // 
            // lblBukuID
            // 
            this.lblBukuID.AutoSize = true;
            this.lblBukuID.Location = new System.Drawing.Point(173, 117);
            this.lblBukuID.Name = "lblBukuID";
            this.lblBukuID.Size = new System.Drawing.Size(51, 16);
            this.lblBukuID.TabIndex = 39;
            this.lblBukuID.Text = "label11";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label12.Location = new System.Drawing.Point(8, 114);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(68, 18);
            this.label12.TabIndex = 38;
            this.label12.Text = "Buku ID :";
            // 
            // txtDenda
            // 
            this.txtDenda.Location = new System.Drawing.Point(173, 63);
            this.txtDenda.Name = "txtDenda";
            this.txtDenda.Size = new System.Drawing.Size(100, 22);
            this.txtDenda.TabIndex = 38;
            // 
            // PengembalianBuku
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnCari);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.btnConfirmPengembalian);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.dataGridView1);
            this.Name = "PengembalianBuku";
            this.Size = new System.Drawing.Size(679, 410);
            this.Load += new System.EventHandler(this.PengembalianBuku_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnConfirmPengembalian;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.RichTextBox txtCatatan;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblDendaTotal;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblJatuhTempo;
        private System.Windows.Forms.Label lblTglPinjam;
        private System.Windows.Forms.TextBox txtNamaAnggota;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnCari;
        private System.Windows.Forms.DateTimePicker dtpTglKembali;
        private System.Windows.Forms.Label lblKeterlambatan;
        private System.Windows.Forms.Label lblBukuID;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lblJudulBuku;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtDenda;
    }
}
