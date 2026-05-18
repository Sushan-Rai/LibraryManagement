using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Contexts;
using DataAccessLayer.Exceptions;
using Microsoft.EntityFrameworkCore;
using Models;
using Models.FunctionModels;

namespace DataAccessLayer
{
    public class BorrowingRepository : AbstractRepository<int, Borrowings>
    {
        protected MemberRepository memberRepository;
        public BorrowingRepository(LibraryContext context, MemberRepository _memberRepository) : base(context)
        {
            memberRepository = _memberRepository;
        }

        public override Borrowings? Get(int key)
        {
            return libraryContext.Borrowings.SingleOrDefault(br => br.Id == key);
        }

        public override List<Borrowings> GetValues()
        {
            return libraryContext.Borrowings
                .Include(br => br.BookCopy)
                .Include(br => br.Member)
                .ToList();
        }

        public MemberBorrowingSummary GetMemberBorrowingSummary(int member_id)
        {
            Members? member = memberRepository.Get(member_id);
            if (member == null || !member.IsActive) 
            {
                throw new InvalidMemberException();
            }

            return libraryContext.Database
                .SqlQuery<MemberBorrowingSummary>($"SELECT * FROM get_member_borrowing_summary({member_id})")
                .AsEnumerable()
                .FirstOrDefault() ?? new MemberBorrowingSummary();
        }

        public bool HasActiveBorrowing(int memberId, int bookId)
        {
            return libraryContext.Borrowings
                .Any(b => b.MemberId == memberId && b.BookCopy != null && b.BookCopy.BookId == bookId && b.ReturnDate == null);
        }
    }
}
