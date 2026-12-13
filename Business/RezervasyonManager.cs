using System;
using System.Collections.Generic;
using System.Data;
using WinFormsApp1.DataAccess;
using WinFormsApp1.Models;

namespace WinFormsApp1.Business
{
    public class RezervasyonManager
    {
        private RezervasyonDAL rezervasyonDAL = new RezervasyonDAL();
        private UcusDAL ucusDAL = new UcusDAL();

        public List<Rezervasyon> GetAllRezervasyonlar()
        {
            return rezervasyonDAL.GetAll();
        }

        public DataTable GetDetayliListe()
        {
            return rezervasyonDAL.GetDetayli();
        }

        // Hem ekleme hem güncelleme için ortak doğrulama.
        // Yeni kayıtta RezervasyonID = 0 olduğundan hiçbir kayıt hariç tutulmaz.
        private void Dogrula(Rezervasyon rezervasyon)
        {
            if (rezervasyon.MusteriID <= 0 || rezervasyon.UcusID <= 0)
            {
                throw new Exception("Geçerli bir müşteri ve uçuş seçilmelidir!");
            }
            if (string.IsNullOrWhiteSpace(rezervasyon.KoltukNo))
            {
                throw new Exception("Koltuk numarası boş olamaz!");
            }

            rezervasyon.KoltukNo = rezervasyon.KoltukNo.Trim().ToUpper();

            Ucus? ucus = ucusDAL.GetById(rezervasyon.UcusID);
            if (ucus == null)
            {
                throw new Exception("Seçilen uçuş bulunamadı!");
            }

            // Uçak kapasitesi kontrolü
            if (rezervasyonDAL.CountByUcus(ucus.UcusID, rezervasyon.RezervasyonID) >= ucus.Kapasite)
            {
                throw new Exception("Bu uçuşta boş koltuk kalmadı!");
            }

            // Aynı koltuk iki kişiye satılamaz
            if (rezervasyonDAL.KoltukDoluMu(ucus.UcusID, rezervasyon.KoltukNo, rezervasyon.RezervasyonID))
            {
                throw new Exception("Bu koltuk (" + rezervasyon.KoltukNo + ") bu uçuşta zaten dolu!");
            }
        }

        public void AddRezervasyon(Rezervasyon rezervasyon)
        {
            Dogrula(rezervasyon);

            if (string.IsNullOrEmpty(rezervasyon.IslemTarihi))
            {
                rezervasyon.IslemTarihi = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            }

            rezervasyonDAL.Add(rezervasyon);
        }

        public void UpdateRezervasyon(Rezervasyon rezervasyon)
        {
            if (rezervasyon.RezervasyonID <= 0)
            {
                throw new Exception("Güncellenecek rezervasyon seçilmelidir!");
            }

            Dogrula(rezervasyon);
            rezervasyonDAL.Update(rezervasyon);
        }

        public void CancelRezervasyon(int rezervasyonId)
        {
            if (rezervasyonId <= 0)
            {
                throw new Exception("İptal edilecek rezervasyon seçilmelidir!");
            }

            rezervasyonDAL.Delete(rezervasyonId);
        }
    }
}