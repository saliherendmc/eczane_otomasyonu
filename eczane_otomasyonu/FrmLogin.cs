using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace eczane_otomasyonu
{
    public partial class FrmLogin : Form
    {
        private readonly string _cs =
            ConfigurationManager.ConnectionStrings["eczane"].ConnectionString;

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            // İstersen başlangıçta imleç kullanıcı adına gelsin:
            txtKullaniciAdi.Focus();
        }

        // ✅ Designer'da buton click'i buna bağlı olmalı: btnGiris_Click
        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kadi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (string.IsNullOrWhiteSpace(kadi) || string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş olamaz!");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(_cs))
                using (SqlCommand cmd = new SqlCommand(@"
SELECT KullaniciID, Rol
FROM dbo.Kullanicilar
WHERE LTRIM(RTRIM(KullaniciAdi)) = LTRIM(RTRIM(@k))
  AND LTRIM(RTRIM(Sifre))        = LTRIM(RTRIM(@s));", con))
                {
                    cmd.Parameters.AddWithValue("@k", kadi);
                    cmd.Parameters.AddWithValue("@s", sifre);

                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            int kullaniciId = Convert.ToInt32(dr["KullaniciID"]);
                            string rol = dr["Rol"].ToString();

                            //  BİLGİ MESAJI
                            MessageBox.Show($"Hoş geldiniz!\nRolünüz: {rol}",
                                            "Giriş Başarılı",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Information);

                            // Ana formu aç
                            FrmMain frm = new FrmMain(kullaniciId, rol);
                            frm.FormClosed += (s, args) => this.Close();
                            frm.Show();
                            this.Hide();

                        }
                        else
                        {
                            MessageBox.Show("Kullanıcı adı veya şifre yanlış!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giriş sırasında hata: " + ex.Message);
            }
        }
    }
}
