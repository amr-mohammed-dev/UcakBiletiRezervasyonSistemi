using System;
using System.ComponentModel;

namespace WinFormsApp1.Models
{
    public class Rezervasyon : BaseEntity
    {
        public int RezervasyonID { get; set; }
        public int MusteriID { get; set; }
        public int UcusID { get; set; }
        public string KoltukNo { get; set; }
        public string IslemTarihi { get; set; }

        [Browsable(false)]
        public override int Id => RezervasyonID;

        public override string Ozet()
        {
            return "Rezervasyon #" + RezervasyonID + " - Koltuk " + KoltukNo;
        }
    }
}