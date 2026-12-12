using System;
using System.Collections.Generic;
using WinFormsApp1.DataAccess;
using WinFormsApp1.Models;

namespace WinFormsApp1.Business
{
    public class UcusManager
    {
        private UcusDAL ucusDAL = new UcusDAL();

        public List<Ucus> GetAllUcuslar()
        {
            return ucusDAL.GetAll();
        }

        public void AddUcus(Ucus ucus)
        {
            if (string.IsNullOrEmpty(ucus.KalkisYeri) || string.IsNullOrEmpty(ucus.VarisYeri))
            {
                throw new Exception("Kalkış ve varış yeri boş bırakılamaz!");
            }
            if (ucus.Fiyat <= 0)
            {
                throw new Exception("Fiyat 0'dan büyük olmalıdır!");
            }

            ucusDAL.Add(ucus);
        }
    }
}