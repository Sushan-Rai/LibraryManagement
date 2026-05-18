using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.FunctionModels
{
    public class MemberBorrowingSummary
    {
        public int ActiveBorrowedCount { get; set; }
        public int ReturnedBooksCount { get; set; }
        public decimal TotalUnpaidFine { get; set; }
    }
}
