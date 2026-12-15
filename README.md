# Uçak Bileti Rezervasyon Sistemi

Nesne Tabanlı Programlama dersi dönem projesi olarak geliştirilmiş, C# ve Windows Forms tabanlı bir **uçak bileti rezervasyon** masaüstü uygulamasıdır. Uçuşlar, müşteriler ve rezervasyonlar yönetilir; müşteriler için **yapay zeka destekli doğal dille uçuş arama** özelliği bulunur.

## Özellikler

- **Uçuş yönetimi:** Uçuş ekleme, listeleme, güncelleme ve silme (CRUD)
- **Müşteri yönetimi:** Müşteri ekleme, listeleme, güncelleme ve silme; TC Kimlik doğrulaması (11 hane, sadece rakam, tekrar kontrolü)
- **Rezervasyon yönetimi:** Rezervasyon yapma, koltuk numarası güncelleme ve iptal etme
- **Akıllı kontroller:**
  - Uçak kapasitesi dolunca yeni rezervasyon engellenir
  - Aynı koltuk aynı uçuşta iki kişiye verilemez
  - Rezervasyonu olan uçuş veya müşteri silinemez
  - Kapasite, mevcut rezervasyon sayısından küçük yapılamaz
- **Yapay zeka ile uçuş arama:** "İstanbul'dan Ankara'ya en ucuz uçuş" gibi bir cümle yazılır; yapay zeka cümleden kalkış, varış, azami fiyat ve "en ucuz" bilgisini çıkarır ve uçuşlar filtrelenir (Türkçe, İngilizce ve Arapça cümleleri anlar)
- **Ana sayfa:** Toplam uçuş, müşteri ve rezervasyon sayıları, doluluk oranı ve uçuşlara göre rezervasyon grafiği (ChartControl)
- **Dışa aktarma:** Uçuş, müşteri ve rezervasyon tablolarını Excel (.xlsx) ve PDF olarak kaydetme
- **Tema seçici:** DevExpress temaları arasında anında geçiş
- **DevExpress arayüz:** GridControl, ChartControl, XtraTabControl, LookUpEdit, DateEdit, SpinEdit ve diğer DevExpress bileşenleri

## Kullanılan Teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil / Platform | C#, .NET 10 (Windows Forms) |
| Geliştirme ortamı | Visual Studio |
| Arayüz | DevExpress WinForms (`DevExpress.Win`, deneme sürümü) |
| Veritabanı | SQLite (`System.Data.SQLite`) |
| Veri erişimi | ADO.NET (parametreli sorgular) |
| Yapay zeka | Ollama (yerel) + `qwen2.5:3b` modeli |
| Sürüm kontrolü | Git / GitHub |

## Mimari (Katmanlı Yapı)

```
WinFormsApp1
├── Models        → Veri sınıfları (BaseEntity, Ucus, Musteri, Rezervasyon, AramaFiltresi)
├── DataAccess    → Veritabanı işlemleri (IRepository<T>, UcusDAL, MusteriDAL, RezervasyonDAL)
├── Business      → İş kuralları ve doğrulamalar (UcusManager, MusteriManager, RezervasyonManager)
├── AI            → Yapay zeka katmanı (IAiAsistan, OllamaAsistan)
└── Form1.cs      → DevExpress kullanıcı arayüzü
```

Arayüz yalnızca **Business** katmanıyla konuşur; **Business** katmanı veriye **DataAccess** üzerinden ulaşır.

### Kullanılan OOP Kavramları

| Kavram | Projedeki yeri |
|---|---|
| Sınıflar ve nesneler | `Ucus`, `Musteri`, `Rezervasyon` ve yönetici sınıfları |
| Soyut sınıf (abstract) | `BaseEntity` |
| Kalıtım (inheritance) | `Ucus`, `Musteri`, `Rezervasyon` → `BaseEntity` |
| Çok biçimlilik (polymorphism) | Her sınıf `Ozet()` metodunu kendine göre yazar; `OgeListesi<T>` hepsini aynı şekilde kullanır |
| Arayüz (interface) | `IRepository<T>`, `IAiAsistan` |
| Genel yapılar (generics) | `IRepository<T>`, `OgeListesi<T>` (`where T : BaseEntity`) |
| Arayüze göre programlama | `UcusManager`, `IRepository<Ucus>` ile çalışır; arayüz `IAiAsistan` ile yapay zeka sağlayıcısı değiştirilebilir |
| Kapsülleme | Özellikler (property), `private` alanlar, iş katmanında doğrulama |
| Koleksiyonlar | `List<T>`, LINQ sorguları |
| İstisna yönetimi | İş katmanında `throw`, arayüzde `try/catch` ile anlamlı mesajlar |

## Veritabanı Tasarımı

Üç ilişkili tablo vardır:

- **Musteriler** (`MusteriID`, `Ad`, `Soyad`, `TC_Kimlik`, `Telefon`)
- **Ucuslar** (`UcusID`, `KalkisYeri`, `VarisYeri`, `KalkisZamani`, `Fiyat`, `Kapasite`)
- **Rezervasyonlar** (`RezervasyonID`, `MusteriID`, `UcusID`, `KoltukNo`, `IslemTarihi`)

`Rezervasyonlar` tablosu, `MusteriID` ve `UcusID` alanlarıyla diğer iki tabloya bağlıdır (bir müşterinin birden fazla rezervasyonu, bir uçuşun birden fazla rezervasyonu olabilir).

Veritabanı dosyası (`UcakRezervasyon.db`) projeyle birlikte gelir ve derleme sırasında çıktı klasörüne kopyalanır.

## Kurulum ve Çalıştırma

1. **Gereksinimler:** Visual Studio (Windows Forms / .NET masaüstü iş yükü) ve .NET 10 SDK
2. Depoyu klonlayın:
   ```
   git clone https://github.com/amr-mohammed-dev/UcakBiletiRezervasyonSistemi.git
   ```
3. `WinFormsApp1.slnx` dosyasını Visual Studio ile açın.
4. NuGet paketlerinin yüklenmesini bekleyin (`DevExpress.Win` ve `System.Data.SQLite`). DevExpress için 30 günlük ücretsiz deneme sürümü yeterlidir: https://www.devexpress.com/products/try
5. `UcakRezervasyon.db` dosyasının **Özellikler → Copy to Output Directory** değerinin `Copy if newer` olduğundan emin olun.
6. **F5** ile çalıştırın.

### Yapay Zeka Özelliği İçin (isteğe bağlı)

Akıllı uçuş arama, bilgisayarda çalışan **Ollama** ile çalışır; API anahtarı ve internet gerektirmez.

1. https://ollama.com/download adresinden Ollama'yı kurun.
2. Komut satırında modeli indirin:
   ```
   ollama pull qwen2.5:3b
   ```
3. Ollama açıkken uygulamada **Rezervasyonlar** sekmesinde arama kutusuna bir cümle yazın, örneğin `İstanbul'dan Ankara'ya en ucuz uçuş`.

Ollama kapalıysa uygulama kullanıcıya anlamlı bir hata mesajı gösterir; diğer tüm özellikler yapay zekadan bağımsız çalışır.

## Ekran Görüntüleri

> Buraya uygulamanın ekran görüntüleri eklenecek (Uçuşlar, Müşteriler, Rezervasyonlar ve yapay zeka arama).

## Yapay Zeka Kullanımı

- **Uygulama özelliği olarak:** Uçuş arama özelliği yerel bir dil modeli (Ollama / Qwen2.5) kullanır. Model, kullanıcı cümlesinden yalnızca yapılandırılmış bir arama filtresi (JSON) üretir; asıl filtreleme C# kodunda yapılır.
- **Geliştirme sürecinde:** Proje geliştirilirken kod yardımı için yapay zeka asistanından (Claude) yararlanılmıştır.

## Geliştirici

**Amr Mohammed** — Nesne Tabanlı Programlama Dönem Projesi
