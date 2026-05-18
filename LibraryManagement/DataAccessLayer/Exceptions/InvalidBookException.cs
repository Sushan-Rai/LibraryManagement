using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Exceptions
{
    public class InvalidBookException : Exception
    {
        public override string Message => "Book cannot be accessed or not found.";
    }
}
