using System;
using System.Collections.Generic;
using WinFormsApp1.DataAccess;
using WinFormsApp1.Models;

namespace WinFormsApp1.Business
{
    public class MusteriManager
    {
        private MusteriDAL musteriDAL = new MusteriDAL();

        public List<Musteri> GetAllMusteriler()
        {
            return musteriDAL.GetAll();
        }

        public void AddMusteri(Musteri musteri)
        {
            if (string.IsNullOrEmpty(musteri.Ad) || string.IsNullOrEmpty(musteri.Soyad))
            {
                throw new Exception("Müşteri adı ve soyadı boş olamaz!");
            }
            if (string.IsNullOrEmpty(musteri.TC_Kimlik) || musteri.TC_Kimlik.Length != 11)
            {
                throw new Exception("TC Kimlik No 11 haneli olmalıdır!");
            }

            musteriDAL.Add(musteri);
        }
    }
}