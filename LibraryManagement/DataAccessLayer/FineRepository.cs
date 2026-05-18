using DataAccessLayer.Contexts;
using DataAccessLayer.Exceptions;
using Microsoft.EntityFrameworkCore;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class FineRepository : AbstractRepository<int, FinePayments>
    {
        protected MemberRepository memberRepository;
        public FineRepository(LibraryContext context, MemberRepository _memberRepository) : base(context)
        {
            memberRepository = _memberRepository;
        }

        public override FinePayments? Get(int key)
        {
            return libraryContext.FinePayments
                .Include(f => f.Borrowing)
                .SingleOrDefault(f => f.Id == key);
        }

        public override List<FinePayments> GetValues()
        {
            return libraryContext.FinePayments
                .Include(f => f.Borrowing)
                .ThenInclude(b => b.Member)
                .ToList();
        }
        
        public decimal GetMemberFine(int member_id)
        {
            Members? member = memberRepository.Get(member_id);
            if (member == null || member.IsActive == false)
            {
                throw new InvalidMemberException();
            }
            var totalFine = libraryContext.Database
                    .SqlQuery<decimal>($"SELECT calculate_member_total_fine({member_id})")
                    .AsEnumerable()
                    .FirstOrDefault();
            return totalFine;
        }
    }
}
