using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class PremiumMembershipType : MembershipTypes
    {
        public PremiumMembershipType()
        {
            Name = "Premium";
            MaxBooks = 5;
            BorrowDays = 15;
        }
    }
}
