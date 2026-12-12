using System;
using System.Collections.Generic;
using WinFormsApp1.DataAccess;
using WinFormsApp1.Models;

namespace WinFormsApp1.Business
{
    public class RezervasyonManager
    {
        private RezervasyonDAL rezervasyonDAL = new RezervasyonDAL();

        public List<Rezervasyon> GetAllRezervasyonlar()
        {
            return rezervasyonDAL.GetAll();
        }

        public void AddRezervasyon(Rezervasyon rezervasyon)
        {
            if (rezervasyon.MusteriID <= 0 || rezervasyon.UcusID <= 0)
            {
                throw new Exception("Geçerli bir müşteri ve uçuş seçilmelidir!");
            }
            if (string.IsNullOrEmpty(rezervasyon.KoltukNo))
            {
                throw new Exception("Koltuk numarası boş olamaz!");
            }

            rezervasyonDAL.Add(rezervasyon);
        }
    }
}