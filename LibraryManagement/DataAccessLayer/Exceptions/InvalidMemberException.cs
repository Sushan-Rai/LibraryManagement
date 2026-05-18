using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Exceptions
{
    public class InvalidMemberException : Exception
    {
        public override string Message => "Member does not have access to perform this action.";

        public override string ToString()
        {
            return base.Message;
        }
    }
}
