using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using BibliothequeTP3.Data.Context;
using System.Linq.Expressions;
using System;

namespace BibliothequeTP3.Data.Repositories
{
    public class Repository<T> where T : class
    {
        protected readonly BibliothequeContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(BibliothequeContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public virtual void Add(T item)
        {
            _dbSet.Add(item);
            _context.SaveChanges();
        }

        // Rajoute pour pouvoir faire du Eager Loading dans les Services
        public IQueryable<T> GetQueryable()
        {
            return _dbSet;
        }
        
        public virtual void Update(T item)
        {
            _dbSet.Update(item);
            _context.SaveChanges();
        }

        public virtual void Remove(T item)
        {
            _dbSet.Remove(item);
            _context.SaveChanges();
        }

        public virtual T GetById(int id)
        {
             return _dbSet.Find(id);
        }

        public virtual List<T> GetAll()
        {
            return _dbSet.ToList();
        }
        
        public virtual List<T> Find(Expression<Func<T, bool>> predicate)
        {
            return _dbSet.Where(predicate).ToList();
        }
    }
}
