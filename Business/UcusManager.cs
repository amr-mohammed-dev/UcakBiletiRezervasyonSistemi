using System;
using System.Collections.Generic;
using WinFormsApp1.DataAccess;
using WinFormsApp1.Models;

namespace WinFormsApp1.Business
{
    public class UcusManager
    {
        private UcusDAL ucusDAL = new UcusDAL();
        private RezervasyonDAL rezervasyonDAL = new RezervasyonDAL();

        public List<Ucus> GetAllUcuslar()
        {
            return ucusDAL.GetAll();
        }

        public void AddUcus(Ucus ucus)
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

            ucusDAL.Add(ucus);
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