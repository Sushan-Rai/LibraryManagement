using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class BasicMembershipType : MembershipTypes
    {
        public BasicMembershipType()
        {
            Name = "Basic";
            MaxBooks = 2;
            BorrowDays = 7;
        }
    }
}
