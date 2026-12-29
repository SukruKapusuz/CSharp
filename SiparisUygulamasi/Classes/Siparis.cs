using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiparisUygulamasi.Classes
{
    public class Siparis
    {
        public string SipMusteri {  get; set; }
        public string SipId { get; set; }

        public string SipUrun {  get; set; }

        public DateTime SipTarih { get; set; }


        public Siparis(string sipMusteri, string sipId, string sipUrun, DateTime sipTarih)
        {
            SipMusteri = sipMusteri;
            SipId = sipId;
            SipUrun = sipUrun;
            SipTarih = sipTarih;
        }
    }
}
