using System;
using System.Linq;
using DataAccessLayer.Exceptions;
using DataAccessLayer;
using DataAccessLayer.Contexts;
using Models;
using Models.FunctionModels;

namespace BusinessLayer
{
    public class BorrowingService
    {
        private readonly LibraryContext _context;
        private readonly MemberRepository _memberRepository;
        private readonly BookCopyRepository _bookCopyRepository;
        private readonly BorrowingRepository _borrowingRepository;
        private readonly FineRepository _fineRepository;

        public BorrowingService(LibraryContext context, MemberRepository memberRepository, BookCopyRepository bookCopyRepository, BorrowingRepository borrowingRepository, FineRepository fineRepository)
        {
            _context = context;
            _memberRepository = memberRepository;
            _bookCopyRepository = bookCopyRepository;
            _borrowingRepository = borrowingRepository;
            _fineRepository = fineRepository;
        }

        private (Members, BookCopies) ValidateBorrowing(int memberId, int bookCopyId)
        {
            var member = _memberRepository.Get(memberId);
            if (member == null || !member.IsActive)
            {
                throw new InvalidMemberException();
            }

            decimal unpaidFine = _fineRepository.GetMemberFine(memberId);
            if (unpaidFine > 500)
            {
                throw new FineLimitExceededException();
            }

            var summary = _borrowingRepository.GetMemberBorrowingSummary(memberId);
            if (member.MembershipType != null && summary.ActiveBorrowedCount >= member.MembershipType.MaxBooks)
            {
                throw new BorrowingLimitExceededException();
            }

            var bookCopy = _bookCopyRepository.Get(bookCopyId);
            if (bookCopy == null)
            {
                throw new InvalidBookException();
            }

            bool alreadyBorrowed = _borrowingRepository.HasActiveBorrowing(memberId, bookCopy.BookId);
            if (alreadyBorrowed)
            {
                throw new DuplicateActiveBorrowingException();
            }

            if (bookCopy.Status != BookCopies.StatusType.Available)
            {
                throw new NoAvailableBookCopyException();
            }

            return (member, bookCopy);
        }

        public void BorrowBook(int memberId, int bookId)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                List<BookCopies> bookCopies = _bookCopyRepository.GetBookCopiesByBookId(bookId);
                if(bookCopies.Count == 0)
                {
                    throw new NoAvailableBookCopyException();
                }
                int bookCopyId = bookCopies[0].Id;
                var (member, bookCopy) = ValidateBorrowing(memberId, bookCopyId);

                int borrowDays = member.MembershipType?.BorrowDays ?? 7;
                var borrowing = new Borrowings
                {
                    MemberId = memberId,
                    CopyId = bookCopyId,
                    BorrowDate = DateTime.UtcNow,
                    DueDate = DateTime.UtcNow.AddDays(borrowDays),
                    ReturnDate = null,
                    IsFinePaid = false,
                    FineAmount = 0
                };

                _context.Borrowings.Add(borrowing);

                bookCopy.Status = BookCopies.StatusType.Borrowed;
                _context.BookCopies.Update(bookCopy);

                _context.SaveChanges();

                transaction.Commit();
                Console.WriteLine($"Book successfully borrowed. Due Date: {borrowing.DueDate.ToShortDateString()}");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Console.WriteLine($"Borrowing failed: {ex.Message}");
                if(ex.InnerException != null)
                {
                    Console.WriteLine($"{ex.InnerException.Message}");
                }
            }
        }

        public void ReturnBook(int borrowingId)
        {
            try
            {
                var borrowing = _borrowingRepository.Get(borrowingId);
                if (borrowing == null || borrowing.ReturnDate != null)
                {
                    Console.WriteLine("Invalid borrowing record or book already returned.");
                    return;
                }

                borrowing.ReturnDate = DateTime.UtcNow;

                int delayDays = (borrowing.ReturnDate.Value.Date - borrowing.DueDate.Date).Days;
                if (delayDays > 0)
                {
                    borrowing.FineAmount = delayDays * 10;
                    
                    var finePayment = new FinePayments
                    {
                        BorrowingId = borrowing.Id,
                        AmountPaid = 0,
                        PaymentDate = DateTime.UtcNow
                    };
                    _context.FinePayments.Add(finePayment);
                    Console.WriteLine($"Book returned late. Delay: {delayDays} days. Fine calculated: {borrowing.FineAmount}");
                }
                else
                {
                    borrowing.IsFinePaid = true;
                    borrowing.FineAmount = 0;
                    Console.WriteLine("Book returned on time. No fine.");
                }

                var bookCopy = _bookCopyRepository.Get(borrowing.CopyId);
                if (bookCopy != null)
                {
                    Console.WriteLine("Select returned book copy status:\n1. Available\n2. Damaged\n4. Unavailable");
                    if (int.TryParse(Console.ReadLine(), out int statusChoice) && statusChoice >= 1 && statusChoice <= 4)
                    {
                        bookCopy.Status = (BookCopies.StatusType)statusChoice;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Defaulting to Available.");
                        bookCopy.Status = BookCopies.StatusType.Available;
                    }
                    _context.BookCopies.Update(bookCopy);
                }

                _context.Borrowings.Update(borrowing);
                _context.SaveChanges();
                Console.WriteLine("Return processed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing return: {ex.Message}");
                if(ex.InnerException != null)
                {
                    Console.WriteLine(ex.InnerException.Message);
                }
            }
        }

        public bool DisplayActiveBorrowings(int memberId)
        {
            try
            {
                var active = _context.Borrowings
                    .Where(b => b.MemberId == memberId && b.ReturnDate == null)
                    .Select(b => new { b.Id, Title = b.BookCopy!.Book!.Title, b.BorrowDate, b.DueDate })
                    .ToList();

                if (!active.Any())
                {
                    Console.WriteLine("No active borrowings found.");
                    return false;
                }

                Console.WriteLine("--- Active Borrowings ---");
                foreach (var b in active)
                {
                    Console.WriteLine($"Borrowing ID: {b.Id} | Book: {b.Title} | Borrowed: {b.BorrowDate.ToShortDateString()} | Due: {b.DueDate.ToShortDateString()}");
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving active borrowings: {ex.Message}");
                return false;
            }
        }

        public bool DisplayUnpaidFinesList(int memberId)
        {
            try
            {
                var unpaid = _context.Borrowings
                    .Where(b => b.MemberId == memberId && b.IsFinePaid == false && b.FineAmount > 0)
                    .Select(b => new { b.Id, Title = b.BookCopy!.Book!.Title, b.FineAmount })
                    .ToList();

                if (!unpaid.Any())
                {
                    Console.WriteLine("No individual unpaid fines found.");
                    return false;
                }

                Console.WriteLine("--- Unpaid Fines Details ---");
                foreach (var b in unpaid)
                {
                    Console.WriteLine($"Borrowing ID: {b.Id} | Book: {b.Title} | Fine Amount: {b.FineAmount}");
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving unpaid fines list: {ex.Message}");
                return false;
            }
        }

        public void ViewPendingFines(int memberId)
        {
            try
            {
                decimal unpaidFine = _fineRepository.GetMemberFine(memberId);
                Console.WriteLine($"Total Pending Fine for Member ID {memberId}: {unpaidFine}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving pending fines: {ex.Message}");
            }
        }

        public void PayFine(int memberId, int borrowingId, decimal amount)
        {
            try
            {
                var borrowing = _borrowingRepository.Get(borrowingId);
                if (borrowing == null || borrowing.MemberId != memberId)
                {
                    Console.WriteLine("Invalid record.");
                    return;
                }
                if (borrowing.IsFinePaid)
                {
                    Console.WriteLine("Fine is already paid for this borrowing.");
                    return;
                }
                if (amount >= borrowing.FineAmount)
                {
                    borrowing.IsFinePaid = true;
                    
                    var finePayment = _context.FinePayments.FirstOrDefault(f => f.BorrowingId == borrowingId);
                    if (finePayment != null)
                    {
                        finePayment.AmountPaid = amount;
                        finePayment.PaymentDate = DateTime.UtcNow;
                        _context.FinePayments.Update(finePayment);
                    }

                    _context.Borrowings.Update(borrowing);
                    _context.SaveChanges();
                    Console.WriteLine($"Fine of {amount} paid successfully for borrowing ID {borrowingId}. Change: {amount - borrowing.FineAmount}");
                }
                else
                {
                    Console.WriteLine($"Amount is insufficient. Required: {borrowing.FineAmount}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing fine payment: {ex.Message}");
            }
        }
    }
}
