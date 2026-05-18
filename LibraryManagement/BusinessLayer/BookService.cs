using DataAccessLayer;
using DataAccessLayer.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using Models;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer
{
    public class BookService
    {
        protected readonly BookRepository _bookRepository;
        protected readonly CategoryRepository _categoryRepository;
        protected readonly BookCopyRepository _bookCopyRepository;
        public BookService(BookRepository bookRepository, CategoryRepository categoryRepository, BookCopyRepository bookCopyRepository)
        {
            _bookRepository = bookRepository;
            _categoryRepository = categoryRepository;
            _bookCopyRepository = bookCopyRepository;
        }

        public void AddBook()
        {
            try
            {
                Books book = new Books();
                book = TakeBookDetails(book);
                _bookRepository.Create(book);
                Console.WriteLine($"Book created successfully with BookId {book.Id}");
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("Could not add a book to the record");
                if (e.InnerException != null)
                {
                    Console.WriteLine(e.InnerException.Message);
                }
            }
        }

        public void AddBookCopies()
        {
            List<Books>? books = _bookRepository.GetValues();
            if(books == null || books.Count == 0)
            {
                Console.WriteLine("No record found in books");
                return;
            }
            foreach(var book in books)
            {
                Console.WriteLine($"Book ID {book.Id} : {book.Title}");
            }
            Console.WriteLine("Enter Book ID to add a copy:");
            if (int.TryParse(Console.ReadLine(), out int bookId))
            {
                Console.WriteLine($"Please enter the number of copies you want of the Bookid {bookId}");
                if (int.TryParse(Console.ReadLine(), out int n))
                {
                    for(int i = 0; i < n; i++)
                    {
                        //Console.WriteLine("Enter Serial Number for the new copy:");
                        //string serial = Console.ReadLine() ?? "";
                        string serial = "BOOK - " + DateTime.UtcNow.ToString() + bookId.ToString() + i.ToString();

                        BookCopies copy = new BookCopies
                        {
                            BookId = bookId,
                            SerialNo = serial,
                            Status = BookCopies.StatusType.Available
                        };
                        try
                        {
                            _bookCopyRepository.Create(copy);
                            Console.WriteLine("Book copy added successfully.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error adding book copy: " + ex.Message);
                            if (ex.InnerException != null)
                            {
                                Console.WriteLine($"{ex.InnerException}");
                            }
                        }
                    }
                }
            }
        }

        public void UpdateBookCopyStatus()
        {
            Console.WriteLine("Enter Book Copy ID to update:");
            if (int.TryParse(Console.ReadLine(), out int copyId))
            {
                var copy = _bookCopyRepository.Get(copyId);
                if (copy != null)
                {
                    Console.WriteLine($"Current Status: {copy.Status}");
                    Console.WriteLine("Select new status: 1. Available, 2. Damaged, 4. Unavailable");
                    if (int.TryParse(Console.ReadLine(), out int statusChoice) && 
                        statusChoice >= 1 && statusChoice <= 4 && statusChoice != 3)
                    {
                        copy.Status = (BookCopies.StatusType)statusChoice;
                        _bookCopyRepository.Update(copyId, copy);
                        Console.WriteLine("Status updated successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Invalid status choice.");
                    }
                }
                else
                {
                    Console.WriteLine("Book copy not found.");
                }
            }
        }

        public void ViewAvailableBooks()
        {
            try
            {
                Dictionary<Books,int> AvailableBooks = _bookCopyRepository.GetAvailableBookCopies();
                if (AvailableBooks == null || AvailableBooks.Count == 0)
                {
                    throw new Exception("No available Book copies");
                }
                foreach(var bookCopy in AvailableBooks)
                {
                    Console.WriteLine("-------------------");
                    Console.WriteLine(bookCopy.Key);
                    Console.WriteLine($"Stock : {bookCopy.Value}");
                    Console.WriteLine("-------------------");
                }
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
                if(e.InnerException != null)
                {
                    Console.WriteLine(e.InnerException.Message);
                }
            }
        }

        public void SearchBooks()
        {
            Console.WriteLine("Search by: 1. Title  2. Author  3. Category Name");
            if (int.TryParse(Console.ReadLine(), out int searchType))
            {
                Console.WriteLine("Enter search query:");
                string query = (Console.ReadLine() ?? "").ToLower();

                var allBooks = _bookRepository.GetValues();
                if (allBooks == null) return;

                IEnumerable<Books> results = new List<Books>();
                if (searchType == 1)
                    results = allBooks.Where(b => b.Title.ToLower().Contains(query));
                else if (searchType == 2)
                    results = allBooks.Where(b => b.Author.ToLower().Contains(query));
                else if (searchType == 3)
                    results = allBooks.Where(b => b.Category?.Name.ToLower().Contains(query) == true);

                Console.WriteLine($"--- Search Results ({results.Count()}) ---");
                foreach (var b in results)
                {
                    Console.WriteLine($"ID: {b.Id} | Title: {b.Title} | Author: {b.Author} | Category: {b.Category?.Name}");
                }
            }
        }

        public Books TakeBookDetails(Books book)
        {
            Console.WriteLine("Please Enter the Title of the Book");
            book.Title = ReadInput();
            Console.WriteLine("Please Enter the Author's Name");
            book.Author = ReadInput();
            Console.WriteLine("Please Enter the ISBN");
            book.ISBN = ReadInput();
            Console.WriteLine("Please Select the Category");
            List<Categories>? categories = _categoryRepository.GetValues();
            if(categories == null || categories.Count == 0)
            {
                Console.WriteLine("No categories found");
                throw new CategoriesNotFoundException();
            }
            foreach(var category in categories)
            {
                Console.WriteLine($"Please Enter {category.Id} for {category.Name}");
            }
            
            int maxId = categories.Max(c => c.Id);
            book.CategoryId = ReadChoice(maxId + 1);
            return book;
        }

        int ReadChoice(int limit)
        {
            int input;
            while (!int.TryParse(Console.ReadLine(), out input) || input <= 0 || input >= limit)
            {
                Console.WriteLine($"Please enter a valid number");
            }
            return input;
        }

        private string ReadInput()
        {
            string input;
            while (true)
            {
                input = Console.ReadLine() ?? "";
                if (input == "")
                {
                    Console.WriteLine("Please enter the correct details");
                }
                else
                {
                    break;
                }
            }
            return input;
        }
    }
}
