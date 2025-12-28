namespace eczane_otomasyonu
{
    partial class FrmRaporlar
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
            this.dgvRapor = new System.Windows.Forms.DataGridView();
            this.btnGunSonuSP = new System.Windows.Forms.Button();
            this.btnKritikStok = new System.Windows.Forms.Button();
            this.btnGunlukReceteView = new System.Windows.Forms.Button();
            this.btnReceteToplamAdetFn = new System.Windows.Forms.Button();
            this.btnSKTYaklasan = new System.Windows.Forms.Button();
            this.btnYenile = new System.Windows.Forms.Button();
            this.btnHastaYasiRapor = new System.Windows.Forms.Button();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvRapor
            // 
            this.dgvRapor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRapor.Location = new System.Drawing.Point(-1, 271);
            this.dgvRapor.Name = "dgvRapor";
            this.dgvRapor.Size = new System.Drawing.Size(800, 180);
            this.dgvRapor.TabIndex = 0;
            // 
            // btnGunSonuSP
            // 
            this.btnGunSonuSP.Location = new System.Drawing.Point(24, 94);
            this.btnGunSonuSP.Name = "btnGunSonuSP";
            this.btnGunSonuSP.Size = new System.Drawing.Size(169, 58);
            this.btnGunSonuSP.TabIndex = 1;
            this.btnGunSonuSP.Text = "Gün Sonu";
            this.btnGunSonuSP.UseVisualStyleBackColor = true;
            // 
            // btnKritikStok
            // 
            this.btnKritikStok.Location = new System.Drawing.Point(238, 33);
            this.btnKritikStok.Name = "btnKritikStok";
            this.btnKritikStok.Size = new System.Drawing.Size(156, 58);
            this.btnKritikStok.TabIndex = 2;
            this.btnKritikStok.Text = "Kritik Stok";
            this.btnKritikStok.UseVisualStyleBackColor = true;
            this.btnKritikStok.Click += new System.EventHandler(this.btnKritikStok_Click);
            // 
            // btnGunlukReceteView
            // 
            this.btnGunlukReceteView.Location = new System.Drawing.Point(427, 33);
            this.btnGunlukReceteView.Name = "btnGunlukReceteView";
            this.btnGunlukReceteView.Size = new System.Drawing.Size(147, 58);
            this.btnGunlukReceteView.TabIndex = 4;
            this.btnGunlukReceteView.Text = "Günlük Reçete";
            this.btnGunlukReceteView.UseVisualStyleBackColor = true;
            this.btnGunlukReceteView.Click += new System.EventHandler(this.btnGunlukReceteView_Click);
            // 
            // btnReceteToplamAdetFn
            // 
            this.btnReceteToplamAdetFn.Location = new System.Drawing.Point(616, 33);
            this.btnReceteToplamAdetFn.Name = "btnReceteToplamAdetFn";
            this.btnReceteToplamAdetFn.Size = new System.Drawing.Size(137, 58);
            this.btnReceteToplamAdetFn.TabIndex = 5;
            this.btnReceteToplamAdetFn.Text = "ToplamReçeteAdeti";
            this.btnReceteToplamAdetFn.UseVisualStyleBackColor = true;
            this.btnReceteToplamAdetFn.Click += new System.EventHandler(this.btnReceteToplamAdetFn_Click);
            // 
            // btnSKTYaklasan
            // 
            this.btnSKTYaklasan.Location = new System.Drawing.Point(238, 113);
            this.btnSKTYaklasan.Name = "btnSKTYaklasan";
            this.btnSKTYaklasan.Size = new System.Drawing.Size(169, 40);
            this.btnSKTYaklasan.TabIndex = 6;
            this.btnSKTYaklasan.Text = "Yaklaşan SKT";
            this.btnSKTYaklasan.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnSKTYaklasan.UseVisualStyleBackColor = true;
            this.btnSKTYaklasan.Click += new System.EventHandler(this.btnSKTYaklasan_Click);
            // 
            // btnYenile
            // 
            this.btnYenile.Location = new System.Drawing.Point(616, 113);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(137, 44);
            this.btnYenile.TabIndex = 7;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = true;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            // 
            // btnHastaYasiRapor
            // 
            this.btnHastaYasiRapor.Location = new System.Drawing.Point(427, 113);
            this.btnHastaYasiRapor.Name = "btnHastaYasiRapor";
            this.btnHastaYasiRapor.Size = new System.Drawing.Size(156, 44);
            this.btnHastaYasiRapor.TabIndex = 8;
            this.btnHastaYasiRapor.Text = "Hasta Yaşı Raporu";
            this.btnHastaYasiRapor.UseVisualStyleBackColor = true;
            this.btnHastaYasiRapor.Click += new System.EventHandler(this.btnHastaYasiRapor_Click);
            // 
            // dtpTarih
            // 
            this.dtpTarih.Location = new System.Drawing.Point(12, 50);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(200, 20);
            this.dtpTarih.TabIndex = 3;
            this.dtpTarih.ValueChanged += new System.EventHandler(this.dtpTarih_ValueChanged);
            // 
            // FrmRaporlar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(801, 450);
            this.Controls.Add(this.btnHastaYasiRapor);
            this.Controls.Add(this.btnYenile);
            this.Controls.Add(this.btnSKTYaklasan);
            this.Controls.Add(this.btnReceteToplamAdetFn);
            this.Controls.Add(this.btnGunlukReceteView);
            this.Controls.Add(this.dtpTarih);
            this.Controls.Add(this.btnKritikStok);
            this.Controls.Add(this.btnGunSonuSP);
            this.Controls.Add(this.dgvRapor);
            this.Name = "FrmRaporlar";
            this.Text = "FrmRaporlar";
            this.Load += new System.EventHandler(this.FrmRaporlar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvRapor;
        private System.Windows.Forms.Button btnGunSonuSP;
        private System.Windows.Forms.Button btnKritikStok;
        private System.Windows.Forms.Button btnGunlukReceteView;
        private System.Windows.Forms.Button btnReceteToplamAdetFn;
        private System.Windows.Forms.Button btnSKTYaklasan;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.Button btnHastaYasiRapor;
        private System.Windows.Forms.DateTimePicker dtpTarih;
    }
}