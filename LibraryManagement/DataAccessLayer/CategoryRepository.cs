using DataAccessLayer.Contexts;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class CategoryRepository : AbstractRepository<int, Categories>
    {
        public CategoryRepository(LibraryContext context) : base(context)
        {
        }

        public override Categories? Get(int key)
        {
            return libraryContext.Categories.SingleOrDefault(c => c.Id == key);
        }
    }
}
