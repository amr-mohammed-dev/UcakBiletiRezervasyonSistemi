using System.Threading.Tasks;
using WinFormsApp1.Models;

namespace WinFormsApp1.AI
{
    // Yapay zeka sağlayıcıları için ortak sözleşme (arayüz).
    // Şu an OllamaAsistan uyguluyor; ileride Gemini/OpenAI gibi
    // başka bir sınıf aynı arayüzü uygulayarak kolayca eklenebilir.
    public interface IAiAsistan
    {
        Task<AramaFiltresi> FiltreOlusturAsync(string kullaniciCumlesi);
    }
}