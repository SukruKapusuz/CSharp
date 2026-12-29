using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiparisUygulamasi.Classes
{
    public class Urun
    {
        public string UrunAd {  get; set; }

        public string UrunId { get; set; }

        public decimal UrunFiyat { get; set; }

        public int UrunStokAdet { get; set; }

        public string UrunKategori { get; set; }

        public Urun(string urunAd, string urunId, decimal urunFiyat, int urunStokAdet, string urunKategori)
        {
            UrunAd = urunAd;
            UrunId = urunId;
            UrunFiyat = urunFiyat;
            UrunStokAdet = urunStokAdet;
            UrunKategori = urunKategori;
        }
    }
}
