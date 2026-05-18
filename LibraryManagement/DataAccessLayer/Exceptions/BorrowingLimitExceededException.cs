using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Exceptions
{
    public class BorrowingLimitExceededException : Exception
    {
        public override string Message => "Borrowing Limit Exceeded Please return the item or upgrade your membership.";
    }
}
