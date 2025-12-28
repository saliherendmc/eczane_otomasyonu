using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace eczane_otomasyonu
{
    public partial class FrmRaporlar : Form
    {
        private readonly string _cs = ConfigurationManager.ConnectionStrings["eczane"].ConnectionString;

        public FrmRaporlar()
        {
            InitializeComponent();
        }

        private void FrmRaporlar_Load(object sender, EventArgs e)
        {
            dtpTarih.Value = DateTime.Today;

            dgvRapor.AllowUserToAddRows = false;
            dgvRapor.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRapor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRapor.EditMode = DataGridViewEditMode.EditOnEnter;

            // Eventleri 1 kez bağla
           
            btnGunSonuSP.Click -= btnGunSonuSP_Click;
            btnGunSonuSP.Click += btnGunSonuSP_Click;

            // Açılışta günlük reçete view
            GunlukReceteViewGetir();
        }

        // ----------------------------
        // ORTAK: Grid doldurma helper
        // ----------------------------
        private void GridDoldur(string sql, Action<SqlCommand> paramSetter = null, CommandType type = CommandType.Text)
        {
            using (var con = new SqlConnection(_cs))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.CommandType = type;
                paramSetter?.Invoke(cmd);

                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvRapor.DataSource = dt;
                }
            }
        }

        // ----------------------------
        // 1) VIEW: Günlük Reçete
        // ----------------------------
        private void GunlukReceteViewGetir()
        {
            try
            {
                GridDoldur(@"SELECT * FROM dbo.vw_GunlukReceteRaporu ORDER BY 1 DESC;");
                GridSadeceOkuModu();
                
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "SQL Hatası (View)",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGunlukReceteView_Click(object sender, EventArgs e)
        {
            GunlukReceteViewGetir();
        }

        // ----------------------------
        // 2) SP: Gün Sonu
        // ----------------------------
        private void btnGunSonuSP_Click(object sender, EventArgs e)
        {
            try
            {
                GridDoldur("dbo.sp_GunSonuRaporu",
                    p => p.Parameters.Add("@Tarih", SqlDbType.Date).Value = dtpTarih.Value.Date,
                    CommandType.StoredProcedure);

                GridSadeceOkuModu();
                
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "SQL Hatası (Gün Sonu)",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            

        }

        // ----------------------------
        // 3) FUNCTION: Reçete Toplam Adet
        // ----------------------------
        private void btnReceteToplamAdetFn_Click(object sender, EventArgs e)
        {
            try
            {
                GridDoldur(@"
SELECT 
    r.ReceteID,
    h.AdSoyad AS Hasta,
    r.ReceteTarihi,
    dbo.fn_receteToplamAdet(r.ReceteID) AS ToplamAdet
FROM dbo.Receteler r
JOIN dbo.Hastalar h ON h.HastaID = r.HastaID
ORDER BY r.ReceteID DESC;");

                GridSadeceOkuModu();
               
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "SQL Hatası (fn_receteToplamAdet)",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ----------------------------
        // 4) Kritik stok
        // ----------------------------
        private void btnKritikStok_Click(object sender, EventArgs e)
        {
            try
            {
                GridDoldur(@"
SELECT 
    IlacID, Barkod, IlacAdi, DozBilgisi,
    StokMiktar, KritikStokSeviyesi
FROM dbo.Ilaclar
WHERE StokMiktar <= KritikStokSeviyesi
ORDER BY StokMiktar ASC;");

                GridSadeceOkuModu();
                
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "SQL Hatası (Kritik Stok)",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ----------------------------
        // 5) Yaklaşan SKT (30 gün)
        // ----------------------------
        private void btnSKTYaklasan_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime bas = DateTime.Today;
                DateTime bit = DateTime.Today.AddDays(30);

                GridDoldur(@"
SELECT 
    IlacID, Barkod, IlacAdi, DozBilgisi,
    SonKullanmaTarihi, StokMiktar
FROM dbo.Ilaclar
WHERE SonKullanmaTarihi IS NOT NULL
  AND SonKullanmaTarihi BETWEEN @Bas AND @Bit
ORDER BY SonKullanmaTarihi ASC;",
                    p =>
                    {
                        p.Parameters.Add("@Bas", SqlDbType.Date).Value = bas.Date;
                        p.Parameters.Add("@Bit", SqlDbType.Date).Value = bit.Date;
                    });

                GridSadeceOkuModu();
                
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "SQL Hatası (SKT)",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ----------------------------
        // 6) Yenile
        // ----------------------------
        private void btnYenile_Click(object sender, EventArgs e)
        {
            GunlukReceteViewGetir();
        }

        // ----------------------------
        // 7) Hasta yaş raporu (fn_HastaYasi)
        // ----------------------------
        private void btnHastaYasiRapor_Click(object sender, EventArgs e)
        {
            try
            {
                GridDoldur(@"
SELECT
    h.HastaID,
    h.AdSoyad AS Hasta,
    h.DogumTarihi,
    dbo.fn_HastaYasi(h.DogumTarihi) AS Yas
FROM dbo.Hastalar h
WHERE h.DogumTarihi IS NOT NULL
ORDER BY Yas DESC;");

                GridSadeceOkuModu();
                
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "SQL Hatası (fn_HastaYasi)",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ----------------------------
        // 8) Uyarılar (OkunduMu çalışır)
        // ----------------------------
       
        private void GridSadeceOkuModu()
        {
            // Diğer raporlarda checkbox falan yok, her şey sadece okunur
            dgvRapor.ReadOnly = true;
            foreach (DataGridViewColumn c in dgvRapor.Columns)
                c.ReadOnly = true;
        }

        
        
     
        private void dtpTarih_ValueChanged(object sender, EventArgs e)
        {

        }

      
    }
}
