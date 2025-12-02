namespace Perpustakaan_Aksata_Baru_2
{
    partial class RiwayatTranksaksi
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
            this.btnTerapkanFilter = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.cbFilterStatus = new System.Windows.Forms.ComboBox();
            this.lblTotalDendaPotensial = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblFilter = new System.Windows.Forms.Label();
            this.dgvRiwayat = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRiwayat)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkSalmon;
            this.panel1.Controls.Add(this.btnTerapkanFilter);
            this.panel1.Controls.Add(this.btnRefresh);
            this.panel1.Controls.Add(this.cbFilterStatus);
            this.panel1.Controls.Add(this.lblTotalDendaPotensial);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.lblFilter);
            this.panel1.Location = new System.Drawing.Point(57, 31);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(238, 100);
            this.panel1.TabIndex = 9;
            // 
            // btnTerapkanFilter
            // 
            this.btnTerapkanFilter.Location = new System.Drawing.Point(11, 45);
            this.btnTerapkanFilter.Name = "btnTerapkanFilter";
            this.btnTerapkanFilter.Size = new System.Drawing.Size(75, 23);
            this.btnTerapkanFilter.TabIndex = 10;
            this.btnTerapkanFilter.Text = "Terapkan";
            this.btnTerapkanFilter.UseVisualStyleBackColor = true;
            this.btnTerapkanFilter.Click += new System.EventHandler(this.btnTerapkanFilter_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(92, 45);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(75, 23);
            this.btnRefresh.TabIndex = 8;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // cbFilterStatus
            // 
            this.cbFilterStatus.FormattingEnabled = true;
            this.cbFilterStatus.Location = new System.Drawing.Point(96, 14);
            this.cbFilterStatus.Name = "cbFilterStatus";
            this.cbFilterStatus.Size = new System.Drawing.Size(121, 24);
            this.cbFilterStatus.TabIndex = 15;
            this.cbFilterStatus.SelectedIndexChanged += new System.EventHandler(this.cbFilterStatus_SelectedIndexChanged);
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
            // lblFilter
            // 
            this.lblFilter.AutoSize = true;
            this.lblFilter.Location = new System.Drawing.Point(8, 17);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(82, 16);
            this.lblFilter.TabIndex = 7;
            this.lblFilter.Text = "Filter Status :";
            // 
            // dgvRiwayat
            // 
            this.dgvRiwayat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRiwayat.Location = new System.Drawing.Point(58, 146);
            this.dgvRiwayat.Name = "dgvRiwayat";
            this.dgvRiwayat.RowHeadersWidth = 51;
            this.dgvRiwayat.RowTemplate.Height = 24;
            this.dgvRiwayat.Size = new System.Drawing.Size(462, 151);
            this.dgvRiwayat.TabIndex = 7;
            this.dgvRiwayat.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRiwayat_CellContentClick);
            // 
            // RiwayatTranksaksi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dgvRiwayat);
            this.Name = "RiwayatTranksaksi";
            this.Size = new System.Drawing.Size(792, 452);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRiwayat)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cbFilterStatus;
        private System.Windows.Forms.Label lblTotalDendaPotensial;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvRiwayat;
        private System.Windows.Forms.Button btnTerapkanFilter;
    }
}
