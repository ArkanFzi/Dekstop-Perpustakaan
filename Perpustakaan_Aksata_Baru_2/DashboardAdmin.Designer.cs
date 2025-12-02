namespace Perpustakaan_Aksata_Baru_2
{
    partial class DashboardAdmin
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
            this.lblWelcomeName = new System.Windows.Forms.Label();
            this.btnLogOut = new System.Windows.Forms.Button();
            this.btnNavPengembalian = new System.Windows.Forms.Button();
            this.btnNavPeminjaman = new System.Windows.Forms.Button();
            this.btnNavMasterSiswa = new System.Windows.Forms.Button();
            this.btnNavMasterBuku = new System.Windows.Forms.Button();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pnlKonten = new System.Windows.Forms.Panel();
            this.statistikAdmin1 = new Perpustakaan_Aksata_Baru_2.StatistikAdmin();
            this.masterSiswa1 = new Perpustakaan_Aksata_Baru_2.MasterSiswa();
            this.masterBuku1 = new Perpustakaan_Aksata_Baru_2.MasterBuku();
            this.master_Penulis1 = new Perpustakaan_Aksata_Baru_2.Master_Penulis();
            this.kategori1 = new Perpustakaan_Aksata_Baru_2.Kategori();
            this.penerbit1 = new Perpustakaan_Aksata_Baru_2.Penerbit();
            this.masterRak1 = new Perpustakaan_Aksata_Baru_2.MasterRak();
            this.peminjamanBuku1 = new Perpustakaan_Aksata_Baru_2.PeminjamanBuku();
            this.pengembalianBuku1 = new Perpustakaan_Aksata_Baru_2.PengembalianBuku();
            this.panel3.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlKonten.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblWelcomeName
            // 
            this.lblWelcomeName.AutoSize = true;
            this.lblWelcomeName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcomeName.Location = new System.Drawing.Point(18, 17);
            this.lblWelcomeName.Name = "lblWelcomeName";
            this.lblWelcomeName.Size = new System.Drawing.Size(144, 20);
            this.lblWelcomeName.TabIndex = 0;
            this.lblWelcomeName.Text = "Welcome Admin";
            // 
            // btnLogOut
            // 
            this.btnLogOut.BackColor = System.Drawing.Color.Transparent;
            this.btnLogOut.FlatAppearance.BorderSize = 0;
            this.btnLogOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogOut.ForeColor = System.Drawing.Color.White;
            this.btnLogOut.Location = new System.Drawing.Point(3, 488);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Size = new System.Drawing.Size(189, 36);
            this.btnLogOut.TabIndex = 5;
            this.btnLogOut.Text = "Log Out";
            this.btnLogOut.UseVisualStyleBackColor = false;
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click);
            // 
            // btnNavPengembalian
            // 
            this.btnNavPengembalian.BackColor = System.Drawing.Color.Transparent;
            this.btnNavPengembalian.FlatAppearance.BorderSize = 0;
            this.btnNavPengembalian.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavPengembalian.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavPengembalian.ForeColor = System.Drawing.Color.White;
            this.btnNavPengembalian.Location = new System.Drawing.Point(5, 409);
            this.btnNavPengembalian.Name = "btnNavPengembalian";
            this.btnNavPengembalian.Size = new System.Drawing.Size(189, 36);
            this.btnNavPengembalian.TabIndex = 4;
            this.btnNavPengembalian.Text = "Pengembalian Buku";
            this.btnNavPengembalian.UseVisualStyleBackColor = false;
            this.btnNavPengembalian.Click += new System.EventHandler(this.btnNavPengembalian_Click);
            // 
            // btnNavPeminjaman
            // 
            this.btnNavPeminjaman.BackColor = System.Drawing.Color.Transparent;
            this.btnNavPeminjaman.FlatAppearance.BorderSize = 0;
            this.btnNavPeminjaman.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavPeminjaman.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavPeminjaman.ForeColor = System.Drawing.Color.White;
            this.btnNavPeminjaman.Location = new System.Drawing.Point(5, 363);
            this.btnNavPeminjaman.Name = "btnNavPeminjaman";
            this.btnNavPeminjaman.Size = new System.Drawing.Size(189, 36);
            this.btnNavPeminjaman.TabIndex = 3;
            this.btnNavPeminjaman.Text = "Peminjaman Buku";
            this.btnNavPeminjaman.UseVisualStyleBackColor = false;
            this.btnNavPeminjaman.Click += new System.EventHandler(this.btnNavPeminjaman_Click);
            // 
            // btnNavMasterSiswa
            // 
            this.btnNavMasterSiswa.BackColor = System.Drawing.Color.Transparent;
            this.btnNavMasterSiswa.FlatAppearance.BorderSize = 0;
            this.btnNavMasterSiswa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavMasterSiswa.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavMasterSiswa.ForeColor = System.Drawing.Color.White;
            this.btnNavMasterSiswa.Location = new System.Drawing.Point(5, 126);
            this.btnNavMasterSiswa.Name = "btnNavMasterSiswa";
            this.btnNavMasterSiswa.Size = new System.Drawing.Size(189, 32);
            this.btnNavMasterSiswa.TabIndex = 2;
            this.btnNavMasterSiswa.Text = "Master Anggota";
            this.btnNavMasterSiswa.UseVisualStyleBackColor = false;
            this.btnNavMasterSiswa.Click += new System.EventHandler(this.btnNavMasterSiswa_Click);
            // 
            // btnNavMasterBuku
            // 
            this.btnNavMasterBuku.BackColor = System.Drawing.Color.Transparent;
            this.btnNavMasterBuku.FlatAppearance.BorderSize = 0;
            this.btnNavMasterBuku.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavMasterBuku.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavMasterBuku.ForeColor = System.Drawing.Color.White;
            this.btnNavMasterBuku.Location = new System.Drawing.Point(5, 166);
            this.btnNavMasterBuku.Name = "btnNavMasterBuku";
            this.btnNavMasterBuku.Size = new System.Drawing.Size(189, 31);
            this.btnNavMasterBuku.TabIndex = 1;
            this.btnNavMasterBuku.Text = "Master Buku";
            this.btnNavMasterBuku.UseVisualStyleBackColor = false;
            this.btnNavMasterBuku.Click += new System.EventHandler(this.btnNavMasterBuku_Click);
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.BackColor = System.Drawing.Color.Transparent;
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;
            this.btnNavDashboard.Location = new System.Drawing.Point(5, 85);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Size = new System.Drawing.Size(189, 36);
            this.btnNavDashboard.TabIndex = 0;
            this.btnNavDashboard.Text = "Dashboard";
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.panel3.Controls.Add(this.lblWelcomeName);
            this.panel3.Location = new System.Drawing.Point(194, 31);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(652, 54);
            this.panel3.TabIndex = 0;
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.Blue;
            this.pnlSidebar.Controls.Add(this.button4);
            this.pnlSidebar.Controls.Add(this.button3);
            this.pnlSidebar.Controls.Add(this.button2);
            this.pnlSidebar.Controls.Add(this.button1);
            this.pnlSidebar.Controls.Add(this.pictureBox1);
            this.pnlSidebar.Controls.Add(this.btnLogOut);
            this.pnlSidebar.Controls.Add(this.btnNavPengembalian);
            this.pnlSidebar.Controls.Add(this.btnNavPeminjaman);
            this.pnlSidebar.Controls.Add(this.btnNavMasterSiswa);
            this.pnlSidebar.Controls.Add(this.btnNavMasterBuku);
            this.pnlSidebar.Controls.Add(this.btnNavDashboard);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(200, 550);
            this.pnlSidebar.TabIndex = 2;
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.Transparent;
            this.button4.FlatAppearance.BorderSize = 0;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.White;
            this.button4.Location = new System.Drawing.Point(8, 330);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(189, 26);
            this.button4.TabIndex = 10;
            this.button4.Text = "Master Rak";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Transparent;
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(6, 289);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(189, 26);
            this.button3.TabIndex = 9;
            this.button3.Text = "Master Penerbit";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Transparent;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(8, 249);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(189, 32);
            this.button2.TabIndex = 8;
            this.button2.Text = "Master Kategori";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(6, 211);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(189, 26);
            this.button1.TabIndex = 7;
            this.button1.Text = "Master Penulis";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::Perpustakaan_Aksata_Baru_2.Properties.Resources.admin;
            this.pictureBox1.Location = new System.Drawing.Point(52, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(86, 69);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // pnlKonten
            // 
            this.pnlKonten.BackColor = System.Drawing.Color.White;
            this.pnlKonten.Controls.Add(this.pengembalianBuku1);
            this.pnlKonten.Controls.Add(this.peminjamanBuku1);
            this.pnlKonten.Controls.Add(this.masterRak1);
            this.pnlKonten.Controls.Add(this.penerbit1);
            this.pnlKonten.Controls.Add(this.kategori1);
            this.pnlKonten.Controls.Add(this.master_Penulis1);
            this.pnlKonten.Controls.Add(this.masterBuku1);
            this.pnlKonten.Controls.Add(this.masterSiswa1);
            this.pnlKonten.Controls.Add(this.statistikAdmin1);
            this.pnlKonten.Controls.Add(this.panel3);
            this.pnlKonten.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKonten.Location = new System.Drawing.Point(0, 0);
            this.pnlKonten.Name = "pnlKonten";
            this.pnlKonten.Size = new System.Drawing.Size(846, 550);
            this.pnlKonten.TabIndex = 3;
            // 
            // statistikAdmin1
            // 
            this.statistikAdmin1.Location = new System.Drawing.Point(198, 85);
            this.statistikAdmin1.Name = "statistikAdmin1";
            this.statistikAdmin1.Size = new System.Drawing.Size(648, 452);
            this.statistikAdmin1.TabIndex = 1;
            // 
            // masterSiswa1
            // 
            this.masterSiswa1.Location = new System.Drawing.Point(200, 85);
            this.masterSiswa1.Name = "masterSiswa1";
            this.masterSiswa1.Size = new System.Drawing.Size(679, 410);
            this.masterSiswa1.TabIndex = 2;
            // 
            // masterBuku1
            // 
            this.masterBuku1.Location = new System.Drawing.Point(198, 85);
            this.masterBuku1.Name = "masterBuku1";
            this.masterBuku1.Size = new System.Drawing.Size(679, 410);
            this.masterBuku1.TabIndex = 3;
            // 
            // master_Penulis1
            // 
            this.master_Penulis1.Location = new System.Drawing.Point(198, 85);
            this.master_Penulis1.Name = "master_Penulis1";
            this.master_Penulis1.Size = new System.Drawing.Size(679, 410);
            this.master_Penulis1.TabIndex = 4;
            // 
            // kategori1
            // 
            this.kategori1.Location = new System.Drawing.Point(200, 85);
            this.kategori1.Name = "kategori1";
            this.kategori1.Size = new System.Drawing.Size(679, 410);
            this.kategori1.TabIndex = 5;
            // 
            // penerbit1
            // 
            this.penerbit1.Location = new System.Drawing.Point(200, 85);
            this.penerbit1.Name = "penerbit1";
            this.penerbit1.Size = new System.Drawing.Size(679, 410);
            this.penerbit1.TabIndex = 6;
            // 
            // masterRak1
            // 
            this.masterRak1.Location = new System.Drawing.Point(200, 85);
            this.masterRak1.Name = "masterRak1";
            this.masterRak1.Size = new System.Drawing.Size(679, 410);
            this.masterRak1.TabIndex = 7;
            // 
            // peminjamanBuku1
            // 
            this.peminjamanBuku1.Location = new System.Drawing.Point(185, 85);
            this.peminjamanBuku1.Name = "peminjamanBuku1";
            this.peminjamanBuku1.Size = new System.Drawing.Size(679, 410);
            this.peminjamanBuku1.TabIndex = 8;
            // 
            // pengembalianBuku1
            // 
            this.pengembalianBuku1.Location = new System.Drawing.Point(190, 85);
            this.pengembalianBuku1.Name = "pengembalianBuku1";
            this.pengembalianBuku1.Size = new System.Drawing.Size(679, 410);
            this.pengembalianBuku1.TabIndex = 9;
            // 
            // DashboardAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(846, 550);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlKonten);
            this.Name = "DashboardAdmin";
            this.Text = "DashboardAdmin";
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlKonten.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblWelcomeName;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnLogOut;
        private System.Windows.Forms.Button btnNavPengembalian;
        private System.Windows.Forms.Button btnNavPeminjaman;
        private System.Windows.Forms.Button btnNavMasterSiswa;
        private System.Windows.Forms.Button btnNavMasterBuku;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlKonten;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private MasterRak masterRak1;
        private Penerbit penerbit1;
        private Kategori kategori1;
        private Master_Penulis master_Penulis1;
        private MasterBuku masterBuku1;
        private MasterSiswa masterSiswa1;
        private StatistikAdmin statistikAdmin1;
        private PengembalianBuku pengembalianBuku1;
        private PeminjamanBuku peminjamanBuku1;
    }
}