using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Exceptions
{
    public class DuplicateActiveBorrowingException : Exception
    {
        public override string Message => "The book is already borrowed by the member";
    }
}
