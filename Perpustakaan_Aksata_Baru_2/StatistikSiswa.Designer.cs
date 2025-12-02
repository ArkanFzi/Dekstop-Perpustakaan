namespace Perpustakaan_Aksata_Baru_2
{
    partial class StatistikSiswa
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblTotalPinjam = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblStatusDenda = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblTglBergabung = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.OrangeRed;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.lblTotalPinjam);
            this.panel1.Location = new System.Drawing.Point(132, 64);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(146, 100);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.label1.Location = new System.Drawing.Point(30, 66);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Total Pinjam";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblTotalPinjam
            // 
            this.lblTotalPinjam.AutoSize = true;
            this.lblTotalPinjam.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblTotalPinjam.Location = new System.Drawing.Point(63, 24);
            this.lblTotalPinjam.Name = "lblTotalPinjam";
            this.lblTotalPinjam.Size = new System.Drawing.Size(19, 25);
            this.lblTotalPinjam.TabIndex = 0;
            this.lblTotalPinjam.Text = "-";
            this.lblTotalPinjam.Click += new System.EventHandler(this.lblTotalPinjam_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.OrangeRed;
            this.panel2.Controls.Add(this.lblStatusDenda);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Location = new System.Drawing.Point(314, 64);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(146, 100);
            this.panel2.TabIndex = 1;
            // 
            // lblStatusDenda
            // 
            this.lblStatusDenda.AutoSize = true;
            this.lblStatusDenda.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblStatusDenda.Location = new System.Drawing.Point(6, 24);
            this.lblStatusDenda.Name = "lblStatusDenda";
            this.lblStatusDenda.Size = new System.Drawing.Size(19, 25);
            this.lblStatusDenda.TabIndex = 2;
            this.lblStatusDenda.Text = "-";
            this.lblStatusDenda.Click += new System.EventHandler(this.lblStatusDenda_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.label4.Location = new System.Drawing.Point(50, 66);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(50, 17);
            this.label4.TabIndex = 2;
            this.label4.Text = "Denda";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.OrangeRed;
            this.panel3.Controls.Add(this.lblTglBergabung);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Location = new System.Drawing.Point(502, 64);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(146, 100);
            this.panel3.TabIndex = 2;
            // 
            // lblTglBergabung
            // 
            this.lblTglBergabung.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTglBergabung.AutoSize = true;
            this.lblTglBergabung.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblTglBergabung.Location = new System.Drawing.Point(2, 24);
            this.lblTglBergabung.Name = "lblTglBergabung";
            this.lblTglBergabung.Size = new System.Drawing.Size(19, 25);
            this.lblTglBergabung.TabIndex = 3;
            this.lblTglBergabung.Text = "-";
            this.lblTglBergabung.Click += new System.EventHandler(this.lblTglBergabung_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.label5.Location = new System.Drawing.Point(9, 66);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(134, 17);
            this.label5.TabIndex = 4;
            this.label5.Text = "Tanggal Bergabung";
            // 
            // StatistikSiswa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "StatistikSiswa";
            this.Size = new System.Drawing.Size(792, 452);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTotalPinjam;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblStatusDenda;
        private System.Windows.Forms.Label lblTglBergabung;
        private System.Windows.Forms.Label label5;
    }
}
