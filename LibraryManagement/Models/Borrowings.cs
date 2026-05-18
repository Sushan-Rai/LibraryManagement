using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Borrowings
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public Members? Member { get; set; }
        public int CopyId { get; set; }
        public BookCopies? BookCopy { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal FineAmount { get; set; }
        public bool IsFinePaid { get; set; }
        public ICollection<FinePayments> FinePayments { get; set; } = new List<FinePayments>();
        public override string ToString()
        {
            string returnDateStr = ReturnDate?.ToString("yyyy-MM-dd") ?? "Not Returned";
            string finePaidStr = IsFinePaid ? "Paid" : "Unpaid";

            return $"[Borrowing] ID: {Id} | Member ID: {MemberId} | Copy ID: {CopyId} | " +
                   $"Borrowed: {BorrowDate:yyyy-MM-dd} | Due: {DueDate:yyyy-MM-dd} | " +
                   $"Returned: {returnDateStr} | Fine: ({finePaidStr})\n" +
                   $"Member : {Member}";
        }
    }
}