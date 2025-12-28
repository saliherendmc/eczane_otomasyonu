namespace eczane_otomasyonu
{
    partial class FrmIlaclar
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtBarkod = new System.Windows.Forms.TextBox();
            this.txtIlacAdi = new System.Windows.Forms.TextBox();
            this.txtDoz = new System.Windows.Forms.TextBox();
            this.nudStok = new System.Windows.Forms.NumericUpDown();
            this.nudKullanimGun = new System.Windows.Forms.NumericUpDown();
            this.dtpSKT = new System.Windows.Forms.DateTimePicker();
            this.ilaclarDataGridView = new System.Windows.Forms.DataGridView();
            this.ılacIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.barkodDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ılacAdiDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dozBilgisiDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stokMiktarDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kritikStokSeviyesiDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.varsayilanKullanimSuresiGunDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ılaclarBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.eczaneotomasyonuDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.eczane_otomasyonuDataSet = new eczane_otomasyonu.eczane_otomasyonuDataSet();
            this.ilaclarTableAdapter = new eczane_otomasyonu.eczane_otomasyonuDataSetTableAdapters.IlaclarTableAdapter();
            this.btnYeni = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnYenile = new System.Windows.Forms.Button();
            this.ilaclarBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tableAdapterManager = new eczane_otomasyonu.eczane_otomasyonuDataSetTableAdapters.TableAdapterManager();
            this.label7 = new System.Windows.Forms.Label();
            this.txtKritikStok = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudStok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKullanimGun)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ilaclarDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ılaclarBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.eczaneotomasyonuDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.eczane_otomasyonuDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ilaclarBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(35, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Barkod";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(35, 66);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Ilac Adi";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(35, 98);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(39, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "Doz";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(35, 135);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(99, 18);
            this.label4.TabIndex = 3;
            this.label4.Text = "Stok Miktari";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(35, 173);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(164, 18);
            this.label5.TabIndex = 4;
            this.label5.Text = "Kullanim Süresi(gün)";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(23, 263);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(159, 18);
            this.label6.TabIndex = 5;
            this.label6.Text = "Son Kullanma Tarihi";
            // 
            // txtBarkod
            // 
            this.txtBarkod.Location = new System.Drawing.Point(200, 38);
            this.txtBarkod.Name = "txtBarkod";
            this.txtBarkod.Size = new System.Drawing.Size(100, 20);
            this.txtBarkod.TabIndex = 6;
            // 
            // txtIlacAdi
            // 
            this.txtIlacAdi.Location = new System.Drawing.Point(200, 63);
            this.txtIlacAdi.Name = "txtIlacAdi";
            this.txtIlacAdi.Size = new System.Drawing.Size(100, 20);
            this.txtIlacAdi.TabIndex = 7;
            // 
            // txtDoz
            // 
            this.txtDoz.Location = new System.Drawing.Point(200, 95);
            this.txtDoz.Name = "txtDoz";
            this.txtDoz.Size = new System.Drawing.Size(100, 20);
            this.txtDoz.TabIndex = 8;
            // 
            // nudStok
            // 
            this.nudStok.Location = new System.Drawing.Point(200, 132);
            this.nudStok.Name = "nudStok";
            this.nudStok.Size = new System.Drawing.Size(120, 20);
            this.nudStok.TabIndex = 9;
            // 
            // nudKullanimGun
            // 
            this.nudKullanimGun.Location = new System.Drawing.Point(206, 170);
            this.nudKullanimGun.Name = "nudKullanimGun";
            this.nudKullanimGun.Size = new System.Drawing.Size(120, 20);
            this.nudKullanimGun.TabIndex = 10;
            // 
            // dtpSKT
            // 
            this.dtpSKT.Location = new System.Drawing.Point(222, 261);
            this.dtpSKT.Name = "dtpSKT";
            this.dtpSKT.Size = new System.Drawing.Size(200, 20);
            this.dtpSKT.TabIndex = 11;
            // 
            // ilaclarDataGridView
            // 
            this.ilaclarDataGridView.AutoGenerateColumns = false;
            this.ilaclarDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ilaclarDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ılacIDDataGridViewTextBoxColumn,
            this.barkodDataGridViewTextBoxColumn,
            this.ılacAdiDataGridViewTextBoxColumn,
            this.dozBilgisiDataGridViewTextBoxColumn,
            this.stokMiktarDataGridViewTextBoxColumn,
            this.kritikStokSeviyesiDataGridViewTextBoxColumn,
            this.varsayilanKullanimSuresiGunDataGridViewTextBoxColumn});
            this.ilaclarDataGridView.DataSource = this.ılaclarBindingSource;
            this.ilaclarDataGridView.Location = new System.Drawing.Point(0, 308);
            this.ilaclarDataGridView.Name = "ilaclarDataGridView";
            this.ilaclarDataGridView.Size = new System.Drawing.Size(805, 220);
            this.ilaclarDataGridView.TabIndex = 12;
            this.ilaclarDataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ilaclarDataGridView_CellClick);
            // 
            // ılacIDDataGridViewTextBoxColumn
            // 
            this.ılacIDDataGridViewTextBoxColumn.DataPropertyName = "IlacID";
            this.ılacIDDataGridViewTextBoxColumn.HeaderText = "IlacID";
            this.ılacIDDataGridViewTextBoxColumn.Name = "ılacIDDataGridViewTextBoxColumn";
            this.ılacIDDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // barkodDataGridViewTextBoxColumn
            // 
            this.barkodDataGridViewTextBoxColumn.DataPropertyName = "Barkod";
            this.barkodDataGridViewTextBoxColumn.HeaderText = "Barkod";
            this.barkodDataGridViewTextBoxColumn.Name = "barkodDataGridViewTextBoxColumn";
            // 
            // ılacAdiDataGridViewTextBoxColumn
            // 
            this.ılacAdiDataGridViewTextBoxColumn.DataPropertyName = "IlacAdi";
            this.ılacAdiDataGridViewTextBoxColumn.HeaderText = "IlacAdi";
            this.ılacAdiDataGridViewTextBoxColumn.Name = "ılacAdiDataGridViewTextBoxColumn";
            // 
            // dozBilgisiDataGridViewTextBoxColumn
            // 
            this.dozBilgisiDataGridViewTextBoxColumn.DataPropertyName = "DozBilgisi";
            this.dozBilgisiDataGridViewTextBoxColumn.HeaderText = "DozBilgisi";
            this.dozBilgisiDataGridViewTextBoxColumn.Name = "dozBilgisiDataGridViewTextBoxColumn";
            // 
            // stokMiktarDataGridViewTextBoxColumn
            // 
            this.stokMiktarDataGridViewTextBoxColumn.DataPropertyName = "StokMiktar";
            this.stokMiktarDataGridViewTextBoxColumn.HeaderText = "StokMiktar";
            this.stokMiktarDataGridViewTextBoxColumn.Name = "stokMiktarDataGridViewTextBoxColumn";
            // 
            // kritikStokSeviyesiDataGridViewTextBoxColumn
            // 
            this.kritikStokSeviyesiDataGridViewTextBoxColumn.DataPropertyName = "KritikStokSeviyesi";
            this.kritikStokSeviyesiDataGridViewTextBoxColumn.HeaderText = "KritikStokSeviyesi";
            this.kritikStokSeviyesiDataGridViewTextBoxColumn.Name = "kritikStokSeviyesiDataGridViewTextBoxColumn";
            // 
            // varsayilanKullanimSuresiGunDataGridViewTextBoxColumn
            // 
            this.varsayilanKullanimSuresiGunDataGridViewTextBoxColumn.DataPropertyName = "VarsayilanKullanimSuresiGun";
            this.varsayilanKullanimSuresiGunDataGridViewTextBoxColumn.HeaderText = "VarsayilanKullanimSuresiGun";
            this.varsayilanKullanimSuresiGunDataGridViewTextBoxColumn.Name = "varsayilanKullanimSuresiGunDataGridViewTextBoxColumn";
            // 
            // ılaclarBindingSource
            // 
            this.ılaclarBindingSource.DataMember = "Ilaclar";
            this.ılaclarBindingSource.DataSource = this.eczaneotomasyonuDataSetBindingSource;
            // 
            // eczaneotomasyonuDataSetBindingSource
            // 
            this.eczaneotomasyonuDataSetBindingSource.DataSource = this.eczane_otomasyonuDataSet;
            this.eczaneotomasyonuDataSetBindingSource.Position = 0;
            // 
            // eczane_otomasyonuDataSet
            // 
            this.eczane_otomasyonuDataSet.DataSetName = "eczane_otomasyonuDataSet";
            this.eczane_otomasyonuDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // ilaclarTableAdapter
            // 
            this.ilaclarTableAdapter.ClearBeforeFill = true;
            // 
            // btnYeni
            // 
            this.btnYeni.Location = new System.Drawing.Point(376, 38);
            this.btnYeni.Name = "btnYeni";
            this.btnYeni.Size = new System.Drawing.Size(207, 23);
            this.btnYeni.TabIndex = 13;
            this.btnYeni.Text = "Yeni";
            this.btnYeni.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(376, 98);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(207, 23);
            this.btnKaydet.TabIndex = 14;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = true;
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnSil.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnSil.Location = new System.Drawing.Point(376, 154);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(207, 23);
            this.btnSil.TabIndex = 15;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click_1);
            // 
            // btnYenile
            // 
            this.btnYenile.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnYenile.Location = new System.Drawing.Point(623, 98);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(139, 23);
            this.btnYenile.TabIndex = 16;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = false;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click_1);
            // 
            // ilaclarBindingSource
            // 
            this.ilaclarBindingSource.DataMember = "Ilaclar";
            this.ilaclarBindingSource.DataSource = this.eczane_otomasyonuDataSet;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.HastalarTableAdapter = null;
            this.tableAdapterManager.IlaclarTableAdapter = this.ilaclarTableAdapter;
            this.tableAdapterManager.KullanicilarTableAdapter = null;
            this.tableAdapterManager.ReceteDetayTableAdapter = null;
            this.tableAdapterManager.RecetelerTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = eczane_otomasyonu.eczane_otomasyonuDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.UyarilarTableAdapter = null;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.Location = new System.Drawing.Point(35, 218);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(144, 18);
            this.label7.TabIndex = 17;
            this.label7.Text = "KritikStokSeviyesi";
            // 
            // txtKritikStok
            // 
            this.txtKritikStok.Location = new System.Drawing.Point(206, 216);
            this.txtKritikStok.Name = "txtKritikStok";
            this.txtKritikStok.Size = new System.Drawing.Size(114, 20);
            this.txtKritikStok.TabIndex = 18;
            // 
            // FrmIlaclar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 525);
            this.Controls.Add(this.txtKritikStok);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnYenile);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnYeni);
            this.Controls.Add(this.ilaclarDataGridView);
            this.Controls.Add(this.dtpSKT);
            this.Controls.Add(this.nudKullanimGun);
            this.Controls.Add(this.nudStok);
            this.Controls.Add(this.txtDoz);
            this.Controls.Add(this.txtIlacAdi);
            this.Controls.Add(this.txtBarkod);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FrmIlaclar";
            this.Text = "FrmIlaclar";
            this.Load += new System.EventHandler(this.FrmIlaclar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudStok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKullanimGun)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ilaclarDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ılaclarBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.eczaneotomasyonuDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.eczane_otomasyonuDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ilaclarBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtBarkod;
        private System.Windows.Forms.TextBox txtIlacAdi;
        private System.Windows.Forms.TextBox txtDoz;
        private System.Windows.Forms.NumericUpDown nudStok;
        private System.Windows.Forms.NumericUpDown nudKullanimGun;
        private System.Windows.Forms.DateTimePicker dtpSKT;
        private System.Windows.Forms.DataGridView ilaclarDataGridView;
        private System.Windows.Forms.BindingSource eczaneotomasyonuDataSetBindingSource;
        private eczane_otomasyonuDataSet eczane_otomasyonuDataSet;
        private System.Windows.Forms.BindingSource ılaclarBindingSource;
        private eczane_otomasyonuDataSetTableAdapters.IlaclarTableAdapter ilaclarTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn ılacIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn barkodDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ılacAdiDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dozBilgisiDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn stokMiktarDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn kritikStokSeviyesiDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn varsayilanKullanimSuresiGunDataGridViewTextBoxColumn;
        private System.Windows.Forms.Button btnYeni;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.BindingSource ilaclarBindingSource;
        private eczane_otomasyonuDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtKritikStok;
    }
}