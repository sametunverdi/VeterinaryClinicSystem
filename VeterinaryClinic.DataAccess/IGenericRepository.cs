using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace VeterinaryClinic.DataAccess
{
    public interface IGenericRepository<T> where T : class
    {
        // Git bana T'nin (User, Animal vs.) Hepsini Getir
        IEnumerable<T> GetAll();

        // Git bana T'nin ID'ye göre olanını getir
        T GetById(int id);

        // Git bana şu kurala (expression) uyanları getir
        // (Örn: Adı "Boncuk" olan hayvanları getir)
        IQueryable<T> Find(Expression<Func<T, bool>> expression);

        // Git bu T nesnesini (User, Animal vs.) veritabanına Ekle
        void Add(T entity);

        // Git bu T nesnesini Güncelle
        void Update(T entity);

        // Git bu T nesnesini Sil
        void Remove(T entity);
    }
}
