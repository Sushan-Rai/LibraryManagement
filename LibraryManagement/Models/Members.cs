using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Members
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int MembershipTypeId { get; set; }
        public MembershipTypes? MembershipType { get; set; }
        public ICollection<Borrowings> Borrowings { get; set; } = new List<Borrowings>();

        public override string ToString()
        {
            return $"Member Id : {Id}\nName : {Name}\nPhone : {Phone}\nEmail :{Email}\n" +
                $"Status : {IsActive}\nMembership Type : {MembershipType}";
        }
    }
}
