using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using WinFormsApp1.AI;
using WinFormsApp1.Business;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class Form1 : XtraForm
    {
        private readonly UcusManager ucusManager = new UcusManager();
        private readonly MusteriManager musteriManager = new MusteriManager();
        private readonly RezervasyonManager rezervasyonManager = new RezervasyonManager();
        private readonly IAiAsistan aiAsistan = new OllamaAsistan();

        private readonly XtraTabControl tabControl = new XtraTabControl();

        // Üst başlık (banner) ve tema seçici
        private readonly BannerPanel bannerPanel = new BannerPanel();
        private System.Drawing.Image? bannerResmi;
        private readonly ComboBoxEdit cmbTema = new ComboBoxEdit();

        // Ana sayfa (istatistik kartları ve grafik)
        private readonly LabelControl lblUcusSayisi = new LabelControl { Text = "0" };
        private readonly LabelControl lblMusteriSayisi = new LabelControl { Text = "0" };
        private readonly LabelControl lblRezSayisi = new LabelControl { Text = "0" };
        private readonly LabelControl lblDoluluk = new LabelControl { Text = "% 0" };
        private readonly ChartControl chartRez = new ChartControl();

        // Uçuşlar sekmesi
        private readonly GridControl gridUcus = new GridControl();
        private readonly GridView viewUcus;
        private readonly TextEdit txtKalkis = new TextEdit();
        private readonly TextEdit txtVaris = new TextEdit();
        private readonly DateEdit dtZaman = new DateEdit();
        private readonly SpinEdit spnFiyat = new SpinEdit();
        private readonly SpinEdit spnKapasite = new SpinEdit();

        // Müşteriler sekmesi
        private readonly GridControl gridMusteri = new GridControl();
        private readonly GridView viewMusteri;
        private readonly TextEdit txtAd = new TextEdit();
        private readonly TextEdit txtSoyad = new TextEdit();
        private readonly TextEdit txtTc = new TextEdit();
        private readonly TextEdit txtTelefon = new TextEdit();

        // Rezervasyon sekmesi
        private readonly GridControl gridRez = new GridControl();
        private readonly GridView viewRez;
        private readonly LookUpEdit lueMusteri = new LookUpEdit();
        private readonly LookUpEdit lueUcus = new LookUpEdit();
        private readonly TextEdit txtKoltuk = new TextEdit();
        private readonly TextEdit txtAi = new TextEdit();
        private readonly SimpleButton btnAiAra = new SimpleButton();
        private readonly LabelControl lblAiDurum = new LabelControl();

        public Form1()
        {
            InitializeComponent();

            // Tasarımcıdaki boş gri kutuyu kaldır; arayüzü kodla oluşturuyoruz
            Controls.Clear();

            try
            {
                DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle("WXI");
            }
            catch
            {
                // Tema bulunamazsa varsayılan temayla devam edilir
            }

            viewUcus = YeniGorunum(gridUcus);
            viewMusteri = YeniGorunum(gridMusteri);
            viewRez = YeniGorunum(gridRez);

            Text = "Uçak Bileti Rezervasyon Sistemi";
            ClientSize = new Size(1050, 720);
            StartPosition = FormStartPosition.CenterScreen;

            ArayuzuOlustur();

            try
            {
                YukleHepsi();
            }
            catch (Exception ex)
            {
                Hata("Veriler yüklenemedi: " + ex.Message);
            }
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
        }

        // ---------- Yardımcılar ----------
        private static GridView YeniGorunum(GridControl grid)
        {
            grid.Dock = DockStyle.Fill;
            GridView view = new GridView(grid);
            grid.MainView = view;
            view.OptionsBehavior.Editable = false;
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.ColumnAutoWidth = true;
            return view;
        }

        private static LabelControl Etiket(string metin, int x, int y)
        {
            return new LabelControl { Text = metin, Left = x, Top = y };
        }

        private static SimpleButton YeniDugme(string metin, int x, int y, int genislik)
        {
            return new SimpleButton { Text = metin, Left = x, Top = y, Width = genislik, Height = 32 };
        }

        private static void Hata(string mesaj)
        {
            XtraMessageBox.Show(mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static void Bilgi(string mesaj)
        {
            XtraMessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static bool Onay(string soru)
        {
            return XtraMessageBox.Show(soru, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private static void Baslik(GridView view, string alan, string baslik)
        {
            var kolon = view.Columns[alan];
            if (kolon != null) kolon.Caption = baslik;
        }

        private static void Gizle(GridView view, string alan)
        {
            var kolon = view.Columns[alan];
            if (kolon != null) kolon.Visible = false;
        }

        private static int SecimId(LookUpEdit lue)
        {
            return lue.EditValue is int id ? id : 0;
        }

        private static void LookUpHazirla(LookUpEdit lue)
        {
            lue.Properties.DisplayMember = "Metin";
            lue.Properties.ValueMember = "Id";
            lue.Properties.Columns.Clear();
            lue.Properties.Columns.Add(new LookUpColumnInfo("Metin"));
            lue.Properties.ShowHeader = false;
            lue.Properties.NullText = "";
            lue.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        }

        // Genel (generic) metot: BaseEntity'den türeyen her liste için çalışır.
        // Çok biçimlilik: Ozet() her sınıfta farklı çalışır.
        private static List<SecimOgesi> OgeListesi<T>(IEnumerable<T> liste) where T : BaseEntity
        {
            return liste.Select(x => new SecimOgesi(x.Id, x.Ozet())).ToList();
        }

        private static object? SecimiBul(List<SecimOgesi> liste, object? oncekiId)
        {
            if (oncekiId is int id && liste.Exists(o => o.Id == id))
                return id;
            return liste.Count > 0 ? liste[0].Id : null;
        }

        // ---------- Arayüz ----------
        private void ArayuzuOlustur()
        {
            tabControl.Dock = DockStyle.Fill;
            tabControl.TabPages.Add(AnaSayfaSekmesi());
            tabControl.TabPages.Add(UcusSekmesi());
            tabControl.TabPages.Add(MusteriSekmesi());
            tabControl.TabPages.Add(RezervasyonSekmesi());
            Controls.Add(tabControl);

            BannerOlustur();
            Controls.Add(bannerPanel);
        }

        // ---------- Üst başlık (banner) ve tema seçici ----------
        private void BannerOlustur()
        {
            bannerPanel.Dock = DockStyle.Top;
            bannerPanel.Height = 110;

            // banner.png dosyası varsa kullanılır; yoksa otomatik renk geçişi çizilir
            try
            {
                foreach (string ad in new[] { "banner.png", "banner.jpg", "banner.jpeg" })
                {
                    string yol = Path.Combine(AppContext.BaseDirectory, ad);
                    if (File.Exists(yol))
                    {
                        bannerResmi = System.Drawing.Image.FromFile(yol);
                        break;
                    }
                }
            }
            catch
            {
                bannerResmi = null;
            }

            bannerPanel.Paint += BannerCiz;

            System.Windows.Forms.Label baslik = new System.Windows.Forms.Label
            {
                Text = "Uçak Bileti Rezervasyon Sistemi",
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                AutoSize = true,
                Left = 20,
                Top = 16
            };
            System.Windows.Forms.Label altBaslik = new System.Windows.Forms.Label
            {
                Text = "Uçuş, müşteri ve rezervasyon yönetimi  |  Yapay zeka destekli uçuş arama",
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F),
                AutoSize = true,
                Left = 24,
                Top = 68
            };
            System.Windows.Forms.Label temaYazi = new System.Windows.Forms.Label
            {
                Text = "Tema:",
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = true,
                Top = 20
            };

            foreach (DevExpress.Skins.SkinContainer skin in DevExpress.Skins.SkinManager.Default.Skins)
            {
                cmbTema.Properties.Items.Add(skin.SkinName);
            }
            cmbTema.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            cmbTema.Width = 170;
            cmbTema.Top = 16;
            cmbTema.EditValue = "WXI";
            cmbTema.SelectedIndexChanged += (s, e) =>
            {
                try
                {
                    DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle(cmbTema.Text);
                }
                catch
                {
                    // Seçilen tema uygulanamazsa mevcut tema korunur
                }
            };

            bannerPanel.Controls.Add(baslik);
            bannerPanel.Controls.Add(altBaslik);
            bannerPanel.Controls.Add(temaYazi);
            bannerPanel.Controls.Add(cmbTema);

            void TemaKonumla()
            {
                cmbTema.Left = bannerPanel.Width - cmbTema.Width - 20;
                temaYazi.Left = cmbTema.Left - temaYazi.Width - 8;
            }
            bannerPanel.Resize += (s, e) => TemaKonumla();
            TemaKonumla();
        }

        private void BannerCiz(object? sender, PaintEventArgs e)
        {
            Rectangle alan = bannerPanel.ClientRectangle;
            if (alan.Width <= 0 || alan.Height <= 0) return;

            if (bannerResmi != null)
            {
                // Resmi oranını bozmadan alanı dolduracak şekilde çiz
                float oran = Math.Max((float)alan.Width / bannerResmi.Width, (float)alan.Height / bannerResmi.Height);
                int genislik = (int)(bannerResmi.Width * oran);
                int yukseklik = (int)(bannerResmi.Height * oran);
                e.Graphics.DrawImage(bannerResmi, (alan.Width - genislik) / 2, (alan.Height - yukseklik) / 2, genislik, yukseklik);

                // Yazıların okunması için soldan sağa şeffaflaşan koyu katman
                using (LinearGradientBrush katman = new LinearGradientBrush(alan, Color.FromArgb(150, 0, 0, 0), Color.FromArgb(0, 0, 0, 0), LinearGradientMode.Horizontal))
                {
                    e.Graphics.FillRectangle(katman, alan);
                }
            }
            else
            {
                using (LinearGradientBrush firca = new LinearGradientBrush(alan, Color.FromArgb(18, 62, 120), Color.FromArgb(240, 140, 50), LinearGradientMode.Horizontal))
                {
                    e.Graphics.FillRectangle(firca, alan);
                }
            }
        }

        // ---------- Ana sayfa (istatistikler ve grafik) ----------
        private XtraTabPage AnaSayfaSekmesi()
        {
            XtraTabPage sayfa = new XtraTabPage { Text = "Ana Sayfa" };
            PanelControl kartlar = new PanelControl { Dock = DockStyle.Top, Height = 135 };

            kartlar.Controls.Add(Kart("Toplam Uçuş", lblUcusSayisi, 15, Color.FromArgb(0, 120, 215)));
            kartlar.Controls.Add(Kart("Toplam Müşteri", lblMusteriSayisi, 260, Color.FromArgb(16, 137, 62)));
            kartlar.Controls.Add(Kart("Toplam Rezervasyon", lblRezSayisi, 505, Color.FromArgb(232, 118, 20)));
            kartlar.Controls.Add(Kart("Doluluk Oranı", lblDoluluk, 750, Color.FromArgb(142, 68, 173)));

            chartRez.Dock = DockStyle.Fill;
            chartRez.Titles.Add(new ChartTitle { Text = "Uçuşlara Göre Rezervasyon Sayısı" });
            chartRez.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;

            sayfa.Controls.Add(chartRez);
            sayfa.Controls.Add(kartlar);
            return sayfa;
        }

        private PanelControl Kart(string baslik, LabelControl sayiEtiketi, int x, Color renk)
        {
            PanelControl kart = new PanelControl { Left = x, Top = 15, Width = 235, Height = 100 };

            sayiEtiketi.Left = 15;
            sayiEtiketi.Top = 12;
            sayiEtiketi.Appearance.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            sayiEtiketi.Appearance.ForeColor = renk;

            LabelControl aciklama = new LabelControl { Text = baslik, Left = 17, Top = 70 };

            kart.Controls.Add(sayiEtiketi);
            kart.Controls.Add(aciklama);
            return kart;
        }

        private void AnaSayfayiGuncelle(List<Ucus> ucuslar, List<Musteri> musteriler, List<Rezervasyon> rezervasyonlar)
        {
            lblUcusSayisi.Text = ucuslar.Count.ToString();
            lblMusteriSayisi.Text = musteriler.Count.ToString();
            lblRezSayisi.Text = rezervasyonlar.Count.ToString();

            int toplamKapasite = ucuslar.Sum(u => u.Kapasite);
            double oran = toplamKapasite > 0 ? rezervasyonlar.Count * 100.0 / toplamKapasite : 0;
            lblDoluluk.Text = "% " + oran.ToString("0.0");

            Series seri = new Series("Rezervasyon Sayısı", DevExpress.XtraCharts.ViewType.Bar);
            foreach (Ucus u in ucuslar)
            {
                int adet = rezervasyonlar.Count(r => r.UcusID == u.UcusID);
                seri.Points.Add(new SeriesPoint(u.KalkisYeri + " - " + u.VarisYeri + " (#" + u.UcusID + ")", adet));
            }
            seri.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;

            chartRez.Series.Clear();
            chartRez.Series.Add(seri);
        }

        // ---------- Excel / PDF dışa aktarma ----------
        private void DisaAktar(GridView view, string dosyaAdi, bool excel)
        {
            using (SaveFileDialog kaydet = new SaveFileDialog())
            {
                kaydet.FileName = dosyaAdi;
                kaydet.Filter = excel ? "Excel dosyası (*.xlsx)|*.xlsx" : "PDF dosyası (*.pdf)|*.pdf";

                if (kaydet.ShowDialog() != DialogResult.OK) return;

                try
                {
                    if (excel)
                        view.ExportToXlsx(kaydet.FileName);
                    else
                        view.ExportToPdf(kaydet.FileName);

                    if (Onay("Dosya kaydedildi. Şimdi açılsın mı?"))
                    {
                        Process.Start(new ProcessStartInfo(kaydet.FileName) { UseShellExecute = true });
                    }
                }
                catch (Exception ex)
                {
                    Hata("Dışa aktarma başarısız: " + ex.Message);
                }
            }
        }

        private XtraTabPage UcusSekmesi()
        {
            XtraTabPage sayfa = new XtraTabPage { Text = "Uçuşlar" };
            PanelControl ust = new PanelControl { Dock = DockStyle.Top, Height = 130 };

            txtKalkis.SetBounds(10, 35, 130, 24);
            txtVaris.SetBounds(150, 35, 130, 24);

            dtZaman.SetBounds(290, 35, 170, 24);
            dtZaman.Properties.VistaEditTime = DevExpress.Utils.DefaultBoolean.True;
            dtZaman.Properties.Mask.EditMask = "yyyy-MM-dd HH:mm";
            dtZaman.Properties.Mask.UseMaskAsDisplayFormat = true;
            dtZaman.DateTime = DateTime.Now.AddDays(1);

            spnFiyat.SetBounds(470, 35, 110, 24);
            spnFiyat.Properties.IsFloatValue = true;
            spnFiyat.Properties.MinValue = 0;
            spnFiyat.Properties.MaxValue = 1000000;
            spnFiyat.Properties.Increment = 50;
            spnFiyat.Properties.Mask.EditMask = "n2";
            spnFiyat.Properties.Mask.UseMaskAsDisplayFormat = true;

            spnKapasite.SetBounds(590, 35, 90, 24);
            spnKapasite.Properties.IsFloatValue = false;
            spnKapasite.Properties.MinValue = 1;
            spnKapasite.Properties.MaxValue = 1000;
            spnKapasite.Properties.Mask.EditMask = "n0";
            spnKapasite.Properties.Mask.UseMaskAsDisplayFormat = true;
            spnKapasite.Value = 150;

            SimpleButton btnEkle = YeniDugme("Uçuş Ekle", 10, 80, 110);
            SimpleButton btnGuncelle = YeniDugme("Seçiliyi Güncelle", 130, 80, 140);
            SimpleButton btnSil = YeniDugme("Seçiliyi Sil", 280, 80, 120);
            btnEkle.Click += BtnUcusEkle_Click;
            btnGuncelle.Click += BtnUcusGuncelle_Click;
            btnSil.Click += BtnUcusSil_Click;
            SimpleButton btnExcel = YeniDugme("Excel'e Aktar", 430, 80, 110);
            SimpleButton btnPdf = YeniDugme("PDF'e Aktar", 550, 80, 110);
            btnExcel.Click += (s, e) => DisaAktar(viewUcus, "Ucuslar", true);
            btnPdf.Click += (s, e) => DisaAktar(viewUcus, "Ucuslar", false);

            viewUcus.RowClick += (s, e) => UcusFormunuDoldur(viewUcus.GetRow(e.RowHandle));

            ust.Controls.AddRange(new Control[]
            {
                Etiket("Kalkış Yeri", 10, 12), Etiket("Varış Yeri", 150, 12), Etiket("Kalkış Zamanı", 290, 12),
                Etiket("Fiyat (TL)", 470, 12), Etiket("Kapasite", 590, 12),
                txtKalkis, txtVaris, dtZaman, spnFiyat, spnKapasite, btnEkle, btnGuncelle, btnSil, btnExcel, btnPdf
            });

            sayfa.Controls.Add(gridUcus);
            sayfa.Controls.Add(ust);
            return sayfa;
        }

        private XtraTabPage MusteriSekmesi()
        {
            XtraTabPage sayfa = new XtraTabPage { Text = "Müşteriler" };
            PanelControl ust = new PanelControl { Dock = DockStyle.Top, Height = 130 };

            txtAd.SetBounds(10, 35, 130, 24);
            txtSoyad.SetBounds(150, 35, 130, 24);
            txtTc.SetBounds(290, 35, 140, 24);
            txtTc.Properties.MaxLength = 15;
            txtTelefon.SetBounds(440, 35, 140, 24);

            SimpleButton btnEkle = YeniDugme("Müşteri Ekle", 10, 80, 120);
            SimpleButton btnGuncelle = YeniDugme("Seçiliyi Güncelle", 140, 80, 140);
            SimpleButton btnSil = YeniDugme("Seçiliyi Sil", 290, 80, 120);
            btnEkle.Click += BtnMusteriEkle_Click;
            btnGuncelle.Click += BtnMusteriGuncelle_Click;
            btnSil.Click += BtnMusteriSil_Click;
            SimpleButton btnExcel = YeniDugme("Excel'e Aktar", 440, 80, 110);
            SimpleButton btnPdf = YeniDugme("PDF'e Aktar", 560, 80, 110);
            btnExcel.Click += (s, e) => DisaAktar(viewMusteri, "Musteriler", true);
            btnPdf.Click += (s, e) => DisaAktar(viewMusteri, "Musteriler", false);

            viewMusteri.RowClick += (s, e) => MusteriFormunuDoldur(viewMusteri.GetRow(e.RowHandle));

            ust.Controls.AddRange(new Control[]
            {
                Etiket("Ad", 10, 12), Etiket("Soyad", 150, 12), Etiket("TC Kimlik No (11 hane)", 290, 12), Etiket("Telefon", 440, 12),
                txtAd, txtSoyad, txtTc, txtTelefon, btnEkle, btnGuncelle, btnSil, btnExcel, btnPdf
            });

            sayfa.Controls.Add(gridMusteri);
            sayfa.Controls.Add(ust);
            return sayfa;
        }

        private XtraTabPage RezervasyonSekmesi()
        {
            XtraTabPage sayfa = new XtraTabPage { Text = "Rezervasyonlar" };
            PanelControl ust = new PanelControl { Dock = DockStyle.Top, Height = 205 };

            lueMusteri.SetBounds(10, 35, 250, 24);
            LookUpHazirla(lueMusteri);
            lueUcus.SetBounds(270, 35, 440, 24);
            LookUpHazirla(lueUcus);
            txtKoltuk.SetBounds(720, 35, 90, 24);
            txtKoltuk.Properties.MaxLength = 4;

            SimpleButton btnYap = YeniDugme("Rezervasyon Yap", 10, 80, 140);
            SimpleButton btnGuncelle = YeniDugme("Seçiliyi Güncelle", 160, 80, 140);
            SimpleButton btnIptal = YeniDugme("Seçiliyi İptal Et", 310, 80, 140);
            btnYap.Click += BtnRezervasyonYap_Click;
            btnGuncelle.Click += BtnRezervasyonGuncelle_Click;
            btnIptal.Click += BtnRezervasyonIptal_Click;
            SimpleButton btnExcel = YeniDugme("Excel'e Aktar", 480, 80, 110);
            SimpleButton btnPdf = YeniDugme("PDF'e Aktar", 600, 80, 110);
            btnExcel.Click += (s, e) => DisaAktar(viewRez, "Rezervasyonlar", true);
            btnPdf.Click += (s, e) => DisaAktar(viewRez, "Rezervasyonlar", false);

            // Müşteri için yapay zeka ile akıllı uçuş arama
            txtAi.SetBounds(10, 145, 560, 24);
            txtAi.Properties.NullValuePrompt = "Örn: İstanbul'dan Ankara'ya en ucuz uçuş";
            txtAi.Properties.NullValuePromptShowForEmptyValue = true;
            btnAiAra.Text = "Yapay Zeka ile Uçuş Ara";
            btnAiAra.SetBounds(580, 142, 170, 30);
            btnAiAra.Click += BtnAiAra_Click;
            SimpleButton btnTumu = YeniDugme("Tüm Uçuşları Göster", 760, 142, 150);
            btnTumu.Click += (s, e) =>
            {
                txtAi.Text = "";
                lblAiDurum.Text = "";
                YukleHepsi();
            };
            lblAiDurum.Left = 10;
            lblAiDurum.Top = 180;

            viewRez.RowClick += (s, e) => RezervasyonFormunuDoldur(viewRez.GetRow(e.RowHandle));

            ust.Controls.AddRange(new Control[]
            {
                Etiket("Müşteri", 10, 12), Etiket("Uçuş", 270, 12), Etiket("Koltuk No (örn. 12A)", 720, 12),
                lueMusteri, lueUcus, txtKoltuk, btnYap, btnGuncelle, btnIptal, btnExcel, btnPdf,
                Etiket("Akıllı Uçuş Arama (yapay zeka ile doğal dilde arama; sonuçlar yukarıdaki Uçuş listesine yüklenir)", 10, 122),
                txtAi, btnAiAra, btnTumu, lblAiDurum
            });

            sayfa.Controls.Add(gridRez);
            sayfa.Controls.Add(ust);
            return sayfa;
        }

        // ---------- Veri yükleme ----------
        private void YukleHepsi()
        {
            object? oncekiMusteri = lueMusteri.EditValue;
            object? oncekiUcus = lueUcus.EditValue;

            var ucuslar = ucusManager.GetAllUcuslar();
            var musteriler = musteriManager.GetAllMusteriler();
            var rezervasyonlar = rezervasyonManager.GetAllRezervasyonlar();

            gridUcus.DataSource = ucuslar;
            gridMusteri.DataSource = musteriler;
            gridRez.DataSource = rezervasyonManager.GetDetayliListe();
            SutunlariDuzenle();

            var musteriOgeleri = OgeListesi(musteriler);
            var ucusOgeleri = OgeListesi(ucuslar);

            lueMusteri.Properties.DataSource = musteriOgeleri;
            lueUcus.Properties.DataSource = ucusOgeleri;
            lueMusteri.EditValue = SecimiBul(musteriOgeleri, oncekiMusteri);
            lueUcus.EditValue = SecimiBul(ucusOgeleri, oncekiUcus);
            lblAiDurum.Text = "";

            AnaSayfayiGuncelle(ucuslar, musteriler, rezervasyonlar);
        }

        private void SutunlariDuzenle()
        {
            Baslik(viewUcus, "UcusID", "No");
            Baslik(viewUcus, "KalkisYeri", "Kalkış Yeri");
            Baslik(viewUcus, "VarisYeri", "Varış Yeri");
            Baslik(viewUcus, "KalkisZamani", "Kalkış Zamanı");
            Baslik(viewUcus, "Fiyat", "Fiyat (TL)");
            Baslik(viewUcus, "Kapasite", "Kapasite");

            Baslik(viewMusteri, "MusteriID", "No");
            Baslik(viewMusteri, "TC_Kimlik", "TC Kimlik No");

            Gizle(viewRez, "MusteriID");
            Gizle(viewRez, "UcusID");
            Baslik(viewRez, "RezervasyonID", "No");
            Baslik(viewRez, "Musteri", "Müşteri");
            Baslik(viewRez, "Ucus", "Uçuş");
            Baslik(viewRez, "KalkisZamani", "Kalkış Zamanı");
            Baslik(viewRez, "IslemTarihi", "İşlem Tarihi");
        }

        // ---------- Satıra tıklayınca formu doldurma ----------
        private void UcusFormunuDoldur(object? satir)
        {
            if (satir is not Ucus u) return;

            txtKalkis.Text = u.KalkisYeri;
            txtVaris.Text = u.VarisYeri;
            if (DateTime.TryParse(u.KalkisZamani, out DateTime zaman))
                dtZaman.DateTime = zaman;
            spnFiyat.Value = (decimal)u.Fiyat;
            spnKapasite.Value = Math.Max(1, Math.Min(1000, u.Kapasite));
        }

        private void MusteriFormunuDoldur(object? satir)
        {
            if (satir is not Musteri m) return;

            txtAd.Text = m.Ad;
            txtSoyad.Text = m.Soyad;
            txtTc.Text = m.TC_Kimlik;
            txtTelefon.Text = m.Telefon;
        }

        private void RezervasyonFormunuDoldur(object? satir)
        {
            if (satir is not DataRowView r) return;

            lueMusteri.EditValue = Convert.ToInt32(r["MusteriID"]);
            lueUcus.EditValue = Convert.ToInt32(r["UcusID"]);
            txtKoltuk.Text = r["Koltuk"].ToString();
        }

        // ---------- Uçuş olayları ----------
        private Ucus UcusFormdanOku()
        {
            return new Ucus
            {
                KalkisYeri = txtKalkis.Text.Trim(),
                VarisYeri = txtVaris.Text.Trim(),
                KalkisZamani = dtZaman.DateTime.ToString("yyyy-MM-dd HH:mm"),
                Fiyat = (double)spnFiyat.Value,
                Kapasite = (int)spnKapasite.Value
            };
        }

        private void BtnUcusEkle_Click(object? sender, EventArgs e)
        {
            try
            {
                ucusManager.AddUcus(UcusFormdanOku());
                txtKalkis.Text = "";
                txtVaris.Text = "";
                YukleHepsi();
            }
            catch (Exception ex)
            {
                Hata(ex.Message);
            }
        }

        private void BtnUcusGuncelle_Click(object? sender, EventArgs e)
        {
            if (viewUcus.GetFocusedRow() is not Ucus secili)
            {
                Bilgi("Güncellemek için tablodan bir uçuş seçin.");
                return;
            }

            try
            {
                Ucus ucus = UcusFormdanOku();
                ucus.UcusID = secili.UcusID;
                ucusManager.UpdateUcus(ucus);
                YukleHepsi();
                Bilgi("Uçuş güncellendi.");
            }
            catch (Exception ex)
            {
                Hata(ex.Message);
            }
        }

        private void BtnUcusSil_Click(object? sender, EventArgs e)
        {
            if (viewUcus.GetFocusedRow() is not Ucus secili)
            {
                Bilgi("Silmek için tablodan bir uçuş seçin.");
                return;
            }

            if (!Onay("Seçili uçuş silinsin mi?")) return;

            try
            {
                ucusManager.DeleteUcus(secili.UcusID);
                YukleHepsi();
            }
            catch (Exception ex)
            {
                Hata(ex.Message);
            }
        }

        // ---------- Müşteri olayları ----------
        private Musteri MusteriFormdanOku()
        {
            return new Musteri
            {
                Ad = txtAd.Text.Trim(),
                Soyad = txtSoyad.Text.Trim(),
                // Boşluk ve görünmez karakterleri temizle, sadece rakamları al
                TC_Kimlik = new string(txtTc.Text.Where(char.IsDigit).ToArray()),
                Telefon = txtTelefon.Text.Trim()
            };
        }

        private void BtnMusteriEkle_Click(object? sender, EventArgs e)
        {
            try
            {
                musteriManager.AddMusteri(MusteriFormdanOku());
                txtAd.Text = "";
                txtSoyad.Text = "";
                txtTc.Text = "";
                txtTelefon.Text = "";
                YukleHepsi();
            }
            catch (Exception ex)
            {
                Hata(ex.Message);
            }
        }

        private void BtnMusteriGuncelle_Click(object? sender, EventArgs e)
        {
            if (viewMusteri.GetFocusedRow() is not Musteri secili)
            {
                Bilgi("Güncellemek için tablodan bir müşteri seçin.");
                return;
            }

            try
            {
                Musteri musteri = MusteriFormdanOku();
                musteri.MusteriID = secili.MusteriID;
                musteriManager.UpdateMusteri(musteri);
                YukleHepsi();
                Bilgi("Müşteri güncellendi.");
            }
            catch (Exception ex)
            {
                Hata(ex.Message);
            }
        }

        private void BtnMusteriSil_Click(object? sender, EventArgs e)
        {
            if (viewMusteri.GetFocusedRow() is not Musteri secili)
            {
                Bilgi("Silmek için tablodan bir müşteri seçin.");
                return;
            }

            if (!Onay("Seçili müşteri silinsin mi?")) return;

            try
            {
                musteriManager.DeleteMusteri(secili.MusteriID);
                YukleHepsi();
            }
            catch (Exception ex)
            {
                Hata(ex.Message);
            }
        }

        // ---------- Rezervasyon olayları ----------
        private Rezervasyon RezervasyonFormdanOku()
        {
            return new Rezervasyon
            {
                MusteriID = SecimId(lueMusteri),
                UcusID = SecimId(lueUcus),
                KoltukNo = txtKoltuk.Text
            };
        }

        private async void BtnAiAra_Click(object? sender, EventArgs e)
        {
            string cumle = txtAi.Text.Trim();
            if (cumle.Length == 0)
            {
                Bilgi("Bir arama cümlesi yazın. Örnek: İstanbul'dan Ankara'ya en ucuz uçuş");
                return;
            }

            btnAiAra.Enabled = false;
            lblAiDurum.Text = "Yapay zeka düşünüyor... (ilk seferde birkaç saniye sürebilir)";

            try
            {
                AramaFiltresi filtre = await aiAsistan.FiltreOlusturAsync(cumle);
                List<Ucus> sonuc = ucusManager.Ara(filtre);

                // Bulunan uçuşları "Uçuş" listesine yükle; müşteri buradan seçip rezervasyon yapar
                var ogeler = OgeListesi(sonuc);
                lueUcus.Properties.DataSource = ogeler;
                lueUcus.EditValue = ogeler.Count > 0 ? ogeler[0].Id : null;

                lblAiDurum.Text = "Yapay zeka şunu anladı -> Kalkış: " + (filtre.Kalkis == "" ? "-" : filtre.Kalkis)
                    + " | Varış: " + (filtre.Varis == "" ? "-" : filtre.Varis)
                    + " | Maks. fiyat: " + (filtre.MaksFiyat > 0 ? filtre.MaksFiyat.ToString("0") + " TL" : "-")
                    + " | En ucuz: " + (filtre.EnUcuz ? "evet" : "hayır")
                    + "  =>  " + sonuc.Count + " uçuş bulundu";

                if (ogeler.Count > 0)
                {
                    lueUcus.ShowPopup();
                }
            }
            catch (Exception ex)
            {
                lblAiDurum.Text = "";
                Hata("Yapay zeka araması başarısız: " + ex.Message);
            }
            finally
            {
                btnAiAra.Enabled = true;
            }
        }

        private void BtnRezervasyonYap_Click(object? sender, EventArgs e)
        {
            try
            {
                rezervasyonManager.AddRezervasyon(RezervasyonFormdanOku());
                txtKoltuk.Text = "";
                YukleHepsi();
                Bilgi("Rezervasyon başarıyla oluşturuldu.");
            }
            catch (Exception ex)
            {
                Hata(ex.Message);
            }
        }

        private void BtnRezervasyonGuncelle_Click(object? sender, EventArgs e)
        {
            if (viewRez.GetFocusedRow() is not DataRowView satir)
            {
                Bilgi("Güncellemek için tablodan bir rezervasyon seçin.");
                return;
            }

            try
            {
                Rezervasyon rezervasyon = RezervasyonFormdanOku();
                rezervasyon.RezervasyonID = Convert.ToInt32(satir["RezervasyonID"]);
                rezervasyonManager.UpdateRezervasyon(rezervasyon);
                YukleHepsi();
                Bilgi("Rezervasyon güncellendi.");
            }
            catch (Exception ex)
            {
                Hata(ex.Message);
            }
        }

        private void BtnRezervasyonIptal_Click(object? sender, EventArgs e)
        {
            if (viewRez.GetFocusedRow() is not DataRowView satir)
            {
                Bilgi("İptal etmek için tablodan bir rezervasyon seçin.");
                return;
            }

            if (!Onay("Seçili rezervasyon iptal edilsin mi?")) return;

            try
            {
                rezervasyonManager.CancelRezervasyon(Convert.ToInt32(satir["RezervasyonID"]));
                YukleHepsi();
            }
            catch (Exception ex)
            {
                Hata(ex.Message);
            }
        }
    }

    // LookUpEdit (açılır liste) için basit seçenek sınıfı
    public class SecimOgesi
    {
        public int Id { get; }
        public string Metin { get; }

        public SecimOgesi(int id, string metin)
        {
            Id = id;
            Metin = metin;
        }

        public override string ToString() => Metin;
    }

    // Titremeden çizim yapan basit panel (üst başlık için)
    public class BannerPanel : Panel
    {
        public BannerPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
    }
}