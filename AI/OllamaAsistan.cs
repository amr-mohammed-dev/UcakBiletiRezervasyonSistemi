using System;
using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WinFormsApp1.Models;

namespace WinFormsApp1.AI
{
    // Bilgisayarda çalışan Ollama (yerel yapay zeka) ile konuşan sınıf.
    // API anahtarı gerekmez; istekler http://localhost:11434 adresine gider.
    public class OllamaAsistan : IAiAsistan
    {
        private static readonly HttpClient http = new HttpClient { Timeout = TimeSpan.FromSeconds(180) };

        private readonly string adres;
        private readonly string model;

        private const string SistemMesaji =
            "Sen bir uçuş arama asistanısın. Kullanıcının cümlesinden arama filtresini çıkar ve SADECE JSON döndür. " +
            "Alanlar: kalkis (kalkış şehri, belirtilmediyse boş metin), varis (varış şehri, belirtilmediyse boş metin), " +
            "maksFiyat (en yüksek fiyat TL olarak sayı, belirtilmediyse 0), " +
            "enUcuz (kullanıcı en ucuz uçuşu istiyorsa true, aksi halde false). " +
            "Şehir adlarını her zaman Latin harfleriyle ve Türkiye'de yaygın yazımıyla yaz (örnek: Istanbul, Ankara, Elazig, Adana). " +
            "Kullanıcı Türkçe, İngilizce veya Arapça yazabilir. " +
            "Örnek 1: \"İstanbul'dan Ankara'ya en ucuz uçuş\" -> {\"kalkis\":\"Istanbul\",\"varis\":\"Ankara\",\"maksFiyat\":0,\"enUcuz\":true} " +
            "Örnek 2: \"Adana'ya 2000 TL'den ucuz uçuşlar\" -> {\"kalkis\":\"\",\"varis\":\"Adana\",\"maksFiyat\":2000,\"enUcuz\":false}";

        public OllamaAsistan(string adres = "http://localhost:11434", string model = "qwen2.5:3b")
        {
            this.adres = adres.TrimEnd('/');
            this.model = model;
        }

        public async Task<AramaFiltresi> FiltreOlusturAsync(string kullaniciCumlesi)
        {
            var istek = new
            {
                model = this.model,
                stream = false,
                format = new
                {
                    type = "object",
                    properties = new
                    {
                        kalkis = new { type = "string" },
                        varis = new { type = "string" },
                        maksFiyat = new { type = "number" },
                        enUcuz = new { type = "boolean" }
                    },
                    required = new[] { "kalkis", "varis", "maksFiyat", "enUcuz" }
                },
                options = new { temperature = 0 },
                messages = new[]
                {
                    new { role = "system", content = SistemMesaji },
                    new { role = "user", content = kullaniciCumlesi }
                }
            };

            string json = JsonSerializer.Serialize(istek);
            using StringContent icerik = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage yanit;
            try
            {
                yanit = await http.PostAsync(adres + "/api/chat", icerik);
            }
            catch (HttpRequestException)
            {
                throw new Exception("Ollama'ya bağlanılamadı. Ollama uygulamasının açık olduğundan emin olun.");
            }
            catch (TaskCanceledException)
            {
                throw new Exception("Yapay zeka zaman aşımına uğradı. Biraz bekleyip tekrar deneyin.");
            }

            string govde = await yanit.Content.ReadAsStringAsync();
            if (!yanit.IsSuccessStatusCode)
            {
                throw new Exception("Ollama hata verdi: " + govde);
            }

            using JsonDocument belge = JsonDocument.Parse(govde);
            string? cevap = belge.RootElement.GetProperty("message").GetProperty("content").GetString();
            if (string.IsNullOrWhiteSpace(cevap))
            {
                throw new Exception("Yapay zekadan boş cevap geldi.");
            }

            return FiltreAyristir(cevap);
        }

        private static AramaFiltresi FiltreAyristir(string json)
        {
            try
            {
                using JsonDocument belge = JsonDocument.Parse(json);
                JsonElement kok = belge.RootElement;

                return new AramaFiltresi
                {
                    Kalkis = Metin(kok, "kalkis"),
                    Varis = Metin(kok, "varis"),
                    MaksFiyat = Sayi(kok, "maksFiyat"),
                    EnUcuz = Mantiksal(kok, "enUcuz")
                };
            }
            catch (JsonException)
            {
                throw new Exception("Yapay zekanın cevabı anlaşılamadı: " + json);
            }
        }

        private static string Metin(JsonElement kok, string ad)
        {
            if (kok.TryGetProperty(ad, out JsonElement deger) && deger.ValueKind == JsonValueKind.String)
                return deger.GetString() ?? "";
            return "";
        }

        private static double Sayi(JsonElement kok, string ad)
        {
            if (kok.TryGetProperty(ad, out JsonElement deger))
            {
                if (deger.ValueKind == JsonValueKind.Number)
                    return deger.GetDouble();
                if (deger.ValueKind == JsonValueKind.String &&
                    double.TryParse(deger.GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out double sonuc))
                    return sonuc;
            }
            return 0;
        }

        private static bool Mantiksal(JsonElement kok, string ad)
        {
            return kok.TryGetProperty(ad, out JsonElement deger) && deger.ValueKind == JsonValueKind.True;
        }
    }
}