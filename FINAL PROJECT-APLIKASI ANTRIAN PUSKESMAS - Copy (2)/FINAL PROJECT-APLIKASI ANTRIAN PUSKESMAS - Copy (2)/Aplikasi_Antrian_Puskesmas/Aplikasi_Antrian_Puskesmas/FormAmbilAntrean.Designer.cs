namespace Aplikasi_Antrian_Puskesmas
{
    partial class FormAmbilAntrean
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
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtNIKBPJS = new System.Windows.Forms.TextBox();
            this.txtNamaPasien = new System.Windows.Forms.TextBox();
            this.btnCariPasien = new System.Windows.Forms.Button();
            this.btnUmum = new System.Windows.Forms.Button();
            this.btnGigi = new System.Windows.Forms.Button();
            this.btnKIA = new System.Windows.Forms.Button();
            this.btnJiwa = new System.Windows.Forms.Button();
            this.btnLansia = new System.Windows.Forms.Button();
            this.btnAnak = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtNoAntrian = new System.Windows.Forms.TextBox();
            this.btnCetak = new System.Windows.Forms.Button();
            this.btnPndftrn = new System.Windows.Forms.Button();
            this.btnGizi = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkGreen;
            this.label1.Location = new System.Drawing.Point(252, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(413, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "AMBIL NOMOR ANTRIAN";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 78);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(111, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "CARI PASIEN";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 110);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(127, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "NIK / No BPJS   :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 196);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(119, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Nama Pasien   :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(455, 91);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(90, 20);
            this.label5.TabIndex = 4;
            this.label5.Text = "PILIH POLI";
            // 
            // txtNIKBPJS
            // 
            this.txtNIKBPJS.Location = new System.Drawing.Point(153, 110);
            this.txtNIKBPJS.Name = "txtNIKBPJS";
            this.txtNIKBPJS.Size = new System.Drawing.Size(159, 26);
            this.txtNIKBPJS.TabIndex = 5;
            // 
            // txtNamaPasien
            // 
            this.txtNamaPasien.Location = new System.Drawing.Point(145, 190);
            this.txtNamaPasien.Name = "txtNamaPasien";
            this.txtNamaPasien.Size = new System.Drawing.Size(265, 26);
            this.txtNamaPasien.TabIndex = 6;
            // 
            // btnCariPasien
            // 
            this.btnCariPasien.Location = new System.Drawing.Point(343, 104);
            this.btnCariPasien.Name = "btnCariPasien";
            this.btnCariPasien.Size = new System.Drawing.Size(75, 26);
            this.btnCariPasien.TabIndex = 7;
            this.btnCariPasien.Text = "Cari";
            this.btnCariPasien.UseVisualStyleBackColor = true;
            this.btnCariPasien.Click += new System.EventHandler(this.btnCariPasien_Click);
            // 
            // btnUmum
            // 
            this.btnUmum.BackColor = System.Drawing.Color.LimeGreen;
            this.btnUmum.Location = new System.Drawing.Point(635, 130);
            this.btnUmum.Name = "btnUmum";
            this.btnUmum.Size = new System.Drawing.Size(146, 60);
            this.btnUmum.TabIndex = 8;
            this.btnUmum.Text = "UMUM";
            this.btnUmum.UseVisualStyleBackColor = false;
            this.btnUmum.Click += new System.EventHandler(this.btnUmum_Click);
            // 
            // btnGigi
            // 
            this.btnGigi.BackColor = System.Drawing.Color.LimeGreen;
            this.btnGigi.Location = new System.Drawing.Point(638, 214);
            this.btnGigi.Name = "btnGigi";
            this.btnGigi.Size = new System.Drawing.Size(143, 60);
            this.btnGigi.TabIndex = 9;
            this.btnGigi.Text = "GIGI";
            this.btnGigi.UseVisualStyleBackColor = false;
            this.btnGigi.Click += new System.EventHandler(this.btnGigi_Click);
            // 
            // btnKIA
            // 
            this.btnKIA.BackColor = System.Drawing.Color.LimeGreen;
            this.btnKIA.Location = new System.Drawing.Point(464, 302);
            this.btnKIA.Name = "btnKIA";
            this.btnKIA.Size = new System.Drawing.Size(143, 60);
            this.btnKIA.TabIndex = 10;
            this.btnKIA.Text = "KIA";
            this.btnKIA.UseVisualStyleBackColor = false;
            this.btnKIA.Click += new System.EventHandler(this.btnKIA_Click);
            // 
            // btnJiwa
            // 
            this.btnJiwa.BackColor = System.Drawing.Color.LimeGreen;
            this.btnJiwa.Location = new System.Drawing.Point(464, 378);
            this.btnJiwa.Name = "btnJiwa";
            this.btnJiwa.Size = new System.Drawing.Size(143, 60);
            this.btnJiwa.TabIndex = 11;
            this.btnJiwa.Text = "JIWA";
            this.btnJiwa.UseVisualStyleBackColor = false;
            this.btnJiwa.Click += new System.EventHandler(this.btnJiwa_Click);
            // 
            // btnLansia
            // 
            this.btnLansia.BackColor = System.Drawing.Color.LimeGreen;
            this.btnLansia.Location = new System.Drawing.Point(461, 214);
            this.btnLansia.Name = "btnLansia";
            this.btnLansia.Size = new System.Drawing.Size(146, 60);
            this.btnLansia.TabIndex = 12;
            this.btnLansia.Text = "LANSIA";
            this.btnLansia.UseVisualStyleBackColor = false;
            this.btnLansia.Click += new System.EventHandler(this.btnLansia_Click);
            // 
            // btnAnak
            // 
            this.btnAnak.BackColor = System.Drawing.Color.LimeGreen;
            this.btnAnak.Location = new System.Drawing.Point(635, 302);
            this.btnAnak.Name = "btnAnak";
            this.btnAnak.Size = new System.Drawing.Size(146, 60);
            this.btnAnak.TabIndex = 13;
            this.btnAnak.Text = "ANAK";
            this.btnAnak.UseVisualStyleBackColor = false;
            this.btnAnak.Click += new System.EventHandler(this.btnAnak_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 160);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(115, 20);
            this.label6.TabIndex = 14;
            this.label6.Text = "DATA PASIEN";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 254);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(192, 20);
            this.label7.TabIndex = 15;
            this.label7.Text = "NOMOR ANTRIAN ANDA";
            // 
            // txtNoAntrian
            // 
            this.txtNoAntrian.Location = new System.Drawing.Point(50, 286);
            this.txtNoAntrian.Multiline = true;
            this.txtNoAntrian.Name = "txtNoAntrian";
            this.txtNoAntrian.ReadOnly = true;
            this.txtNoAntrian.Size = new System.Drawing.Size(368, 99);
            this.txtNoAntrian.TabIndex = 16;
            // 
            // btnCetak
            // 
            this.btnCetak.Location = new System.Drawing.Point(191, 401);
            this.btnCetak.Name = "btnCetak";
            this.btnCetak.Size = new System.Drawing.Size(75, 27);
            this.btnCetak.TabIndex = 17;
            this.btnCetak.Text = "CETAK";
            this.btnCetak.UseVisualStyleBackColor = true;
            this.btnCetak.Click += new System.EventHandler(this.btnCetak_Click);
            // 
            // btnPndftrn
            // 
            this.btnPndftrn.BackColor = System.Drawing.Color.LimeGreen;
            this.btnPndftrn.Location = new System.Drawing.Point(459, 130);
            this.btnPndftrn.Name = "btnPndftrn";
            this.btnPndftrn.Size = new System.Drawing.Size(148, 60);
            this.btnPndftrn.TabIndex = 18;
            this.btnPndftrn.Text = "PENDAFTARAN";
            this.btnPndftrn.UseVisualStyleBackColor = false;
            this.btnPndftrn.Click += new System.EventHandler(this.btnPndftrn_Click);
            // 
            // btnGizi
            // 
            this.btnGizi.BackColor = System.Drawing.Color.LimeGreen;
            this.btnGizi.Location = new System.Drawing.Point(635, 378);
            this.btnGizi.Name = "btnGizi";
            this.btnGizi.Size = new System.Drawing.Size(143, 60);
            this.btnGizi.TabIndex = 19;
            this.btnGizi.Text = "GIZI";
            this.btnGizi.UseVisualStyleBackColor = false;
            this.btnGizi.Click += new System.EventHandler(this.btnGizi_Click);
            // 
            // FormAmbilAntrean
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnGizi);
            this.Controls.Add(this.btnPndftrn);
            this.Controls.Add(this.btnCetak);
            this.Controls.Add(this.txtNoAntrian);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnAnak);
            this.Controls.Add(this.btnLansia);
            this.Controls.Add(this.btnJiwa);
            this.Controls.Add(this.btnKIA);
            this.Controls.Add(this.btnGigi);
            this.Controls.Add(this.btnUmum);
            this.Controls.Add(this.btnCariPasien);
            this.Controls.Add(this.txtNamaPasien);
            this.Controls.Add(this.txtNIKBPJS);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FormAmbilAntrean";
            this.Text = "FormAmbilAntrean";
            this.Load += new System.EventHandler(this.FormAmbilAntrean_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtNIKBPJS;
        private System.Windows.Forms.TextBox txtNamaPasien;
        private System.Windows.Forms.Button btnCariPasien;
        private System.Windows.Forms.Button btnUmum;
        private System.Windows.Forms.Button btnGigi;
        private System.Windows.Forms.Button btnKIA;
        private System.Windows.Forms.Button btnJiwa;
        private System.Windows.Forms.Button btnLansia;
        private System.Windows.Forms.Button btnAnak;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtNoAntrian;
        private System.Windows.Forms.Button btnCetak;
        private System.Windows.Forms.Button btnPndftrn;
        private System.Windows.Forms.Button btnGizi;
    }
}