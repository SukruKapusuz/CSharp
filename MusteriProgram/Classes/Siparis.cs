using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusteriProgram.Classes
{
    public class Siparis
    {
        public string Id { get; set; }

        public string Musteri {  get;  set; }
        public string SiparisMusteri { get; set; }

        public string Urun {  get; set; }

        public DateTime Tarih {  get; set; }

        public Siparis(string id, string sip_musteri, string urun, DateTime tarih)
        {
            Id = id;

            Musteri = sip_musteri;

            Urun = urun;

            Tarih = tarih;
        }
    }
}
