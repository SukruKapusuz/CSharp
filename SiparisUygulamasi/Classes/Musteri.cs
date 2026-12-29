using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiparisUygulamasi.Classes
{
    public class Musteri
    {
        public string MusAd { get; set; }

        public string MusSoyad { get; set; }

        public string MusId { get; set; }

        public string MusEmail { get; set; }

        public string MusTelefon { get; set; }

        public decimal MusBakiye { get; set; }

        public Musteri(string mus_ad, string mus_soyad,string mus_id, string mus_email, string mus_telefon, decimal mus_bakiye )
        { 
            MusAd = mus_ad;
            MusSoyad = mus_soyad;
            MusId = mus_id;
            MusEmail = mus_email;
            MusTelefon = mus_telefon;
            MusBakiye = mus_bakiye;
        }


    }
}
