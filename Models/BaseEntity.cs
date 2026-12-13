using System.ComponentModel;

namespace WinFormsApp1.Models
{
    // Tüm veri modellerinin ortak atası (soyut sınıf).
    // Kalıtım: Ucus, Musteri ve Rezervasyon bu sınıftan türer.
    // Çok biçimlilik: Ozet() metodunu her sınıf kendine göre yazar.
    public abstract class BaseEntity
    {
        [Browsable(false)]
        public abstract int Id { get; }

        public abstract string Ozet();

        public override string ToString()
        {
            return Ozet();
        }
    }
}