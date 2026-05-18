using DataAccessLayer.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class AdminRepository
    {
        private readonly LibraryContext _context;
        public AdminRepository(LibraryContext context)
        {
            _context = context;
        }
        public bool Get(string username,string password)
        {
            return _context
                    .Admin
                    .Any(ad => ad.Username == username && ad.Password == password);
        }
    }
}
