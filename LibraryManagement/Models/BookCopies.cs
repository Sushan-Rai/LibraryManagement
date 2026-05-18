using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class BookCopies
    {
        public enum StatusType
        {
            Available=1,Damaged=2,Borrowed=3,Unavailable=4
        }
        public int Id { get; set; }
        public int BookId { get; set; }
        public Books? Book { get; set; }
        public string SerialNo { get; set; } = string.Empty;
        public StatusType Status { get; set; }
        public ICollection<Borrowings> Borrowings { get; set; } = new List<Borrowings>();

        public override string ToString()
        {
            return $"Id : {Id}\nBook : {Book}\nSerial No : {SerialNo}\nStatus : {Status}";
        }
    }
}
