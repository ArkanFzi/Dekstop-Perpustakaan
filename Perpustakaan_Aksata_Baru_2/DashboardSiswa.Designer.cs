namespace Perpustakaan_Aksata_Baru_2
{
    partial class DashboardSiswa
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnPeminjamanAktif = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.btnRiwayat = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblWelcomeName = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.statistikSiswa1 = new Perpustakaan_Aksata_Baru_2.StatistikSiswa();
            this.cariBuku1 = new Perpustakaan_Aksata_Baru_2.CariBuku();
            this.peminjamanAktif1 = new Perpustakaan_Aksata_Baru_2.PeminjamanAktif();
            this.riwayatTranksaksi1 = new Perpustakaan_Aksata_Baru_2.RiwayatTranksaksi();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnCariBuku = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Blue;
            this.panel1.Controls.Add(this.btnCariBuku);
            this.panel1.Controls.Add(this.btnDashboard);
            this.panel1.Controls.Add(this.btnPeminjamanAktif);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.button4);
            this.panel1.Controls.Add(this.btnRiwayat);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 49);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(220, 401);
            this.panel1.TabIndex = 3;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnPeminjamanAktif
            // 
            this.btnPeminjamanAktif.BackColor = System.Drawing.Color.Transparent;
            this.btnPeminjamanAktif.FlatAppearance.BorderSize = 0;
            this.btnPeminjamanAktif.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPeminjamanAktif.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPeminjamanAktif.ForeColor = System.Drawing.Color.White;
            this.btnPeminjamanAktif.Location = new System.Drawing.Point(6, 206);
            this.btnPeminjamanAktif.Name = "btnPeminjamanAktif";
            this.btnPeminjamanAktif.Size = new System.Drawing.Size(208, 36);
            this.btnPeminjamanAktif.TabIndex = 14;
            this.btnPeminjamanAktif.Text = "Peminjaman Aktif";
            this.btnPeminjamanAktif.UseVisualStyleBackColor = false;
            this.btnPeminjamanAktif.Click += new System.EventHandler(this.btnPeminjamanAktif_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.Transparent;
            this.button4.FlatAppearance.BorderSize = 0;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.White;
            this.button4.Location = new System.Drawing.Point(9, 362);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(208, 36);
            this.button4.TabIndex = 10;
            this.button4.Text = "Log Out";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // btnRiwayat
            // 
            this.btnRiwayat.BackColor = System.Drawing.Color.Transparent;
            this.btnRiwayat.FlatAppearance.BorderSize = 0;
            this.btnRiwayat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRiwayat.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRiwayat.ForeColor = System.Drawing.Color.White;
            this.btnRiwayat.Location = new System.Drawing.Point(6, 255);
            this.btnRiwayat.Name = "btnRiwayat";
            this.btnRiwayat.Size = new System.Drawing.Size(208, 36);
            this.btnRiwayat.TabIndex = 9;
            this.btnRiwayat.Text = "Riwayat Tranksaksi";
            this.btnRiwayat.UseVisualStyleBackColor = false;
            this.btnRiwayat.Click += new System.EventHandler(this.btnRiwayat_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Transparent;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(6, 300);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(208, 36);
            this.button2.TabIndex = 8;
            this.button2.Text = "Profil";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.panel2.Controls.Add(this.lblWelcomeName);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(800, 49);
            this.panel2.TabIndex = 4;
            // 
            // lblWelcomeName
            // 
            this.lblWelcomeName.AutoSize = true;
            this.lblWelcomeName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcomeName.Location = new System.Drawing.Point(6, 14);
            this.lblWelcomeName.Name = "lblWelcomeName";
            this.lblWelcomeName.Size = new System.Drawing.Size(91, 20);
            this.lblWelcomeName.TabIndex = 1;
            this.lblWelcomeName.Text = "Welcome,";
            this.lblWelcomeName.Click += new System.EventHandler(this.lblWelcomeName_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.riwayatTranksaksi1);
            this.panel3.Controls.Add(this.peminjamanAktif1);
            this.panel3.Controls.Add(this.cariBuku1);
            this.panel3.Controls.Add(this.statistikSiswa1);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(800, 450);
            this.panel3.TabIndex = 5;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label9.Location = new System.Drawing.Point(20, 31);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(83, 20);
            this.label9.TabIndex = 35;
            this.label9.Text = "Cari Buku";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::Perpustakaan_Aksata_Baru_2.Properties.Resources.read;
            this.pictureBox1.Location = new System.Drawing.Point(50, 6);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(123, 78);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 13;
            this.pictureBox1.TabStop = false;
            // 
            // statistikSiswa1
            // 
            this.statistikSiswa1.Location = new System.Drawing.Point(131, 49);
            this.statistikSiswa1.Name = "statistikSiswa1";
            this.statistikSiswa1.Size = new System.Drawing.Size(669, 452);
            this.statistikSiswa1.TabIndex = 36;
            // 
            // cariBuku1
            // 
            this.cariBuku1.Location = new System.Drawing.Point(195, 31);
            this.cariBuku1.Name = "cariBuku1";
            this.cariBuku1.Size = new System.Drawing.Size(792, 452);
            this.cariBuku1.TabIndex = 37;
            // 
            // peminjamanAktif1
            // 
            this.peminjamanAktif1.Location = new System.Drawing.Point(220, 49);
            this.peminjamanAktif1.Name = "peminjamanAktif1";
            this.peminjamanAktif1.Size = new System.Drawing.Size(792, 452);
            this.peminjamanAktif1.TabIndex = 38;
            // 
            // riwayatTranksaksi1
            // 
            this.riwayatTranksaksi1.Location = new System.Drawing.Point(220, 49);
            this.riwayatTranksaksi1.Name = "riwayatTranksaksi1";
            this.riwayatTranksaksi1.Size = new System.Drawing.Size(792, 452);
            this.riwayatTranksaksi1.TabIndex = 39;
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.Transparent;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(6, 111);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(208, 36);
            this.btnDashboard.TabIndex = 15;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // btnCariBuku
            // 
            this.btnCariBuku.BackColor = System.Drawing.Color.Transparent;
            this.btnCariBuku.FlatAppearance.BorderSize = 0;
            this.btnCariBuku.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCariBuku.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCariBuku.ForeColor = System.Drawing.Color.White;
            this.btnCariBuku.Location = new System.Drawing.Point(6, 156);
            this.btnCariBuku.Name = "btnCariBuku";
            this.btnCariBuku.Size = new System.Drawing.Size(208, 36);
            this.btnCariBuku.TabIndex = 16;
            this.btnCariBuku.Text = "Cari Buku";
            this.btnCariBuku.UseVisualStyleBackColor = false;
            this.btnCariBuku.Click += new System.EventHandler(this.btnCariBuku_Click);
            // 
            // DashboardSiswa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel3);
            this.Name = "DashboardSiswa";
            this.Text = "DashboardSiswa";
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button btnRiwayat;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblWelcomeName;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnPeminjamanAktif;
        private System.Windows.Forms.Button button2;
        private CariBuku cariBuku1;
        private StatistikSiswa statistikSiswa1;
        private RiwayatTranksaksi riwayatTranksaksi1;
        private PeminjamanAktif peminjamanAktif1;
        private System.Windows.Forms.Button btnCariBuku;
        private System.Windows.Forms.Button btnDashboard;
    }
}