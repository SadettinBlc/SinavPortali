using Microsoft.EntityFrameworkCore;
using SinavPortali.Models;
using System.Collections.Generic;
using System.Linq;

namespace SinavPortali.Repositories
{
    // Interface'deki kuralları burada hayata geçiriyoruz
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly AppDbContext _context; // Veritabanı bağlantımız
        private readonly DbSet<T> _table;       // Hangi tabloyla (Sınav mı, Soru mu) çalıştığımız

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _table = _context.Set<T>();
        }

        // HOCAM BURASI ÇOK ÖNEMLİ: İlişkili tabloları getiren kod
        public List<T> GetAll(string p = null)
        {
            // Eğer parametre olarak "Category" gönderirsem, Sınavın yanına Kategori bilgisini de ekler (Join yapar).
            if (!string.IsNullOrEmpty(p))
            {
                return _table.Include(p).ToList();
            }

            // Parametre yoksa düz listeyi getirir.
            return _table.ToList();
        }

        public T GetById(int id)
        {
            return _table.Find(id);
        }

        public void Add(T entity)
        {
            _table.Add(entity);
            Save();
        }

        public void Update(T entity)
        {
            _table.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
            Save();
        }

        public void Delete(int id)
        {
            var existing = _table.Find(id);
            if (existing != null)
            {
                _table.Remove(existing);
                Save();
            }
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}