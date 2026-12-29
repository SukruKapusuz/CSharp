using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusteriProgram.Classes
{
    public class Kategori
    {
        public string Id { get; set; }

        public string Ad {  get; set; }

        public string Aciklama {  get; set; }

        public bool AktifMi {  get; set; }

        public string UstKategoriId {  get; set; }

        public Kategori(string id, string ad, string aciklama, bool aktifMi, string ustKategoriId)
        {
            Id = id;

            Ad = ad;

            Aciklama = aciklama;

            AktifMi = aktifMi;

            UstKategoriId = ustKategoriId;
        }
    }
}
