namespace eczane_otomasyonu
{
    partial class FrmMain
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
            this.btnHastalar = new System.Windows.Forms.Button();
            this.btnIlaclar = new System.Windows.Forms.Button();
            this.btnRecete = new System.Windows.Forms.Button();
            this.btnRaporlar = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.btnKaydetKullanici = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnHastalar
            // 
            this.btnHastalar.Location = new System.Drawing.Point(54, 84);
            this.btnHastalar.Name = "btnHastalar";
            this.btnHastalar.Size = new System.Drawing.Size(247, 102);
            this.btnHastalar.TabIndex = 0;
            this.btnHastalar.Text = "Hastalar";
            this.btnHastalar.UseVisualStyleBackColor = true;
            this.btnHastalar.Click += new System.EventHandler(this.btnHastalar_Click);
            // 
            // btnIlaclar
            // 
            this.btnIlaclar.Location = new System.Drawing.Point(367, 84);
            this.btnIlaclar.Name = "btnIlaclar";
            this.btnIlaclar.Size = new System.Drawing.Size(247, 102);
            this.btnIlaclar.TabIndex = 1;
            this.btnIlaclar.Text = "Ilaclar";
            this.btnIlaclar.UseVisualStyleBackColor = true;
            this.btnIlaclar.Click += new System.EventHandler(this.btnIlaclar_Click);
            // 
            // btnRecete
            // 
            this.btnRecete.Location = new System.Drawing.Point(690, 84);
            this.btnRecete.Name = "btnRecete";
            this.btnRecete.Size = new System.Drawing.Size(247, 102);
            this.btnRecete.TabIndex = 2;
            this.btnRecete.Text = "Recete";
            this.btnRecete.UseVisualStyleBackColor = true;
            this.btnRecete.Click += new System.EventHandler(this.btnRecete_Click);
            // 
            // btnRaporlar
            // 
            this.btnRaporlar.Location = new System.Drawing.Point(138, 227);
            this.btnRaporlar.Name = "btnRaporlar";
            this.btnRaporlar.Size = new System.Drawing.Size(247, 80);
            this.btnRaporlar.TabIndex = 3;
            this.btnRaporlar.Text = "Raporlar";
            this.btnRaporlar.UseVisualStyleBackColor = true;
            this.btnRaporlar.Click += new System.EventHandler(this.btnRaporlar_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.Location = new System.Drawing.Point(261, 448);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(383, 70);
            this.btnCikis.TabIndex = 4;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = true;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // btnKaydetKullanici
            // 
            this.btnKaydetKullanici.Location = new System.Drawing.Point(537, 227);
            this.btnKaydetKullanici.Name = "btnKaydetKullanici";
            this.btnKaydetKullanici.Size = new System.Drawing.Size(247, 80);
            this.btnKaydetKullanici.TabIndex = 5;
            this.btnKaydetKullanici.Text = "Yeni Kullanici Kaydet";
            this.btnKaydetKullanici.UseVisualStyleBackColor = true;
            this.btnKaydetKullanici.Click += new System.EventHandler(this.btnKaydetKullanici_Click);
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1028, 613);
            this.Controls.Add(this.btnKaydetKullanici);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnRaporlar);
            this.Controls.Add(this.btnRecete);
            this.Controls.Add(this.btnIlaclar);
            this.Controls.Add(this.btnHastalar);
            this.Name = "FrmMain";
            this.Text = "FrmMain";
            this.Load += new System.EventHandler(this.FrmMain_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnHastalar;
        private System.Windows.Forms.Button btnIlaclar;
        private System.Windows.Forms.Button btnRecete;
        private System.Windows.Forms.Button btnRaporlar;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Button btnKaydetKullanici;
    }
}