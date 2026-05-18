using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Exceptions
{
    public class NoAvailableBookCopyException : Exception
    {
        public override string Message => "No Available Book Copy for the Book";
        
    }
}
