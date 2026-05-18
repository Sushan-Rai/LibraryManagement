using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Contexts;
using Microsoft.EntityFrameworkCore;
using Models;

namespace DataAccessLayer
{
    public class MemberRepository : AbstractRepository<int, Members>
    {
        public MemberRepository(LibraryContext context) : base(context)
        {
        }

        public override Members? Get(int key)
        {
            return libraryContext.Members
                .Include(m => m.MembershipType)
                .SingleOrDefault(m => m.Id == key);
        }

        public Members? GetMemberByPhone(string phone)
        {
            return libraryContext.Members
                .Include(m => m.MembershipType)
                .SingleOrDefault(m => m.Phone == phone);
        }

        public Members? GetMemberByEmail(string email)
        {
            return libraryContext.Members
                .Include(m => m.MembershipType)
                .SingleOrDefault(m => m.Email == email);
        }

        public Members? ValidateMember(string name, string password)
        {
            return libraryContext.Members
                .SingleOrDefault(m => m.Name == name && m.Password == password);
        }

        public override List<Members> GetValues()
        {
            return libraryContext.Members.Include(m => m.MembershipType).ToList();
        }
    }
}
