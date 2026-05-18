using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Exceptions
{
    public class InvalidEmailException : Exception
    {
        public override string Message => "Invalid Email format please try again";
    }
}
