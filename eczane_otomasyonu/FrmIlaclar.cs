using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace eczane_otomasyonu
{
    public partial class FrmIlaclar : Form
    {
        private void GriddenFormaDoldur()
        {
            if (ilaclarDataGridView.CurrentRow == null) return;

            var r = ilaclarDataGridView.CurrentRow;

            // Yeni satır (en alttaki boş satır) ise çık
            if (r.IsNewRow) return;

            // Kolonlar bazen DBNull döndürür → güvenli dönüşüm
            object vIlacId = r.Cells["IlacID"]?.Value ?? r.Cells[0].Value; // fallback index
            if (vIlacId == null || vIlacId == DBNull.Value) return;

            _seciliIlacId = Convert.ToInt32(vIlacId);

            txtBarkod.Text = GetCell(r, "Barkod");
            txtIlacAdi.Text = GetCell(r, "IlacAdi");
            txtDoz.Text = GetCell(r, "DozBilgisi");

            nudStok.Value = GetCellInt(r, "StokMiktar");
            nudKullanimGun.Value = GetCellInt(r, "VarsayilanKullanimSuresiGun");

            DateTime skt;
            if (DateTime.TryParse(GetCell(r, "SonKullanmaTarihi"), out skt))
                dtpSKT.Value = skt;
            else
                dtpSKT.Value = DateTime.Today;
        }

        private string GetCell(DataGridViewRow r, string colName)
        {
            // Kolon adı tutmazsa DataPropertyName üzerinden arar
            if (ilaclarDataGridView.Columns.Contains(colName))
                return r.Cells[colName].Value?.ToString() ?? "";

            foreach (DataGridViewColumn c in ilaclarDataGridView.Columns)
            {
                if (string.Equals(c.DataPropertyName, colName, StringComparison.OrdinalIgnoreCase))
                    return r.Cells[c.Index].Value?.ToString() ?? "";
            }

            return "";
        }

        private decimal GetCellInt(DataGridViewRow r, string colName)
        {
            var s = GetCell(r, colName);
            if (decimal.TryParse(s, out var d)) return d;
            return 0;
        }

        private readonly string _cs =
            ConfigurationManager.ConnectionStrings["eczane"].ConnectionString;

        private int _seciliIlacId = -1;

        public FrmIlaclar()
        {
            InitializeComponent();
        }

        private void FrmIlaclar_Load(object sender, EventArgs e)
        {
            // ✅ GARANTİ EVENT BAĞLAMA (Designer bozuk olsa bile çalışır)
            btnYeni.Click -= btnYeni_Click;
            btnKaydet.Click -= btnKaydet_Click;
            btnSil.Click -= btnSil_Click;
            btnYenile.Click -= btnYenile_Click;

            btnYeni.Click += btnYeni_Click;
            btnKaydet.Click += btnKaydet_Click;
            btnSil.Click += btnSil_Click;
            btnYenile.Click += btnYenile_Click;

            ilaclarDataGridView.CellClick -= ilaclarDataGridView_CellClick;
            ilaclarDataGridView.CellClick += ilaclarDataGridView_CellClick;

            // Grid ayarları
            ilaclarDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ilaclarDataGridView.MultiSelect = false;
            ilaclarDataGridView.ReadOnly = true;
            ilaclarDataGridView.AllowUserToAddRows = false;
            ilaclarDataGridView.AutoGenerateColumns = true;

            nudStok.Minimum = 0;
            nudStok.Maximum = 100000;

            nudKullanimGun.Minimum = 0;
            nudKullanimGun.Maximum = 3650;

            dtpSKT.Value = DateTime.Today;

            Temizle();
            Listele();

          
        }

        private void Listele()
        {
            ilaclarDataGridView.AutoGenerateColumns = true;

            try
            {
                using (var con = new SqlConnection(_cs))
                using (var da = new SqlDataAdapter(@"
SELECT
    IlacID,
    Barkod,
    IlacAdi,
    DozBilgisi,
    StokMiktar,
    KritikStokSeviyesi,
    VarsayilanKullanimSuresiGun,
    SonKullanmaTarihi
FROM dbo.Ilaclar
ORDER BY IlacID DESC;", con))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    ilaclarDataGridView.DataSource = dt;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "SQL Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Temizle()
        {
            _seciliIlacId = -1;

            txtBarkod.Clear();
            txtIlacAdi.Clear();
            txtDoz.Clear();
            txtKritikStok.Clear();


            nudStok.Value = 0;
            nudKullanimGun.Value = 0;
            dtpSKT.Value = DateTime.Today;

            ilaclarDataGridView.ClearSelection();
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            Temizle();
            MessageBox.Show("Yeni kayıt için form temizlendi ", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            Listele();
            
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string barkod = txtBarkod.Text.Trim();
            string ilacAdi = txtIlacAdi.Text.Trim();
            string doz = txtDoz.Text.Trim();

            int stok = (int)nudStok.Value;
            int kritikStok = int.Parse(txtKritikStok.Text);

            int gun = (int)nudKullanimGun.Value;
            DateTime skt = dtpSKT.Value.Date;

            if (string.IsNullOrWhiteSpace(barkod) || string.IsNullOrWhiteSpace(ilacAdi))
            {
                MessageBox.Show("Barkod ve İlaç Adı boş olamaz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var con = new SqlConnection(_cs))
                using (var cmd = new SqlCommand())
                {
                    cmd.Connection = con;

                    if (_seciliIlacId <= 0)
                    {
                        cmd.CommandText = @"
INSERT INTO dbo.Ilaclar
(Barkod, IlacAdi, DozBilgisi, StokMiktar, KritikStokSeviyesi, VarsayilanKullanimSuresiGun, SonKullanmaTarihi)
VALUES
(@Barkod, @IlacAdi, @Doz, @Stok, @KritikStok, @Gun, @SKT);";
                    }
                    else
                    {
                        cmd.CommandText = @"
UPDATE dbo.Ilaclar SET
Barkod=@Barkod,
IlacAdi=@IlacAdi,
DozBilgisi=@Doz,
KritikStokSeviyesi=@KritikStok,
StokMiktar=@Stok,
VarsayilanKullanimSuresiGun=@Gun,
SonKullanmaTarihi=@SKT
WHERE IlacID=@IlacID;";
                        cmd.Parameters.Add("@IlacID", SqlDbType.Int).Value = _seciliIlacId;
                    }

                    cmd.Parameters.Add("@Barkod", SqlDbType.VarChar, 50).Value = barkod;
                    cmd.Parameters.Add("@IlacAdi", SqlDbType.NVarChar, 100).Value = ilacAdi;
                    cmd.Parameters.Add("@Doz", SqlDbType.NVarChar, 50).Value =
                        string.IsNullOrWhiteSpace(doz) ? (object)DBNull.Value : doz;

                    cmd.Parameters.Add("@Stok", SqlDbType.Int).Value = stok;
                    cmd.Parameters.Add("@KritikStok", SqlDbType.Int).Value = kritikStok;

                    cmd.Parameters.Add("@Gun", SqlDbType.Int).Value = gun;
                    cmd.Parameters.Add("@SKT", SqlDbType.Date).Value = skt;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show(_seciliIlacId <= 0
                    ? "İlaç eklendi "
                    : "İlaç güncellendi ", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                Listele();
                Temizle();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "SQL Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliIlacId <= 0)
            {
                MessageBox.Show("Silmek için listeden bir ilaç seçmelisin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show("Seçili ilacı silmek istiyor musun?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
            {
                MessageBox.Show("Silme iptal edildi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (var con = new SqlConnection(_cs))
                using (var cmd = new SqlCommand("DELETE FROM dbo.Ilaclar WHERE IlacID=@id", con))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = _seciliIlacId;
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("İlaç silindi ✅", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                Listele();
                Temizle();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "SQL Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ilaclarDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // başlığa tıklama

            // DataBoundItem -> DataRowView
            var rowView = ilaclarDataGridView.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (rowView == null) return;

            // ✅ IlacID
            if (rowView["IlacID"] == DBNull.Value)
            {
                MessageBox.Show("IlacID boş geldi.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _seciliIlacId = Convert.ToInt32(rowView["IlacID"]);

            // ✅ TextBox'lar
            txtBarkod.Text = rowView["Barkod"]?.ToString() ?? "";
            txtIlacAdi.Text = rowView["IlacAdi"]?.ToString() ?? "";
            txtDoz.Text = rowView["DozBilgisi"]?.ToString() ?? "";
            txtKritikStok.Text = rowView["KritikStokSeviyesi"] == DBNull.Value
    ? "0"
    : rowView["KritikStokSeviyesi"].ToString();


            // ✅ NumericUpDown'lar
            nudStok.Value = Convert.ToDecimal(rowView["StokMiktar"] == DBNull.Value ? 0 : rowView["StokMiktar"]);
            nudKullanimGun.Value = Convert.ToDecimal(rowView["VarsayilanKullanimSuresiGun"] == DBNull.Value ? 0 : rowView["VarsayilanKullanimSuresiGun"]);

            // ✅ DateTimePicker
            if (rowView["SonKullanmaTarihi"] != DBNull.Value)
                dtpSKT.Value = Convert.ToDateTime(rowView["SonKullanmaTarihi"]);
            else
                dtpSKT.Value = DateTime.Today;

            

        }

        private void ilaclarDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            GriddenFormaDoldur();

        }

        private void btnSil_Click_1(object sender, EventArgs e)
        {

        }

        private void btnYenile_Click_1(object sender, EventArgs e)
        {

        }
    }
}
