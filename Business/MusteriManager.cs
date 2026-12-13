using System;
using System.Collections.Generic;
using System.Linq;
using WinFormsApp1.DataAccess;
using WinFormsApp1.Models;

namespace WinFormsApp1.Business
{
    public class MusteriManager
    {
        private MusteriDAL musteriDAL = new MusteriDAL();
        private RezervasyonDAL rezervasyonDAL = new RezervasyonDAL();

        public List<Musteri> GetAllMusteriler()
        {
            return musteriDAL.GetAll();
        }

        private void Dogrula(Musteri musteri)
        {
            if (string.IsNullOrWhiteSpace(musteri.Ad) || string.IsNullOrWhiteSpace(musteri.Soyad))
            {
                throw new Exception("Müşteri adı ve soyadı boş olamaz!");
            }
            if (string.IsNullOrEmpty(musteri.TC_Kimlik) || musteri.TC_Kimlik.Length != 11 || !musteri.TC_Kimlik.All(char.IsDigit))
            {
                throw new Exception("TC Kimlik No 11 haneli ve sadece rakamlardan oluşmalıdır!");
            }
            // Yeni kayıtta MusteriID = 0 olduğundan hiçbir kayıt hariç tutulmaz
            if (musteriDAL.TcVarMi(musteri.TC_Kimlik, musteri.MusteriID))
            {
                throw new Exception("Bu TC Kimlik No ile kayıtlı bir müşteri zaten var!");
            }
        }

        public void AddMusteri(Musteri musteri)
        {
            Dogrula(musteri);
            musteriDAL.Add(musteri);
        }

        public void UpdateMusteri(Musteri musteri)
        {
            if (musteri.MusteriID <= 0)
            {
                throw new Exception("Güncellenecek müşteri seçilmelidir!");
            }

            Dogrula(musteri);
            musteriDAL.Update(musteri);
        }

        public void DeleteMusteri(int musteriId)
        {
            if (rezervasyonDAL.CountByMusteri(musteriId) > 0)
            {
                throw new Exception("Bu müşterinin rezervasyonları var. Önce rezervasyonları iptal edin!");
            }

            musteriDAL.Delete(musteriId);
        }
    }
}