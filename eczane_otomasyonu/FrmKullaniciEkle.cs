using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;

namespace eczane_otomasyonu
{
    public partial class FrmKullaniciEkle : Form
    {
        public FrmKullaniciEkle()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtAdSoyad_TextChanged(object sender, EventArgs e)
        {

        }

        private void FrmKullaniciEkle_Load(object sender, EventArgs e)
        {
            cmbRol.Items.Clear();
            cmbRol.Items.Add("Sahip");
            cmbRol.Items.Add("Eczaci");
            cmbRol.Items.Add("Personel");
            cmbRol.SelectedIndex = 2; // varsayılan Personel
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string kadi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();
            string adsoyad = txtAdSoyad.Text.Trim();
            string rol = cmbRol.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(kadi) ||
                string.IsNullOrWhiteSpace(sifre) ||
                string.IsNullOrWhiteSpace(adsoyad) ||
                string.IsNullOrWhiteSpace(rol))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            try
            {
                string cs = ConfigurationManager.ConnectionStrings["eczane"].ConnectionString;

                using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand(@"
INSERT INTO dbo.Kullanicilar (KullaniciAdi, Sifre, AdSoyad, Rol)
VALUES (LTRIM(RTRIM(@k)), LTRIM(RTRIM(@s)), @a, @r);", con))
                {
                    cmd.Parameters.AddWithValue("@k", kadi);
                    cmd.Parameters.AddWithValue("@s", sifre);
                    cmd.Parameters.AddWithValue("@a", adsoyad);
                    cmd.Parameters.AddWithValue("@r", rol);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Kullanıcı başarıyla eklendi.");
                this.Close();
            }
            catch (SqlException ex)
            {
                //  → UNIQUE constraint ihlali (aynı kullanıcı adı)
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    MessageBox.Show("Bu kullanıcı adı zaten mevcut. Lütfen farklı bir kullanıcı adı girin.");
                }
                else
                {
                    MessageBox.Show("Veritabanı hatası: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }

        }
    }
}
