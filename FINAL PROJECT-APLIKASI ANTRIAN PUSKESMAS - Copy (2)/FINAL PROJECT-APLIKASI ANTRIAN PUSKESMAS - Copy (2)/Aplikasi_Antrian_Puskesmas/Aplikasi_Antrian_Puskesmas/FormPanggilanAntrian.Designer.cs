namespace Aplikasi_Antrian_Puskesmas
{
    partial class FormPanggilanAntrian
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbPoli = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtNomorAntrian = new System.Windows.Forms.TextBox();
            this.txtNamaPasien = new System.Windows.Forms.TextBox();
            this.btnPanggil = new System.Windows.Forms.Button();
            this.dgvAntrian = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAntrian)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(216, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(423, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "PEMANGGILAN ANTRIAN";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(47, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Pilih Poli:";
            // 
            // cmbPoli
            // 
            this.cmbPoli.FormattingEnabled = true;
            this.cmbPoli.Location = new System.Drawing.Point(67, 123);
            this.cmbPoli.Name = "cmbPoli";
            this.cmbPoli.Size = new System.Drawing.Size(197, 28);
            this.cmbPoli.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(324, 156);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(150, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "ANTRIAN SAAT INI";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(346, 290);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(103, 20);
            this.label4.TabIndex = 4;
            this.label4.Text = "Nama Pasien";
            // 
            // txtNomorAntrian
            // 
            this.txtNomorAntrian.Location = new System.Drawing.Point(255, 179);
            this.txtNomorAntrian.Multiline = true;
            this.txtNomorAntrian.Name = "txtNomorAntrian";
            this.txtNomorAntrian.ReadOnly = true;
            this.txtNomorAntrian.Size = new System.Drawing.Size(312, 92);
            this.txtNomorAntrian.TabIndex = 5;
            // 
            // txtNamaPasien
            // 
            this.txtNamaPasien.Location = new System.Drawing.Point(267, 323);
            this.txtNamaPasien.Multiline = true;
            this.txtNamaPasien.Name = "txtNamaPasien";
            this.txtNamaPasien.ReadOnly = true;
            this.txtNamaPasien.Size = new System.Drawing.Size(265, 29);
            this.txtNamaPasien.TabIndex = 6;
            // 
            // btnPanggil
            // 
            this.btnPanggil.Location = new System.Drawing.Point(267, 384);
            this.btnPanggil.Name = "btnPanggil";
            this.btnPanggil.Size = new System.Drawing.Size(277, 30);
            this.btnPanggil.TabIndex = 7;
            this.btnPanggil.Text = "PANGGIL BERIKUTNYA";
            this.btnPanggil.UseVisualStyleBackColor = true;
            this.btnPanggil.Click += new System.EventHandler(this.btnPanggil_Click);
            // 
            // dgvAntrian
            // 
            this.dgvAntrian.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAntrian.Location = new System.Drawing.Point(75, 462);
            this.dgvAntrian.Name = "dgvAntrian";
            this.dgvAntrian.RowHeadersWidth = 62;
            this.dgvAntrian.RowTemplate.Height = 28;
            this.dgvAntrian.Size = new System.Drawing.Size(667, 230);
            this.dgvAntrian.TabIndex = 8;
            this.dgvAntrian.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAntrian_CellClick);
            // 
            // FormPanggilanAntrian
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 715);
            this.Controls.Add(this.dgvAntrian);
            this.Controls.Add(this.btnPanggil);
            this.Controls.Add(this.txtNamaPasien);
            this.Controls.Add(this.txtNomorAntrian);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbPoli);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FormPanggilanAntrian";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormPanggilanAntrian";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FormLaporan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAntrian)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbPoli;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtNomorAntrian;
        private System.Windows.Forms.TextBox txtNamaPasien;
        private System.Windows.Forms.Button btnPanggil;
        private System.Windows.Forms.DataGridView dgvAntrian;
    }
}