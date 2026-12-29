using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusteriProgram.Classes
{
    public class Urun
    {
        public string Id { get; set; }

        public string Ad {  get; set; }

        public decimal Fiyat { get; set; }

        public int StokAdedi {  get; set; }

        public Urun(string id, string ad, decimal fiyat, int stokAdedi)
        {
            Id = id;

            Ad = ad;

            Fiyat = fiyat;

            StokAdedi = stokAdedi;
        }
    }
}
