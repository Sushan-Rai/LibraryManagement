using DataAccessLayer.Contexts;
using DataAccessLayer.Exceptions;
using Microsoft.EntityFrameworkCore;
using Models;
using Models.FunctionModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class BookCopyRepository : AbstractRepository<int, BookCopies>
    {
        protected readonly BookRepository _bookRepository;
        public BookCopyRepository(LibraryContext context, BookRepository bookRepository) : base(context)
        {
            _bookRepository = bookRepository;
        }

        public override BookCopies Create(BookCopies bk)
        {
            if (!libraryContext.Books.Any(b => b.Id == bk.BookId))
            {
                throw new InvalidBookException();
            }
            return base.Create(bk);
        }

        public override BookCopies? Get(int key)
        {
            return libraryContext.BookCopies
                .Include(bc => bc.Book).SingleOrDefault(bc => bc.Id == key);
        }

        public override List<BookCopies> GetValues()
        {
            return libraryContext.BookCopies
                .Include(bc => bc.Book)
                .ToList();
        }

        public List<BookCopies> GetBookCopiesByBookId(int bookid)
        {
            Books? book = _bookRepository.Get(bookid);
            if(book == null)
            {
                throw new NoAvailableBookCopyException();
            }
            return libraryContext.BookCopies
                .Include(bc => bc.Book)
                .ThenInclude(b => b.Category)
                .Where(
                    bc => bc.BookId == bookid
                    && 
                    bc.Status == BookCopies.StatusType.Available
                )
                .ToList();
        }

        public Dictionary<Books,int> GetAvailableBookCopies()
        {
            Dictionary<Books, int> dict = libraryContext.BookCopies
                    .Include(bc => bc.Book)
                    .ThenInclude(b => b.Category)
                    .Where(bc =>
                        bc.Status == BookCopies.StatusType.Available &&
                        bc.Book != null)
                    .GroupBy(bc => bc.BookId)
                    .ToDictionary(
                        g => g.First().Book!,
                        g => g.Count()
                    );

            return dict;
        }

        public List<AvailableBooksByCategory> GetAvailableBooksByCategory(int categoryId)
        {
            return libraryContext.Database
                .SqlQuery<AvailableBooksByCategory>($"SELECT * FROM get_available_books_by_category({categoryId})")
                .ToList();
        }
    }
}
