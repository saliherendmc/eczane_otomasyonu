using System;
using System.Windows.Forms;

namespace eczane_otomasyonu
{
    public partial class FrmMain : Form
    {
        private readonly int _kullaniciId;
        private readonly string _rol;

        // ✅ Eski kullanım varsa kalsın (rol bilinmiyorsa varsayılan Personel)
        public FrmMain(int kullaniciId) : this(kullaniciId, "Personel")
        {
        }

        // ✅ Yeni kullanım: Login'den hem ID hem Rol gelir
        public FrmMain(int kullaniciId, string rol)
        {
            InitializeComponent();
            _kullaniciId = kullaniciId;
            _rol = (rol ?? "Personel").Trim(); // null gelirse Personel
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            // İstersen ekranda göstermek için label varsa:
            // lblAktifKullanici.Text = $"{_kullaniciId} ({_rol})";

            if (_rol == "Sahip")
            {
                btnHastalar.Enabled = true;
                btnIlaclar.Enabled = true;
                btnRecete.Enabled = true;
                btnRaporlar.Enabled = true;
            }
            else if (_rol == "Eczaci")
            {
                btnHastalar.Enabled = true;
                btnRecete.Enabled = true;
                btnRaporlar.Enabled = true;

                btnIlaclar.Enabled = false; // ilaç yönetimi sadece sahip
            }
            else // Personel
            {
                btnHastalar.Enabled = true;
                btnRaporlar.Enabled = true;

                btnIlaclar.Enabled = false;
                btnRecete.Enabled = false; // personel reçete yazamasın
            }
            btnKaydetKullanici.Enabled = (_rol == "Sahip");
        }

        // ✅ Reçete formunu açan ortak fonksiyon
        private void ReceteFormunuAc()
        {
            var frm = new FrmRecete(_kullaniciId);
            frm.Show();
        }

        private void btnReceteFormAc_Click(object sender, EventArgs e)
        {
            // Personel reçete açamasın
            if (_rol == "Personel")
            {
                MessageBox.Show("Reçete işlemleri için yetkiniz yok.");
                return;
            }
            ReceteFormunuAc();
        }

        private void btnRecete_Click(object sender, EventArgs e)
        {
            // Personel reçete açamasın
            if (_rol == "Personel")
            {
                MessageBox.Show("Reçete işlemleri için yetkiniz yok.");
                return;
            }
            ReceteFormunuAc();
        }

        private void btnIlaclar_Click(object sender, EventArgs e)
        {
            // İlaç yönetimi sadece Sahip
            if (_rol != "Sahip")
            {
                MessageBox.Show("İlaç işlemleri sadece SAHİP yetkisindedir.");
                return;
            }
            new FrmIlaclar().Show();
        }

        private void btnHastalar_Click(object sender, EventArgs e)
        {
            new FrmHastalar().Show();
        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            new FrmRaporlar().Show();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnKaydetKullanici_Click(object sender, EventArgs e)
        {
            

            if (_rol != "Sahip")
            {
                MessageBox.Show("Kullanıcı ekleme işlemini sadece SAHİP yapabilir.");
                return;
            }
           

            new FrmKullaniciEkle().ShowDialog();
        }

    }
}
