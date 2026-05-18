using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Contexts;
using Interfaces;

namespace DataAccessLayer
{
    public abstract class AbstractRepository<K, T> : IRepository<K, T> where T : class
    {
        protected LibraryContext libraryContext;
        protected AbstractRepository(LibraryContext context)
        {
            libraryContext = context;
        }
        public virtual T Create(T item)
        {
            libraryContext.Add(item);
            libraryContext.SaveChanges();
            return item;
        }

        public T? Delete(K key)
        {
            var item = Get(key);
            if (item == null)
            {
                return null;
            }
            libraryContext.Remove(item);
            libraryContext.SaveChanges();
            return item;
        }

        public abstract T? Get(K key);

        public virtual List<T>? GetValues()
        {
            return libraryContext.Set<T>().ToList();
        }

        public T? Update(K key, T item)
        {
            var myItem = Get(key);
            if (myItem == null)
            {
                return null;
            }
            libraryContext.Update(item);
            libraryContext.SaveChanges();
            return item;
        }
    }
}
