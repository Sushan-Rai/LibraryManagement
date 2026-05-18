using System;
using System.Linq;
using DataAccessLayer;
using DataAccessLayer.Contexts;
using Models;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Exceptions;

namespace BusinessLayer
{
    public class ReportService
    {
        private readonly LibraryContext _context;
        private readonly BookCopyRepository _bookCopyRepository;
        private readonly BorrowingRepository _borrowingRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly FineRepository _fineRepository;

        public ReportService(LibraryContext context, BookCopyRepository bookCopyRepository, BorrowingRepository borrowingRepository, 
            CategoryRepository categoryRepository, FineRepository fineRepository)
        {
            _context = context;
            _bookCopyRepository = bookCopyRepository;
            _borrowingRepository = borrowingRepository;
            _categoryRepository = categoryRepository;
            _fineRepository = fineRepository;
        }

        public void ViewCurrentlyBorrowedBooks()
        {
            try
            {
                var borrowed = _context.Borrowings
                    .Include(b => b.BookCopy).ThenInclude(bc => bc!.Book)
                    .Include(b => b.Member)
                    .Where(b => b.ReturnDate == null)
                    .ToList();
                
                Console.WriteLine("\n--- Currently Borrowed Books ---");
                if (!borrowed.Any()) Console.WriteLine("No books are currently borrowed.");
                foreach (var b in borrowed)
                {
                    Console.WriteLine($"Book: {b.BookCopy?.Book?.Title} (Copy ID: {b.CopyId}) | Member: {b.Member?.Name} | Due: {b.DueDate.ToShortDateString()}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving currently borrowed books: {ex.Message}");
            }
        }

        public void ViewOverdueBooks()
        {
            try
            {
                var overdue = _context.Borrowings
                    .Include(b => b.BookCopy).ThenInclude(bc => bc!.Book)
                    .Include(b => b.Member)
                    .Where(b => b.ReturnDate == null && b.DueDate < DateTime.UtcNow)
                    .ToList();

                Console.WriteLine("\n--- Overdue Books ---");
                if (!overdue.Any()) Console.WriteLine("No overdue books.");
                foreach (var b in overdue)
                {
                    Console.WriteLine($"Book: {b.BookCopy?.Book?.Title} (Copy ID: {b.CopyId}) | Member: {b.Member?.Name} | Due: {b.DueDate.ToShortDateString()}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving overdue books: {ex.Message}");
            }
        }

        public void ViewMembersWithPendingFines()
        {
            try
            {
                var membersWithFines = _context.Members
                    .Where(m => m.IsActive)
                    .Select(m => new {
                        Member = m,
                        TotalFine = _context.Borrowings.Where(b => b.MemberId == m.Id && b.IsFinePaid == false).Sum(b => b.FineAmount)
                    })
                    .Where(m => m.TotalFine > 0)
                    .ToList();

                Console.WriteLine("\n--- Members with Pending Fines ---");
                if (!membersWithFines.Any()) Console.WriteLine("No members have pending fines.");
                foreach (var m in membersWithFines)
                {
                    Console.WriteLine($"Member: {m.Member.Name} | Total Pending Fine: {m.TotalFine}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving members with pending fines: {ex.Message}");
            }
        }

        public void ViewMostBorrowedBooks()
        {
            try
            {
                var mostBorrowed = _context.Borrowings
                    .Include(b => b.BookCopy).ThenInclude(bc => bc!.Book)
                    .GroupBy(b => b.BookCopy!.Book)
                    .Select(g => new { Book = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count)
                    .Take(5)
                    .ToList();

                Console.WriteLine("\n--- Most Borrowed Books ---");
                if (!mostBorrowed.Any()) Console.WriteLine("No borrowing records.");
                foreach (var item in mostBorrowed)
                {
                    Console.WriteLine($"Book: {item.Book?.Title} | Borrowed {item.Count} times");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving most borrowed books: {ex.Message}");
            }
        }

        public void ViewFineHistory()
        {
            List<FinePayments> finePayments = _fineRepository.GetValues();
            if(finePayments == null || finePayments.Count == 0)
            {
                Console.WriteLine("No fine history recorded");
                return;
            }
            Console.WriteLine($"---------{finePayments.Count} records found-----------");
            foreach(var finePayment in finePayments)
            {
                Console.WriteLine("---------------");
                Console.WriteLine(finePayment);
                Console.WriteLine("---------------");
            }
        }

        public void ViewAvailableBooksByCategory()
        {
            try
            {
                List<Categories>? categories = _categoryRepository.GetValues();
                if (categories == null || categories.Count == 0)
                {
                    throw new CategoriesNotFoundException();
                }
                foreach(Categories c in categories)
                {
                    Console.WriteLine($"Please enter {c.Id} for {c}");
                }
                int max = categories.Max(c => c.Id);
                int categoryId = ReadChoiceInt(max);
                var available = _bookCopyRepository.GetAvailableBooksByCategory(categoryId);
                Console.WriteLine($"\n--- Available Books in Category ID {categoryId} ---");
                if (!available.Any()) Console.WriteLine("No books available in this category.");
                foreach (var book in available)
                {
                    Console.WriteLine($"Book ID: {book.BookId} | Title: {book.Title} | Author: {book.Author} | ISBN: {book.ISBN}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving available books by category: {ex.Message}");
            }
        }

        public void ViewMemberBorrowingHistory(int memberId)
        {
            try
            {
                var history = _context.Borrowings
                    .Include(b => b.BookCopy).ThenInclude(bc => bc!.Book)
                    .Where(b => b.MemberId == memberId)
                    .OrderByDescending(b => b.BorrowDate)
                    .ToList();

                Console.WriteLine($"\n--- Borrowing History for Member ID {memberId} ---");
                if (!history.Any()) Console.WriteLine("No borrowing history.");
                foreach (var b in history)
                {
                    string status = b.ReturnDate == null ? "Borrowed" : "Returned";
                    Console.WriteLine($"Book: {b.BookCopy?.Book?.Title} | Borrow Date: {b.BorrowDate.ToShortDateString()} | Status: {status}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving member borrowing history: {ex.Message}");
            }
        }

        private int ReadChoiceInt(int limit)
        {
            int input;
            while (!int.TryParse(Console.ReadLine(), out input) && input < 0 && input > (limit-1))
            {
                Console.WriteLine("Please enter a valid number");
            }
            return input;
        }
    }
}
