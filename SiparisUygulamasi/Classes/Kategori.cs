using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiparisUygulamasi.Classes
{
    public class Kategori
    {
        public string KatId { get; set; }

        public string KatAd { get; set; }

        public string KatAciklama { get; set; }

        public string KatUstKategoriId { get; set; }

        public Kategori(string kat_id, string kat_ad, string kat_aciklama, string kat_ustkategoriid)
        {
            KatId = kat_id;
            KatAd = kat_ad;
            KatAciklama = kat_aciklama;
            KatUstKategoriId = kat_ustkategoriid;
        }
    }
}
