using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class StudentMembershipType : MembershipTypes
    {
        public StudentMembershipType()
        {
            Name = "Student";
            MaxBooks = 3;
            BorrowDays = 10;
        }
    }
}
