using System;
using System.Collections.Generic;
using WinFormsApp1.DataAccess;
using WinFormsApp1.Models;

namespace WinFormsApp1.Business
{
    public class UcusManager
    {
        private IRepository<Ucus> ucusDAL = new UcusDAL();
        private RezervasyonDAL rezervasyonDAL = new RezervasyonDAL();

        public List<Ucus> GetAllUcuslar()
        {
            return ucusDAL.GetAll();
        }

        private void Dogrula(Ucus ucus)
        {
            if (string.IsNullOrWhiteSpace(ucus.KalkisYeri) || string.IsNullOrWhiteSpace(ucus.VarisYeri))
            {
                throw new Exception("Kalkış ve varış yeri boş bırakılamaz!");
            }
            if (ucus.KalkisYeri.Trim().ToLower() == ucus.VarisYeri.Trim().ToLower())
            {
                throw new Exception("Kalkış ve varış yeri aynı olamaz!");
            }
            if (ucus.Fiyat <= 0)
            {
                throw new Exception("Fiyat 0'dan büyük olmalıdır!");
            }
            if (ucus.Kapasite <= 0)
            {
                throw new Exception("Kapasite 0'dan büyük olmalıdır!");
            }
        }

        public void AddUcus(Ucus ucus)
        {
            Dogrula(ucus);
            ucusDAL.Add(ucus);
        }

        public void UpdateUcus(Ucus ucus)
        {
            if (ucus.UcusID <= 0)
            {
                throw new Exception("Güncellenecek uçuş seçilmelidir!");
            }

            Dogrula(ucus);

            // Mevcut rezervasyon sayısından küçük kapasite verilemez
            int mevcutRezervasyon = rezervasyonDAL.CountByUcus(ucus.UcusID);
            if (ucus.Kapasite < mevcutRezervasyon)
            {
                throw new Exception("Kapasite, mevcut rezervasyon sayısından (" + mevcutRezervasyon + ") küçük olamaz!");
            }

            ucusDAL.Update(ucus);
        }

        public void DeleteUcus(int ucusId)
        {
            if (rezervasyonDAL.CountByUcus(ucusId) > 0)
            {
                throw new Exception("Bu uçuşa ait rezervasyonlar var. Önce rezervasyonları iptal edin!");
            }

            ucusDAL.Delete(ucusId);
        }
    }
}