using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace eczane_otomasyonu
{
    public partial class FrmHastalar : Form
    {
        private void TextBoxDurum(bool aktif)
        {
            txtTCNo.ReadOnly = !aktif;
            txtAdSoyad.ReadOnly = !aktif;
            txtTelefon.ReadOnly = !aktif;
            txtAdres.ReadOnly = !aktif;
            dtpDogumTarihi.Enabled = aktif;
        }

        private void Yenile()
        {
            this.hastalarTableAdapter.Fill(this.eczane_otomasyonuDataSet.Hastalar); // yenile diye fonksiyon oluşturdum ve frmhastalarda bunu çağırdım direkt gelsin diye.
        }

        public FrmHastalar()
        {
            InitializeComponent();
        }

        private void hastalarBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.hastalarBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.eczane_otomasyonuDataSet);

        }

        private void FrmHastalar_Load(object sender, EventArgs e)
        {
            Yenile();
            TextBoxDurum(false);

            toolTip1.SetToolTip(txtTCNo, "11 haneli TC Kimlik Numarası");
            toolTip1.SetToolTip(txtAdSoyad, "Hastanın adı ve soyadı");
            toolTip1.SetToolTip(dtpDogumTarihi, "Doğum tarihi seçiniz");
            toolTip1.SetToolTip(txtTelefon, "Telefon numarası");
            toolTip1.SetToolTip(txtAdres, "Hastanın açık adresi");


        }

        private void hastalarDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnYenile_Click(object sender, EventArgs e)
        { //güncel halini verir
            Yenile();
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            hastalarBindingSource.AddNew();
            TextBoxDurum(true);
            txtTCNo.Focus();

        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                // ZORUNLU ALAN KONTROLÜ (TextBox üzerinden)
                if (string.IsNullOrWhiteSpace(txtTCNo.Text))
                {
                    MessageBox.Show("TC No boş olamaz");
                    txtTCNo.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtAdSoyad.Text))
                {
                    MessageBox.Show("Ad Soyad boş olamaz");
                    txtAdSoyad.Focus();
                    return;
                }

                // TextBox → DataSet
                this.Validate();
                hastalarBindingSource.EndEdit();

                // DataSet → Veritabanı
                tableAdapterManager.UpdateAll(this.eczane_otomasyonuDataSet);

                MessageBox.Show("Kayıt kaydedildi ✅");
                Yenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (hastalarBindingSource.Current == null)
            {
                MessageBox.Show("Silmek için kayıt seç");
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Seçili hastayı silmek istiyor musun?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (onay != DialogResult.Yes) return;

            try
            {
                hastalarBindingSource.RemoveCurrent();
                this.Validate();
                hastalarBindingSource.EndEdit();
                tableAdapterManager.UpdateAll(this.eczane_otomasyonuDataSet);

                MessageBox.Show("Hasta silindi");
                Yenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtpDogumTarihi_TextChanged(object sender, EventArgs e)
        {

        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }
    }
}

