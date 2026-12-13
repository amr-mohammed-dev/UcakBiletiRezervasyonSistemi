using System;
using System.ComponentModel;

namespace WinFormsApp1.Models
{
    public class Ucus : BaseEntity
    {
        public int UcusID { get; set; }
        public string KalkisYeri { get; set; }
        public string VarisYeri { get; set; }
        public string KalkisZamani { get; set; }
        public double Fiyat { get; set; }
        public int Kapasite { get; set; }

        [Browsable(false)]
        public override int Id => UcusID;

        public override string Ozet()
        {
            return KalkisYeri + " - " + VarisYeri + " | " + KalkisZamani + " | " + Fiyat.ToString("0.00") + " TL";
        }
    }
}