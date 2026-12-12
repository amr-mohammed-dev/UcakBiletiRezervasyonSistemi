using System;

namespace WinFormsApp1.Models
{
    public class Rezervasyon
    {
        public int RezervasyonID { get; set; }
        public int MusteriID { get; set; }
        public int UcusID { get; set; }
        public string KoltukNo { get; set; }
        public string IslemTarihi { get; set; }
    }
}