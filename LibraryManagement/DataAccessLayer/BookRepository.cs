using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Contexts;
using Microsoft.EntityFrameworkCore;
using Models;

namespace DataAccessLayer
{
    public class BookRepository : AbstractRepository<int, Books>
    {
        public BookRepository(LibraryContext context) : base(context)
        {
        }

        public override Books? Get(int key)
        {
            return libraryContext.Books
                .Include(b => b.Category)
                .SingleOrDefault(b => b.Id == key);
        }

        public override List<Books> GetValues()
        {
            return libraryContext.Books.Include(b => b.Category).ToList();
        }
    }
}
