using System.Collections.Generic;

namespace SinavPortali.Repositories
{
    // <T> demek: Bu yapı Sınav, Soru, Kategori hepsiyle çalışır demek.
    public interface IGenericRepository<T> where T : class
    {
        // Listeleme (Parametre alabilir, boş da gelebilir)
        List<T> GetAll(string p = null);

        // ID'ye göre bulma
        T GetById(int id);

        // Ekleme
        void Add(T entity);

        // Güncelleme
        void Update(T entity);

        // Silme
        void Delete(int id);

        // Kaydetme
        void Save();
    }
}