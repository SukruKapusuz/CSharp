using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MusteriProgram.Classes;

namespace MusteriProgram
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        List<Musteri> musteriList = new List<Musteri>();
        List<Kategori> kategoriList = new List<Kategori>();
        List<Urun> urunList = new List<Urun>();
        List<Siparis> SiparisList = new List<Siparis>();
 
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string Ad = txtAd.Text.Trim();
            string Soyad = txtSoyad.Text.Trim();
            string Id = txtId.Text.Trim();
            string Email = txtEmail.Text.Trim();
            string Telefon = txtTelefon.Text.Trim();
            decimal Bakiye = Convert.ToDecimal(txtBakiye.Text);

            Musteri musteri = new Musteri(Id, Ad, Soyad, Telefon, Email, Bakiye);

            musteriList.Add(musteri);

            dgvMusteri.DataSource = null;
            dgvMusteri.DataSource = musteriList;

            foreach (DataGridViewRow row in dgvMusteri.Rows)
            {
                if (row.IsNewRow) continue;

                string ad = row.Cells["Ad"].Value?.ToString()?.Trim() ?? string.Empty;
                string soyad = row.Cells["Soyad"].Value?.ToString()?.Trim() ?? string.Empty;
                string adSoyad = $"{ad} {soyad}".Trim();

                if (!string.IsNullOrWhiteSpace(adSoyad) && !cmbSiparisMusteriSec.Items.Contains(adSoyad))
                {
                    cmbSiparisMusteriSec.Items.Add(adSoyad);
                }
            }
        }

        private void btnSiparisVer_Click(object sender, EventArgs e)
        {
            string id = txtSiparisId.Text.Trim();
            string musteri = cmbSiparisMusteriSec.SelectedItem?.ToString();
            string urun = cmbSiparisUrunSec.SelectedItem?.ToString();
            DateTime tarih = dtpSiparisTarihi.Value.Date;

            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Lütfen sipariş ID giriniz.");
                return;
            }

            if (string.IsNullOrWhiteSpace(musteri))
            {
                MessageBox.Show("Lütfen bir müşteri seçiniz.");
                return;
            }

            if (string.IsNullOrWhiteSpace(urun))
            {
                MessageBox.Show("Lütfen bir ürün seçiniz.");
                return;
            }

            Siparis siparis = new Siparis(id, musteri, urun, tarih);
            SiparisList.Add(siparis);

            dgvSiparis.DataSource = null;
            dgvSiparis.DataSource = SiparisList;

            txtSiparisId.Clear();

        }

        private void btnUrunEkle_Click(object sender, EventArgs e)
        {
            string Id = txtUrunId.Text.Trim();
            string Ad = txtUrunAd.Text.Trim();
            decimal Fiyat = Convert.ToDecimal(txtUrunFiyat.Text.Trim());
            int StokAdedi =Convert.ToInt32(txtUrunStokAdedi.Text.Trim());

            Urun urun = new Urun(Id, Ad, Fiyat,StokAdedi);

            urunList.Add(urun);

            dgvUrun.DataSource = null;
            dgvUrun.DataSource = urunList;

            foreach (DataGridViewRow row in dgvUrun.Rows)
            {
                if (row.IsNewRow) continue;

                string urunAd = row.Cells["Ad"].Value?.ToString()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(urunAd) && !cmbSiparisUrunSec.Items.Contains(urunAd))
                {
                    cmbSiparisUrunSec.Items.Add(urunAd);
                }
            }
        }

        private void btnKategoriEkle_Click(object sender, EventArgs e)
        {
            string Id = txtKategoriId.Text.Trim();
            string Ad = txtKategoriAd.Text.Trim();
            string Aciklama = txtKategoriAciklama.Text.Trim();
            string UstKategoriId = txtKategoriUstKategoriId.Text.Trim();
            bool AktifMi;

            if (cmbKategoriAktifMi.SelectedItem.ToString() == "True")
            {
                AktifMi = true;
            }
            else
            {
                AktifMi=false;
            }

            Kategori kategori = new Kategori(Id, Ad, Aciklama, AktifMi, UstKategoriId);

            kategoriList.Add(kategori);

            dgvKategori.DataSource = null;
            dgvKategori.DataSource = kategoriList;

            foreach (DataGridViewRow row in dgvKategori.Rows)
            {
                if (row.IsNewRow) continue;

                string kategoriAd = row.Cells["Ad"].Value?.ToString()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(kategoriAd) && !cmbSiparisKategoriSec.Items.Contains(kategoriAd))
                {
                    cmbSiparisKategoriSec.Items.Add(kategoriAd);
                }
            }
        }
    }
}
