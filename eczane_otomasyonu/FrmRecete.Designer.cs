namespace eczane_otomasyonu
{
    partial class FrmRecete
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.cmbHasta = new System.Windows.Forms.ComboBox();
            this.dtpReceteTarih = new System.Windows.Forms.DateTimePicker();
            this.btnReceteOlustur = new System.Windows.Forms.Button();
            this.cmbIlac = new System.Windows.Forms.ComboBox();
            this.nudGun = new System.Windows.Forms.NumericUpDown();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.btnDetayEkle = new System.Windows.Forms.Button();
            this.dgvDetay = new System.Windows.Forms.DataGridView();
            this.btnDetaySil = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Gun = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.DetayYenile = new System.Windows.Forms.Button();
            this.dgvReceteler = new System.Windows.Forms.DataGridView();
            this.btnAnaMenu = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudGun)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReceteler)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbHasta
            // 
            this.cmbHasta.FormattingEnabled = true;
            this.cmbHasta.Location = new System.Drawing.Point(91, 19);
            this.cmbHasta.Name = "cmbHasta";
            this.cmbHasta.Size = new System.Drawing.Size(121, 21);
            this.cmbHasta.TabIndex = 0;
            // 
            // dtpReceteTarih
            // 
            this.dtpReceteTarih.Location = new System.Drawing.Point(103, 153);
            this.dtpReceteTarih.Name = "dtpReceteTarih";
            this.dtpReceteTarih.Size = new System.Drawing.Size(151, 20);
            this.dtpReceteTarih.TabIndex = 1;
            // 
            // btnReceteOlustur
            // 
            this.btnReceteOlustur.Location = new System.Drawing.Point(314, 19);
            this.btnReceteOlustur.Name = "btnReceteOlustur";
            this.btnReceteOlustur.Size = new System.Drawing.Size(277, 23);
            this.btnReceteOlustur.TabIndex = 2;
            this.btnReceteOlustur.Text = "ReceteOlustur";
            this.btnReceteOlustur.UseVisualStyleBackColor = true;
            this.btnReceteOlustur.Click += new System.EventHandler(this.btnReceteOlustur_Click);
            // 
            // cmbIlac
            // 
            this.cmbIlac.FormattingEnabled = true;
            this.cmbIlac.Location = new System.Drawing.Point(91, 54);
            this.cmbIlac.Name = "cmbIlac";
            this.cmbIlac.Size = new System.Drawing.Size(204, 21);
            this.cmbIlac.TabIndex = 3;
            // 
            // nudGun
            // 
            this.nudGun.Location = new System.Drawing.Point(91, 116);
            this.nudGun.Name = "nudGun";
            this.nudGun.Size = new System.Drawing.Size(200, 20);
            this.nudGun.TabIndex = 4;
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Location = new System.Drawing.Point(91, 90);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(200, 20);
            this.dtpBaslangic.TabIndex = 5;
            // 
            // btnDetayEkle
            // 
            this.btnDetayEkle.Location = new System.Drawing.Point(314, 87);
            this.btnDetayEkle.Name = "btnDetayEkle";
            this.btnDetayEkle.Size = new System.Drawing.Size(277, 23);
            this.btnDetayEkle.TabIndex = 6;
            this.btnDetayEkle.Text = "DetayEkle";
            this.btnDetayEkle.UseVisualStyleBackColor = true;
            this.btnDetayEkle.Click += new System.EventHandler(this.btnDetayEkle_Click);
            // 
            // dgvDetay
            // 
            this.dgvDetay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetay.Location = new System.Drawing.Point(112, 322);
            this.dgvDetay.Name = "dgvDetay";
            this.dgvDetay.Size = new System.Drawing.Size(707, 133);
            this.dgvDetay.TabIndex = 7;
            // 
            // btnDetaySil
            // 
            this.btnDetaySil.Location = new System.Drawing.Point(314, 149);
            this.btnDetaySil.Name = "btnDetaySil";
            this.btnDetaySil.Size = new System.Drawing.Size(277, 23);
            this.btnDetaySil.TabIndex = 8;
            this.btnDetaySil.Text = "DetaySil";
            this.btnDetaySil.UseVisualStyleBackColor = true;
            this.btnDetaySil.Click += new System.EventHandler(this.btnDetaySil_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(12, 19);
            this.label1.Name = "label1";
            this.label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.label1.Size = new System.Drawing.Size(61, 15);
            this.label1.TabIndex = 9;
            this.label1.Text = "Hastalar";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(12, 157);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 15);
            this.label2.TabIndex = 10;
            this.label2.Text = "ReceteTarih";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(14, 54);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 16);
            this.label3.TabIndex = 11;
            this.label3.Text = "Ilac Adi";
            // 
            // Gun
            // 
            this.Gun.AutoSize = true;
            this.Gun.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Gun.Location = new System.Drawing.Point(30, 120);
            this.Gun.Name = "Gun";
            this.Gun.Size = new System.Drawing.Size(34, 16);
            this.Gun.TabIndex = 12;
            this.Gun.Text = "Gün";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(12, 90);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 16);
            this.label4.TabIndex = 13;
            this.label4.Text = "Baslangic";
            // 
            // DetayYenile
            // 
            this.DetayYenile.Location = new System.Drawing.Point(624, 54);
            this.DetayYenile.Name = "DetayYenile";
            this.DetayYenile.Size = new System.Drawing.Size(161, 23);
            this.DetayYenile.TabIndex = 14;
            this.DetayYenile.Text = "Yenile";
            this.DetayYenile.UseVisualStyleBackColor = true;
            this.DetayYenile.Click += new System.EventHandler(this.DetayYenile_Click);
            // 
            // dgvReceteler
            // 
            this.dgvReceteler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReceteler.Location = new System.Drawing.Point(112, 204);
            this.dgvReceteler.Name = "dgvReceteler";
            this.dgvReceteler.Size = new System.Drawing.Size(707, 112);
            this.dgvReceteler.TabIndex = 15;
            // 
            // btnAnaMenu
            // 
            this.btnAnaMenu.Location = new System.Drawing.Point(624, 120);
            this.btnAnaMenu.Name = "btnAnaMenu";
            this.btnAnaMenu.Size = new System.Drawing.Size(161, 23);
            this.btnAnaMenu.TabIndex = 16;
            this.btnAnaMenu.Text = "Ana Menüye Dön";
            this.btnAnaMenu.UseVisualStyleBackColor = true;
            this.btnAnaMenu.Click += new System.EventHandler(this.btnAnaMenu_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(8, 366);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(98, 13);
            this.label5.TabIndex = 17;
            this.label5.Text = "ReceteDetayları";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(12, 249);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(72, 13);
            this.label6.TabIndex = 18;
            this.label6.Text = "ReceteBilgi";
            // 
            // FrmRecete
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(823, 450);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnAnaMenu);
            this.Controls.Add(this.dgvReceteler);
            this.Controls.Add(this.DetayYenile);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.Gun);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnDetaySil);
            this.Controls.Add(this.dgvDetay);
            this.Controls.Add(this.btnDetayEkle);
            this.Controls.Add(this.dtpBaslangic);
            this.Controls.Add(this.nudGun);
            this.Controls.Add(this.cmbIlac);
            this.Controls.Add(this.btnReceteOlustur);
            this.Controls.Add(this.dtpReceteTarih);
            this.Controls.Add(this.cmbHasta);
            this.Name = "FrmRecete";
            this.Text = "FrmRecete";
            this.Load += new System.EventHandler(this.FrmRecete_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudGun)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReceteler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbHasta;
        private System.Windows.Forms.DateTimePicker dtpReceteTarih;
        private System.Windows.Forms.Button btnReceteOlustur;
        private System.Windows.Forms.ComboBox cmbIlac;
        private System.Windows.Forms.NumericUpDown nudGun;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.Button btnDetayEkle;
        private System.Windows.Forms.DataGridView dgvDetay;
        private System.Windows.Forms.Button btnDetaySil;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label Gun;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button DetayYenile;
        private System.Windows.Forms.DataGridView dgvReceteler;
        private System.Windows.Forms.Button btnAnaMenu;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
    }
}
