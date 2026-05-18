using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class FinePayments
    {
        public int Id { get; set; }
        public int BorrowingId { get; set; }
        public Borrowings? Borrowing { get; set; }
        public decimal? AmountPaid { get; set; }
        public DateTime? PaymentDate { get; set; }

        public override string ToString()
        {
            string amountStr = AmountPaid?.ToString("C") ?? "N/A"; 
            string dateStr = PaymentDate?.ToString("yyyy-MM-dd") ?? "N/A"; 

            return $"[FinePayment] ID: {Id} | Borrowing ID: {BorrowingId} | Amount Paid: {amountStr} | Date: {dateStr} \n" +
                $"Borrowing details : {Borrowing}";
        }
    }
}