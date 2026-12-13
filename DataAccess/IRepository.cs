using System.Collections.Generic;
using WinFormsApp1.Models;

namespace WinFormsApp1.DataAccess
{
    // Genel (generic) veri erişim sözleşmesi.
    // UcusDAL, MusteriDAL ve RezervasyonDAL bu arayüzü uygular.
    public interface IRepository<T> where T : BaseEntity
    {
        List<T> GetAll();
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
    }
}