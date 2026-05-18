using System;
using DataAccessLayer.Contexts;
using DataAccessLayer;
using DataAccessLayer.Exceptions;
using BusinessLayer;
using Models;

namespace LibraryManagement.Presentation
{
    public class Program
    {
        LibraryContext libraryContext;
        AdminRepository adminRepository;
        BookRepository bookRepository;
        CategoryRepository categoryRepository;
        BookCopyRepository bookCopyRepository;
        BorrowingRepository borrowingRepository;
        FineRepository fineRepository;
        MemberRepository memberRepository;

        AdminService adminService;
        MemberService memberService;
        BookService bookService;
        BorrowingService borrowingService;
        ReportService reportService;

        public Program()
        {
            libraryContext = new LibraryContext();
            adminRepository = new AdminRepository(libraryContext);
            bookRepository = new BookRepository(libraryContext);
            categoryRepository = new CategoryRepository(libraryContext);
            bookCopyRepository = new BookCopyRepository(libraryContext, bookRepository);
            memberRepository = new MemberRepository(libraryContext);
            borrowingRepository = new BorrowingRepository(libraryContext, memberRepository);
            fineRepository = new FineRepository(libraryContext, memberRepository);

            adminService = new AdminService(adminRepository);
            memberService = new MemberService(memberRepository, fineRepository);
            bookService = new BookService(bookRepository, categoryRepository, bookCopyRepository);
            borrowingService = new BorrowingService(libraryContext, memberRepository, bookCopyRepository, borrowingRepository, fineRepository);
            reportService = new ReportService(libraryContext, bookCopyRepository, borrowingRepository, categoryRepository, fineRepository);
        }

        private void UserManagement(int member_id)
        {
            while (true)
            {
                Console.WriteLine("\n--------------------------");
                Console.WriteLine("Welcome to the User Panel");
                Console.WriteLine("Enter 1 to Borrow a book");
                Console.WriteLine("Enter 2 to return a book");
                Console.WriteLine("Enter 3 for Fine Management (Pay fine and view pending fine)");
                Console.WriteLine("Enter 4 to return");
                Console.WriteLine("--------------------------");
                int choice = ReadChoice();
                if (choice == 1)
                {
                    HandleBorrowBook(member_id);
                }
                else if (choice == 2)
                {
                    HandleReturnBook(member_id);
                }
                else if (choice == 3)
                {
                    HandleFineManagement(member_id);
                }
                else if (choice == 4)
                {
                    break;
                }
            }
        }

        private void HandleBorrowBook(int member_id)
        {
            bookService.ViewAvailableBooks();
            Console.WriteLine("Enter Book Copy ID to borrow:");
            int copyId = ReadChoice();
            borrowingService.BorrowBook(member_id, copyId);
        }

        private void HandleReturnBook(int member_id)
        {
            if (borrowingService.DisplayActiveBorrowings(member_id))
            {
                Console.WriteLine("Enter Borrowing ID to return:");
                int borrowingId = ReadChoice();
                borrowingService.ReturnBook(borrowingId);
            }
        }

        private void HandleFineManagement(int member_id)
        {
            borrowingService.ViewPendingFines(member_id);
            if (borrowingService.DisplayUnpaidFinesList(member_id))
            {
                Console.WriteLine("Do you want to pay fine? (1 for Yes, 0 for No)");
                if (ReadChoice() == 1)
                {
                    Console.WriteLine("Enter Borrowing ID:");
                    int borrowingId = ReadChoice();
                    Console.WriteLine("Enter amount to pay:");
                    decimal amount = decimal.Parse(Console.ReadLine() ?? "0");
                    borrowingService.PayFine(member_id, borrowingId, amount);
                }
            }
        }

        private void AdminManagement()
        {
            while (true)
            {
                Console.WriteLine("\n--------------------------");
                Console.WriteLine("Welcome to the Admin Panel");
                Console.WriteLine("Enter 1 for Member Management");
                Console.WriteLine("Enter 2 for Book Management");
                Console.WriteLine("Enter 3 for Fine Management");
                Console.WriteLine("Enter 4 for Reports");
                Console.WriteLine("Enter 5 to return");
                Console.WriteLine("--------------------------");
                int choice = ReadChoice();
                if (choice == 1)
                {
                    Console.WriteLine("1. Create Member\n2. View All Members\n3. Search Member\n4. Deactivate Member\n5. Delete Member");
                    int mChoice = ReadChoice();
                    if (mChoice == 1) memberService.CreateMember();
                    else if (mChoice == 2) memberService.GetAllMembers();
                    else if (mChoice == 3)
                    {
                        Console.WriteLine("1. Search by Phone\n2. Search by Email");
                        memberService.GetMemberByPhoneOrEmail(ReadChoice());
                    }
                    else if (mChoice == 4)
                    {
                        Console.WriteLine("Enter Member ID:");
                        memberService.UpdateMembershipStatus(ReadChoice());
                    }
                    else if (mChoice == 5)
                    {
                        Console.WriteLine("Enter Member ID:");
                        memberService.DeleteMember(ReadChoice());
                    }
                }
                else if (choice == 2)
                {
                    Console.WriteLine("1. Add Book\n2. View Books\n3. Add Book Copy\n4. Update Book Copy Status\n5. Search Books\n6. View All Available Books");
                    int bChoice = ReadChoice();
                    if (bChoice == 1) bookService.AddBook();
                    else if (bChoice == 2)
                    {
                        var books = bookRepository.GetValues();
                        if (books != null)
                        {
                            foreach (var b in books)
                                Console.WriteLine($"Book ID: {b.Id} | Title: {b.Title} | Author: {b.Author} | Category: {b.Category?.Name}");
                        }
                    }
                    else if (bChoice == 3) bookService.AddBookCopies();
                    else if (bChoice == 4) bookService.UpdateBookCopyStatus();
                    else if (bChoice == 5) bookService.SearchBooks();
                    else if (bChoice == 6) bookService.ViewAvailableBooks();
                }
                else if (choice == 3)
                {
                    Console.WriteLine("1. View All Pending Fines of Members");
                    Console.WriteLine("2. View fine History of all Members");
                    int fChoice = ReadChoice();
                    if (fChoice == 1) reportService.ViewMembersWithPendingFines();
                    else if (fChoice == 2) reportService.ViewFineHistory();
                }
                else if (choice == 4)
                {
                    Console.WriteLine("1. Books currently borrowed");
                    Console.WriteLine("2. Overdue books");
                    Console.WriteLine("3. Members with pending fines");
                    Console.WriteLine("4. Most borrowed books");
                    Console.WriteLine("5. Available books by category");
                    Console.WriteLine("6. Member borrowing history");
                    int rChoice = ReadChoice();
                    if (rChoice == 1) reportService.ViewCurrentlyBorrowedBooks();
                    else if (rChoice == 2) reportService.ViewOverdueBooks();
                    else if (rChoice == 3) reportService.ViewMembersWithPendingFines();
                    else if (rChoice == 4) reportService.ViewMostBorrowedBooks();
                    else if (rChoice == 5)
                    {
                        //Console.WriteLine("Enter Category ID:");
                        reportService.ViewAvailableBooksByCategory();
                    }
                    else if (rChoice == 6)
                    {
                        Console.WriteLine("Enter Member ID:");
                        reportService.ViewMemberBorrowingHistory(ReadChoice());
                    }
                }
                else if (choice == 5)
                {
                    break;
                }
            }
        }

        int ReadChoice()
        {
            int input;
            while (!int.TryParse(Console.ReadLine(), out input))
            {
                Console.WriteLine("Please enter a valid number");
            }
            return input;
        }

        static void Main(string[] args)
        {
            Program program = new Program();
            while (true)
            {
                Console.WriteLine("\n----------------------------------------");
                Console.WriteLine("Welcome to the Library Management System");
                Console.WriteLine("Enter 1 for Admin Access");
                Console.WriteLine("Enter 2 for Member Access");
                Console.WriteLine("Enter 3 to exit");
                int choice = program.ReadChoice();
                if (choice == 1)
                {
                    if (program.adminService.ValidateAdmin())
                    {
                        program.AdminManagement();
                    }
                    else
                    {
                        Console.WriteLine("Invalid Admin Credentials");
                    }
                }
                else if (choice == 2)
                {
                    try
                    {
                        Members member = program.memberService.ValidateMemberCredentials();
                        program.UserManagement(member.Id);
                    }
                    catch (InvalidMemberException ex)
                    {
                        Console.WriteLine("Invalid username or password: " + ex.Message);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                    }
                }
                else if (choice == 3)
                {
                    break;
                }
            }
        }
    }
}