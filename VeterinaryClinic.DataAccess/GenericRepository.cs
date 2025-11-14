using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using VeterinaryClinic.Entities;

namespace VeterinaryClinic.DataAccess
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly VeterinaryClinicContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(VeterinaryClinicContext context)
        {
            _context = context;
            _dbSet = context.Set<T>(); // T neyse (User, Animal...), o tabloyu seç
        }      
        public IEnumerable<T> GetAll()
        {
            return _dbSet.ToList();
        }
        public T GetById(int id)
        {
            return _dbSet.Find(id);
        }
        public IQueryable<T> Find(Expression<Func<T, bool>> expression)
        {
            return _dbSet.Where(expression); // .ToList() SİLİNDİ
        }

        public void Add(T entity)
        {
            _dbSet.Add(entity);
        }
        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }
        public void Remove(T entity)
        {
            _dbSet.Remove(entity);
        }
    }
}
