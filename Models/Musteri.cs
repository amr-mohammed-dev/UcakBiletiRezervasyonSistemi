using System;
using System.ComponentModel;

namespace WinFormsApp1.Models
{
    public class Musteri : BaseEntity
    {
        public int MusteriID { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string TC_Kimlik { get; set; }
        public string Telefon { get; set; }

        [Browsable(false)]
        public override int Id => MusteriID;

        public override string Ozet()
        {
            return Ad + " " + Soyad + " (" + TC_Kimlik + ")";
        }
    }
}