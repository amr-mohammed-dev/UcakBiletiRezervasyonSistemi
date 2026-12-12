using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using WinFormsApp1.Business;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private readonly UcusManager ucusManager = new UcusManager();
        private readonly MusteriManager musteriManager = new MusteriManager();
        private readonly RezervasyonManager rezervasyonManager = new RezervasyonManager();

        private readonly TabControl tabControl = new TabControl();

        // Uçuşlar sekmesi
        private readonly DataGridView dgvUcus = YeniTablo();
        private readonly TextBox txtKalkis = new TextBox();
        private readonly TextBox txtVaris = new TextBox();
        private readonly DateTimePicker dtpZaman = new DateTimePicker();
        private readonly NumericUpDown nudFiyat = new NumericUpDown();
        private readonly NumericUpDown nudKapasite = new NumericUpDown();

        // Müşteriler sekmesi
        private readonly DataGridView dgvMusteri = YeniTablo();
        private readonly TextBox txtAd = new TextBox();
        private readonly TextBox txtSoyad = new TextBox();
        private readonly TextBox txtTc = new TextBox();
        private readonly TextBox txtTelefon = new TextBox();

        // Rezervasyon sekmesi
        private readonly DataGridView dgvRez = YeniTablo();
        private readonly ComboBox cmbMusteri = new ComboBox();
        private readonly ComboBox cmbUcus = new ComboBox();
        private readonly TextBox txtKoltuk = new TextBox();

        private class Oge
        {
            public int Id { get; }
            public string Metin { get; }
            public Oge(int id, string metin) { Id = id; Metin = metin; }
            public override string ToString() => Metin;
        }

        public Form1()
        {
            InitializeComponent();

            // Tasarımcıdaki boş gri kutuyu kaldır; arayüzü kodla oluşturuyoruz
            Controls.Clear();

            Text = "Uçak Bileti Rezervasyon Sistemi";
            ClientSize = new Size(1000, 560);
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
        private static DataGridView YeniTablo()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = SystemColors.Window
            };
        }

        private static Label Etiket(string metin, int x, int y)
        {
            return new Label { Text = metin, Left = x, Top = y, AutoSize = true };
        }

        private static Button YeniDugme(string metin, int x, int y, int genislik)
        {
            return new Button { Text = metin, Left = x, Top = y, Width = genislik, Height = 32 };
        }

        private static void Hata(string mesaj)
        {
            MessageBox.Show(mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static void Bilgi(string mesaj)
        {
            MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ---------- Arayüz ----------
        private void ArayuzuOlustur()
        {
            tabControl.Dock = DockStyle.Fill;
            tabControl.TabPages.Add(UcusSekmesi());
            tabControl.TabPages.Add(MusteriSekmesi());
            tabControl.TabPages.Add(RezervasyonSekmesi());
            Controls.Add(tabControl);
        }

        private TabPage UcusSekmesi()
        {
            TabPage sayfa = new TabPage("Uçuşlar");
            Panel ust = new Panel { Dock = DockStyle.Top, Height = 115 };

            txtKalkis.SetBounds(10, 35, 130, 25);
            txtVaris.SetBounds(150, 35, 130, 25);

            dtpZaman.SetBounds(290, 35, 170, 25);
            dtpZaman.Format = DateTimePickerFormat.Custom;
            dtpZaman.CustomFormat = "yyyy-MM-dd HH:mm";
            dtpZaman.Value = DateTime.Now.AddDays(1);

            nudFiyat.SetBounds(470, 35, 100, 25);
            nudFiyat.DecimalPlaces = 2;
            nudFiyat.Maximum = 1000000;
            nudFiyat.Minimum = 0;

            nudKapasite.SetBounds(580, 35, 80, 25);
            nudKapasite.Minimum = 1;
            nudKapasite.Maximum = 1000;
            nudKapasite.Value = 150;

            Button btnEkle = YeniDugme("Uçuş Ekle", 10, 72, 110);
            Button btnSil = YeniDugme("Seçili Uçuşu Sil", 130, 72, 140);
            btnEkle.Click += BtnUcusEkle_Click;
            btnSil.Click += BtnUcusSil_Click;

            ust.Controls.AddRange(new Control[]
            {
                Etiket("Kalkış Yeri", 10, 12), Etiket("Varış Yeri", 150, 12), Etiket("Kalkış Zamanı", 290, 12),
                Etiket("Fiyat (TL)", 470, 12), Etiket("Kapasite", 580, 12),
                txtKalkis, txtVaris, dtpZaman, nudFiyat, nudKapasite, btnEkle, btnSil
            });

            sayfa.Controls.Add(dgvUcus);
            sayfa.Controls.Add(ust);
            return sayfa;
        }

        private TabPage MusteriSekmesi()
        {
            TabPage sayfa = new TabPage("Müşteriler");
            Panel ust = new Panel { Dock = DockStyle.Top, Height = 115 };

            txtAd.SetBounds(10, 35, 130, 25);
            txtSoyad.SetBounds(150, 35, 130, 25);
            txtTc.SetBounds(290, 35, 130, 25);
            txtTc.MaxLength = 11;
            txtTelefon.SetBounds(430, 35, 130, 25);

            Button btnEkle = YeniDugme("Müşteri Ekle", 10, 72, 120);
            Button btnSil = YeniDugme("Seçili Müşteriyi Sil", 140, 72, 160);
            btnEkle.Click += BtnMusteriEkle_Click;
            btnSil.Click += BtnMusteriSil_Click;

            ust.Controls.AddRange(new Control[]
            {
                Etiket("Ad", 10, 12), Etiket("Soyad", 150, 12), Etiket("TC Kimlik No", 290, 12), Etiket("Telefon", 430, 12),
                txtAd, txtSoyad, txtTc, txtTelefon, btnEkle, btnSil
            });

            sayfa.Controls.Add(dgvMusteri);
            sayfa.Controls.Add(ust);
            return sayfa;
        }

        private TabPage RezervasyonSekmesi()
        {
            TabPage sayfa = new TabPage("Rezervasyonlar");
            Panel ust = new Panel { Dock = DockStyle.Top, Height = 115 };

            cmbMusteri.SetBounds(10, 35, 220, 25);
            cmbMusteri.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUcus.SetBounds(240, 35, 400, 25);
            cmbUcus.DropDownStyle = ComboBoxStyle.DropDownList;
            txtKoltuk.SetBounds(650, 35, 80, 25);
            txtKoltuk.MaxLength = 4;

            Button btnYap = YeniDugme("Rezervasyon Yap", 10, 72, 140);
            Button btnIptal = YeniDugme("Seçili Rezervasyonu İptal Et", 160, 72, 200);
            btnYap.Click += BtnRezervasyonYap_Click;
            btnIptal.Click += BtnRezervasyonIptal_Click;

            ust.Controls.AddRange(new Control[]
            {
                Etiket("Müşteri", 10, 12), Etiket("Uçuş", 240, 12), Etiket("Koltuk No (örn. 12A)", 650, 12),
                cmbMusteri, cmbUcus, txtKoltuk, btnYap, btnIptal
            });

            sayfa.Controls.Add(dgvRez);
            sayfa.Controls.Add(ust);
            return sayfa;
        }

        // ---------- Veri yükleme ----------
        private void YukleHepsi()
        {
            var ucuslar = ucusManager.GetAllUcuslar();
            var musteriler = musteriManager.GetAllMusteriler();

            dgvUcus.DataSource = ucuslar;
            dgvMusteri.DataSource = musteriler;
            dgvRez.DataSource = rezervasyonManager.GetDetayliListe();

            cmbMusteri.Items.Clear();
            foreach (Musteri m in musteriler)
                cmbMusteri.Items.Add(new Oge(m.MusteriID, m.Ad + " " + m.Soyad + " (" + m.TC_Kimlik + ")"));

            cmbUcus.Items.Clear();
            foreach (Ucus u in ucuslar)
                cmbUcus.Items.Add(new Oge(u.UcusID, u.KalkisYeri + " - " + u.VarisYeri + " | " + u.KalkisZamani + " | " + u.Fiyat.ToString("0.00") + " TL"));

            if (cmbMusteri.Items.Count > 0) cmbMusteri.SelectedIndex = 0;
            if (cmbUcus.Items.Count > 0) cmbUcus.SelectedIndex = 0;
        }

        // ---------- Uçuş olayları ----------
        private void BtnUcusEkle_Click(object? sender, EventArgs e)
        {
            try
            {
                Ucus ucus = new Ucus
                {
                    KalkisYeri = txtKalkis.Text.Trim(),
                    VarisYeri = txtVaris.Text.Trim(),
                    KalkisZamani = dtpZaman.Value.ToString("yyyy-MM-dd HH:mm"),
                    Fiyat = (double)nudFiyat.Value,
                    Kapasite = (int)nudKapasite.Value
                };

                ucusManager.AddUcus(ucus);
                txtKalkis.Clear();
                txtVaris.Clear();
                YukleHepsi();
            }
            catch (Exception ex)
            {
                Hata(ex.Message);
            }
        }

        private void BtnUcusSil_Click(object? sender, EventArgs e)
        {
            if (dgvUcus.CurrentRow?.DataBoundItem is not Ucus secili)
            {
                Bilgi("Silmek için tablodan bir uçuş seçin.");
                return;
            }

            if (MessageBox.Show("Seçili uçuş silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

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
        private void BtnMusteriEkle_Click(object? sender, EventArgs e)
        {
            try
            {
                Musteri musteri = new Musteri
                {
                    Ad = txtAd.Text.Trim(),
                    Soyad = txtSoyad.Text.Trim(),
                    TC_Kimlik = txtTc.Text.Trim(),
                    Telefon = txtTelefon.Text.Trim()
                };

                musteriManager.AddMusteri(musteri);
                txtAd.Clear();
                txtSoyad.Clear();
                txtTc.Clear();
                txtTelefon.Clear();
                YukleHepsi();
            }
            catch (Exception ex)
            {
                Hata(ex.Message);
            }
        }

        private void BtnMusteriSil_Click(object? sender, EventArgs e)
        {
            if (dgvMusteri.CurrentRow?.DataBoundItem is not Musteri secili)
            {
                Bilgi("Silmek için tablodan bir müşteri seçin.");
                return;
            }

            if (MessageBox.Show("Seçili müşteri silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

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
        private void BtnRezervasyonYap_Click(object? sender, EventArgs e)
        {
            try
            {
                Oge? musteri = cmbMusteri.SelectedItem as Oge;
                Oge? ucus = cmbUcus.SelectedItem as Oge;

                Rezervasyon rezervasyon = new Rezervasyon
                {
                    MusteriID = musteri?.Id ?? 0,
                    UcusID = ucus?.Id ?? 0,
                    KoltukNo = txtKoltuk.Text
                };

                rezervasyonManager.AddRezervasyon(rezervasyon);
                txtKoltuk.Clear();
                YukleHepsi();
                Bilgi("Rezervasyon başarıyla oluşturuldu.");
            }
            catch (Exception ex)
            {
                Hata(ex.Message);
            }
        }

        private void BtnRezervasyonIptal_Click(object? sender, EventArgs e)
        {
            if (dgvRez.CurrentRow?.DataBoundItem is not DataRowView satir)
            {
                Bilgi("İptal etmek için tablodan bir rezervasyon seçin.");
                return;
            }

            if (MessageBox.Show("Seçili rezervasyon iptal edilsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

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
}