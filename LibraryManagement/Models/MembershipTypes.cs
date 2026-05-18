using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class MembershipTypes
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int MaxBooks { get; set; }
        public int BorrowDays { get; set; }
        public ICollection<Members> Member { get; set; } = new List<Members>();
        public override string ToString()
        {
            return $"{Name}";
        }
    }
}
