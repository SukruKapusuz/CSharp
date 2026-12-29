using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusteriProgram.Classes
{
    public class Musteri
    {
        public string Id { get; set; }

        public string Ad { get; set; }

        public string Soyad { get; set; }

        public string Telefon { get; set; }

        public string Email { get; set; }

        public decimal Bakiye { get; set; }

        public string AdSoyad => $"{Ad} {Soyad}".Trim();

        public Musteri(string id, string ad, string soyad, string telefon, string email, decimal bakiye = 0m)
        {
            Ad = ad.Trim();
            Soyad = soyad.Trim();
            Telefon = telefon.Trim();
            Email = email.Trim();
            Bakiye = bakiye;
            Id = id;
        }


    }
}
