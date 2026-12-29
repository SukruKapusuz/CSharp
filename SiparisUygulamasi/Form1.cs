using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SiparisUygulamasi.Classes;

namespace SiparisUygulamasi
{
    public partial class Form1 : Form
    {

        public Form1()
        {

            InitializeComponent();

        }

        List<Musteri> musteriList = new List<Musteri>();

        List<Kategori> kategoriList = new List<Kategori>();

        List<Siparis> siparisList = new List<Siparis>();

        List<Urun> urunList = new List<Urun>();

        private void btnMusteriEkle_Click(object sender, EventArgs e)
        {

            string MusAd = txtMusteriAd.Text.Trim();

            string MusSoyad = txtMusteriSoyad.Text.Trim();

            string MusId = txtMusteriId.Text.Trim();

            string MusEmail = txtMusteriEmail.Text.Trim();

            string MusTelefon = txtMusteriTelefon.Text.Trim();

            decimal MusBakiye = Convert.ToDecimal(txtMusteriBakiye.Text.Trim());

            Musteri musteri = new Musteri(MusAd, MusSoyad, MusId, MusEmail, MusTelefon, MusBakiye);
            
            musteriList.Add(musteri);

            dgvMusteri.DataSource = null;

            dgvMusteri.DataSource = musteriList;

            txtMusteriAd.Clear();

            txtMusteriSoyad.Clear();

            txtMusteriTelefon.Clear();

            txtMusteriBakiye.Clear();

            txtMusteriEmail.Clear();

            txtMusteriId.Clear();

            cmbSiparisMusteriSec.DataSource = null;

            cmbSiparisMusteriSec.DataSource = musteriList;

            cmbSiparisMusteriSec.DisplayMember = "MusAd";

            cmbSiparisMusteriSec.ValueMember = "MusId";

        }

        private void btnUrunEkle_Click(object sender, EventArgs e)
        {

            string UrunAd = txtUrunAd.Text.Trim();

            string UrunId = txtUrunId.Text.Trim();  

            decimal UrunFiyat = Convert.ToDecimal(txtUrunFiyat.Text.Trim());

            int UrunStokAdet = Convert.ToInt32(txtUrunStokAdedi.Text.Trim());

            string UrunKategori = cmbUrunKategori.SelectedItem.ToString();

            Urun urun = new Urun(UrunAd, UrunId, UrunFiyat, UrunStokAdet,UrunKategori);

            urunList.Add(urun);

            dgvUrun.DataSource = null;

            dgvUrun.DataSource= urunList;

            txtUrunAd.Clear();

            txtUrunFiyat.Clear();

            txtUrunId.Clear();

            txtUrunStokAdedi.Clear();

            cmbSiparisUrunSec.DataSource = null;

            cmbSiparisUrunSec.DataSource= urunList;

            cmbSiparisUrunSec.DisplayMember = "UrunAd";

            cmbSiparisUrunSec.ValueMember = "UrunId";


        }

        private void btnKategoriEkle_Click(object sender, EventArgs e)
        {

            string KatId = txtKategoriId.Text.Trim();

            string KatAd = txtKategoriAd.Text.Trim();

            string KatAciklama = txtKategoriAciklama.Text.Trim();

            string KatUstId = txtKategoriUstId.Text.Trim();

            Kategori kategori = new Kategori(KatId, KatAd, KatAciklama,KatUstId);

            kategoriList.Add(kategori);

            dgvKategori.DataSource = null;

            dgvKategori.DataSource = kategoriList;

            cmbUrunKategori.DataSource = null;

            cmbUrunKategori.DataSource = kategoriList;

            cmbUrunKategori.DisplayMember = "KatAd";

            cmbUrunKategori.ValueMember = "KatId";

            txtKategoriAciklama .Clear();

            txtKategoriAd .Clear();

            txtKategoriId .Clear();

            txtKategoriUstId .Clear();

        }

        private void btnSiparisVer_Click(object sender, EventArgs e)
        {

            string SipMusteri = cmbSiparisUrunSec.SelectedItem.ToString();

            string SipId = cmbSiparisUrunSec.ValueMember = "UrunId";

            string SipUrun = cmbSiparisUrunSec.DisplayMember = "UrunAd";

            DateTime SipTarih = dtpSiparisTarihi.Value.Date;

            Siparis siparis = new Siparis(SipMusteri, SipId, SipUrun, SipTarih);

            siparisList.Add(siparis);

            dgvSiparis.DataSource = null;

            dgvSiparis.DataSource = siparisList;

            txtSiparisId.Clear();

            cmbSiparisMusteriSec.SelectedIndex = 0;

            cmbSiparisUrunSec.SelectedIndex = 0;

        }

        private void cmbUrunKategori_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
