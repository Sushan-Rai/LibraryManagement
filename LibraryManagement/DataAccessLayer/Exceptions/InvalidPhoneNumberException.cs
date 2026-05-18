using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Exceptions
{
    public class InvalidPhoneNumberException : Exception
    {
        public override string Message => "Phone number should be 10 characters";
    }
}
