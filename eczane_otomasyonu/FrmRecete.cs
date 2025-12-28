using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace eczane_otomasyonu
{
    public partial class FrmRecete : Form
    {
        private readonly string _cs = ConfigurationManager.ConnectionStrings["eczane"].ConnectionString;

        private int _receteId = -1;
        private readonly int _kullaniciId;

        public FrmRecete(int kullaniciId)
        {
            InitializeComponent();
            _kullaniciId = kullaniciId;
        }

        private void FrmRecete_Load(object sender, EventArgs e)
        {
            HastalariDoldur();
            IlaclariDoldur();

            dtpReceteTarih.Value = DateTime.Today;
            dtpBaslangic.Value = DateTime.Today;

            nudGun.Minimum = 1;
            nudGun.Maximum = 365;
            nudGun.Value = 10;

            // Üst grid ayarları
            dgvReceteler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReceteler.MultiSelect = false;
            dgvReceteler.ReadOnly = true;
            dgvReceteler.AllowUserToAddRows = false;

            // Alt grid ayarları
            dgvDetay.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetay.MultiSelect = false;
            dgvDetay.ReadOnly = true;
            dgvDetay.AllowUserToAddRows = false;

            dgvReceteler.SelectionChanged -= dgvReceteler_SelectionChanged;
            dgvReceteler.SelectionChanged += dgvReceteler_SelectionChanged;

            ReceteleriListele(autoselectFirst: true);

            // ilk açılışta buton durumları
            SetDetayButtonsEnabled(_receteId > 0);
        }

        private void SetDetayButtonsEnabled(bool enabled)
        {
            btnDetayEkle.Enabled = enabled;
            btnDetaySil.Enabled = enabled;
        }

        private void HastalariDoldur()
        {
            using (var con = new SqlConnection(_cs))
            using (var da = new SqlDataAdapter("SELECT HastaID, AdSoyad FROM dbo.Hastalar ORDER BY AdSoyad", con))
            {
                var dt = new DataTable();
                da.Fill(dt);

                cmbHasta.DisplayMember = "AdSoyad";
                cmbHasta.ValueMember = "HastaID";
                cmbHasta.DataSource = dt;
            }
        }

        private void IlaclariDoldur()
        {
            using (var con = new SqlConnection(_cs))
            using (var da = new SqlDataAdapter("SELECT IlacID, IlacAdi FROM dbo.Ilaclar ORDER BY IlacAdi", con))
            {
                var dt = new DataTable();
                da.Fill(dt);

                cmbIlac.DisplayMember = "IlacAdi";
                cmbIlac.ValueMember = "IlacID";
                cmbIlac.DataSource = dt;
            }
        }

        private void ReceteleriListele(bool autoselectFirst)
        {
            try
            {
                using (var con = new SqlConnection(_cs))
                using (var da = new SqlDataAdapter(@"
SELECT 
    r.ReceteID,
    h.AdSoyad AS Hasta,
    r.ReceteTarihi
FROM dbo.Receteler r
JOIN dbo.Hastalar h ON h.HastaID = r.HastaID
WHERE r.KullaniciID = @KullaniciID
ORDER BY r.ReceteID DESC;", con))
                {
                    da.SelectCommand.Parameters.Add("@KullaniciID", SqlDbType.Int).Value = _kullaniciId;

                    var dt = new DataTable();
                    da.Fill(dt);

                    dgvReceteler.AutoGenerateColumns = true;
                    dgvReceteler.DataSource = dt;

                    if (dgvReceteler.Columns.Contains("ReceteID"))
                        dgvReceteler.Columns["ReceteID"].HeaderText = "Reçete No";
                    if (dgvReceteler.Columns.Contains("Hasta"))
                        dgvReceteler.Columns["Hasta"].HeaderText = "Hasta";
                    if (dgvReceteler.Columns.Contains("ReceteTarihi"))
                        dgvReceteler.Columns["ReceteTarihi"].HeaderText = "Tarih";
                }

                // hiç reçete yoksa
                if (dgvReceteler.Rows.Count == 0)
                {
                    _receteId = -1;
                    dgvDetay.DataSource = null;
                    SetDetayButtonsEnabled(false);
                    return;
                }

                // otomatik ilk satırı seç
                if (autoselectFirst)
                {
                    dgvReceteler.ClearSelection();
                    dgvReceteler.Rows[0].Selected = true;
                    dgvReceteler.CurrentCell = dgvReceteler.Rows[0].Cells["ReceteID"];
                    // SelectionChanged tetiklenir => DetaylariListele
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Reçeteler Listelenemedi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DetaylariListele()
        {
            if (_receteId <= 0)
            {
                dgvDetay.DataSource = null;
                return;
            }

            try
            {
                using (var con = new SqlConnection(_cs))
                using (var da = new SqlDataAdapter(@"
SELECT 
    rd.ReceteDetayID,
    i.IlacAdi,
    rd.BaslangicTarihi,
    rd.KullanimSuresiGun,
    rd.Adet
FROM dbo.ReceteDetay rd
JOIN dbo.Ilaclar i ON i.IlacID = rd.IlacID
WHERE rd.ReceteID = @ReceteID
ORDER BY rd.ReceteDetayID DESC;", con))
                {
                    da.SelectCommand.Parameters.Add("@ReceteID", SqlDbType.Int).Value = _receteId;

                    var dt = new DataTable();
                    da.Fill(dt);

                    dgvDetay.AutoGenerateColumns = true;
                    dgvDetay.DataSource = dt;

                    if (dgvDetay.Columns.Contains("ReceteDetayID"))
                        dgvDetay.Columns["ReceteDetayID"].HeaderText = "Detay No";
                    if (dgvDetay.Columns.Contains("IlacAdi"))
                        dgvDetay.Columns["IlacAdi"].HeaderText = "İlaç";
                    if (dgvDetay.Columns.Contains("BaslangicTarihi"))
                        dgvDetay.Columns["BaslangicTarihi"].HeaderText = "Başlangıç";
                    if (dgvDetay.Columns.Contains("KullanimSuresiGun"))
                        dgvDetay.Columns["KullanimSuresiGun"].HeaderText = "Gün";
                    if (dgvDetay.Columns.Contains("Adet"))
                        dgvDetay.Columns["Adet"].HeaderText = "Adet";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Detaylar Listelenemedi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvReceteler_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvReceteler.CurrentRow == null ||
                dgvReceteler.CurrentRow.Cells["ReceteID"].Value == null)
            {
                _receteId = -1;
                dgvDetay.DataSource = null;
                SetDetayButtonsEnabled(false);
                return;
            }

            _receteId = Convert.ToInt32(dgvReceteler.CurrentRow.Cells["ReceteID"].Value);
            SetDetayButtonsEnabled(true);
            DetaylariListele();
        }
        private void btnReceteOlustur_Click(object sender, EventArgs e)
        {
            if (cmbHasta.SelectedValue == null)
            {
                MessageBox.Show("Lütfen hasta seçiniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_kullaniciId <= 0)
            {
                MessageBox.Show("Kullanıcı bilgisi bulunamadı.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int hastaId = Convert.ToInt32(cmbHasta.SelectedValue);

            try
            {
                using (var con = new SqlConnection(_cs))
                using (var cmd = new SqlCommand("dbo.sp_ReceteOlustur", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@HastaID", SqlDbType.Int).Value = hastaId;
                    cmd.Parameters.Add("@KullaniciID", SqlDbType.Int).Value = _kullaniciId;
                    cmd.Parameters.Add("@Aciklama", SqlDbType.NVarChar, 200).Value = DBNull.Value;

                    con.Open();

                    // ✅ SP SELECT ile ReceteID döndürüyor
                    object sonuc = cmd.ExecuteScalar();

                    if (sonuc == null || sonuc == DBNull.Value)
                        throw new Exception("Reçete ID alınamadı.");

                    _receteId = Convert.ToInt32(sonuc);
                }

                MessageBox.Show(
                    $"Reçete başarıyla oluşturuldu \nReçete No: {_receteId}",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Üst grid yenile
                ReceteleriListele(autoselectFirst: false);

                // Yeni reçeteyi seç
                foreach (DataGridViewRow row in dgvReceteler.Rows)
                {
                    if (row.Cells["ReceteID"].Value != null &&
                        Convert.ToInt32(row.Cells["ReceteID"].Value) == _receteId)
                    {
                        dgvReceteler.ClearSelection();
                        row.Selected = true;
                        dgvReceteler.CurrentCell = row.Cells["ReceteID"];
                        break;
                    }
                }

                // Alt grid (detaylar) boş başlar
                DetaylariListele();
                SetDetayButtonsEnabled(true);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "SQL Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnDetayEkle_Click(object sender, EventArgs e)
        {
            if (_receteId <= 0)
            {
                MessageBox.Show("Üstten bir reçete seçmelisin (veya reçete oluşturmalısın).", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbIlac.SelectedValue == null)
            {
                MessageBox.Show("İlaç seçmelisin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ilacId = Convert.ToInt32(cmbIlac.SelectedValue);
            int gun = (int)nudGun.Value;
            int adet = 1; // şimdilik 1, istersen nudAdet ekleriz
            DateTime baslangic = dtpBaslangic.Value.Date;

            if (gun < 1)
            {
                MessageBox.Show("Kullanım süresi en az 1 gün olmalı.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var con = new SqlConnection(_cs))
                using (var cmd = new SqlCommand(@"
INSERT INTO dbo.ReceteDetay
(ReceteID, IlacID, BaslangicTarihi, KullanimSuresiGun, Adet)
VALUES
(@ReceteID, @IlacID, @Baslangic, @Gun, @Adet);", con))
                {
                    cmd.Parameters.Add("@ReceteID", SqlDbType.Int).Value = _receteId;
                    cmd.Parameters.Add("@IlacID", SqlDbType.Int).Value = ilacId;
                    cmd.Parameters.Add("@Baslangic", SqlDbType.DateTime).Value = baslangic;
                    cmd.Parameters.Add("@Gun", SqlDbType.Int).Value = gun;
                    cmd.Parameters.Add("@Adet", SqlDbType.Int).Value = adet;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("İlaç reçeteye eklendi ✅", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DetaylariListele();
            }
            catch (SqlException ex)
            {
                // Trigger mesajını daha temiz göster
                if (ex.Message.Contains("kullanım süresi dolmadan") || ex.Message.Contains("kullanım suresi dolmadan"))
                {
                    MessageBox.Show("Bu ilaç hastaya daha önce yazılmış. Kullanım süresi dolmadan tekrar eklenemez!",
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(ex.Message, "Kural/SQL Hatası",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnDetaySil_Click(object sender, EventArgs e)
        {
            if (_receteId <= 0) return;
            if (dgvDetay.CurrentRow == null) return;

            int receteDetayId = Convert.ToInt32(dgvDetay.CurrentRow.Cells["ReceteDetayID"].Value);

            var onay = MessageBox.Show("Seçili detayı silmek istiyor musun?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay != DialogResult.Yes) return;

            try
            {
                using (var con = new SqlConnection(_cs))
                using (var cmd = new SqlCommand("DELETE FROM dbo.ReceteDetay WHERE ReceteDetayID=@id", con))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = receteDetayId;
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Detay silindi ✅", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DetaylariListele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "SQL Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✅ Yenile butonun varsa buna bağla (opsiyonel)
        private void btnYenile_Click(object sender, EventArgs e)
        {
            int eskiRecete = _receteId;
            ReceteleriListele(autoselectFirst: false);

            // eski seçimi korumaya çalış
            if (eskiRecete > 0)
            {
                foreach (DataGridViewRow row in dgvReceteler.Rows)
                {
                    if (row.Cells["ReceteID"].Value != null &&
                        Convert.ToInt32(row.Cells["ReceteID"].Value) == eskiRecete)
                    {
                        dgvReceteler.ClearSelection();
                        row.Selected = true;
                        dgvReceteler.CurrentCell = row.Cells["ReceteID"];
                        break;
                    }
                }
            }
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            var sonuc = MessageBox.Show(
    "Ana menüye dönmek istiyor musunuz?",
    "Onay",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question);

            if (sonuc != DialogResult.Yes) return;
            // Main formu tekrar aç (kullanıcı id ile)
            FrmMain main = new FrmMain(_kullaniciId);
            main.Show();

            // Bu formu kapat
            this.Close();
        }

        private void DetayYenile_Click(object sender, EventArgs e)
        {

        }
    }
}
