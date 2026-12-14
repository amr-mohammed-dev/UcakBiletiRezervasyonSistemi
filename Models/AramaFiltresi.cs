namespace WinFormsApp1.Models
{
    // Yapay zekanın kullanıcı cümlesinden çıkardığı arama filtresi
    public class AramaFiltresi
    {
        public string Kalkis { get; set; } = "";
        public string Varis { get; set; } = "";
        public double MaksFiyat { get; set; }
        public bool EnUcuz { get; set; }
    }
}