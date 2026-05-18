using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Models;

namespace DataAccessLayer.Contexts
{
    public class LibraryContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5433;Database=Librarydb;Username=postgres;Password=postgres");
        }

        public DbSet<Admin> Admin { get; set; }

        public DbSet<Books> Books { get; set; }
        public DbSet<BookCopies> BookCopies { get; set; }
        public DbSet<Categories> Categories { get; set; }
        public DbSet<Borrowings> Borrowings { get; set; }
        public DbSet<Members> Members { get; set; }
        public DbSet<MembershipTypes> MembershipTypes { get; set; }
        public DbSet<FinePayments> FinePayments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Admin>(ad =>
            {
                ad.HasKey(ad => ad.Id).HasName("PK_Admin_Id");
                ad.HasData(
                    new Admin { Id = 1, Username = "user", Password = "password"}
                );
            });

            modelBuilder.Entity<MembershipTypes>(mt =>
            {
                mt.HasKey(mt => mt.Id).HasName("PK_Membership_Id");

                mt.HasDiscriminator<string>("MembershipKind")
                .HasValue<BasicMembershipType>("Basic")
                .HasValue<StudentMembershipType>("Student")
                .HasValue<PremiumMembershipType>("Premium");

                mt.Ignore(mt => mt.Name);

                mt.HasData(
                    new { Id = 1, MembershipKind = "Basic", MaxBooks = 2, BorrowDays = 7 },
                    new { Id = 2, MembershipKind = "Student", MaxBooks = 3, BorrowDays = 10 },
                    new { Id = 3, MembershipKind = "Premium", MaxBooks = 5, BorrowDays = 15 }
                );
            });

            modelBuilder.Entity<Books>(b =>
            {
                b.HasKey(b => b.Id).HasName("PK_Book_Id");

                b.HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryId)
                .HasConstraintName("FK_Book_Category")
                .OnDelete(DeleteBehavior.Restrict);

                b.HasIndex(b => b.ISBN).IsUnique();
            });

            modelBuilder.Entity<BookCopies>(bc =>
            {
                bc.HasKey(bc => bc.Id).HasName("PK_BookCopy_Id");

                bc.HasOne(bc => bc.Book)
                .WithMany(b => b.BookCopies)
                .HasForeignKey(bc => bc.BookId)
                .HasConstraintName("FK_BookCopy_Book")
                .OnDelete(DeleteBehavior.Restrict);

                bc.Property(bc => bc.Status)
                .HasConversion<string>();

                bc.HasIndex(bc => bc.SerialNo).IsUnique();
            });

            modelBuilder.Entity<Categories>(c =>
            {
                c.HasKey(c => c.Id).HasName("PK_Category_Id");
                c.HasIndex(c => c.Name).IsUnique();
            });

            modelBuilder.Entity<Borrowings>(br =>
            {
                br.HasKey(br => br.Id)
                .HasName("PK_Borrowing_Id");

                br.HasOne(br => br.Member)
                .WithMany(m => m.Borrowings)
                .HasForeignKey(br => br.MemberId)
                .HasConstraintName("FK_Borrowing_Member")
                .OnDelete(DeleteBehavior.Restrict);

                br.HasOne(br => br.BookCopy)
                .WithMany(bc => bc.Borrowings)
                .HasForeignKey(br => br.CopyId)
                .HasConstraintName("FK_Borrowing_BookCopy")
                .OnDelete(DeleteBehavior.Restrict);

                br.Property(br => br.IsFinePaid)
                .HasDefaultValue(false);

                br.Property(br => br.FineAmount)
                    .HasPrecision(18, 2)
                    .HasDefaultValue(0.0m); 

                br.Property(br => br.BorrowDate)
                  .HasDefaultValueSql("CURRENT_TIMESTAMP");

                br.HasIndex(br => new { br.MemberId, br.CopyId })
                  .HasFilter("\"ReturnDate\" IS NULL")
                  .IsUnique();
            });

            modelBuilder.Entity<Members>(m =>
            {
                m.HasKey(m => m.Id)
                .HasName("PK_Member_Id");

                m.HasOne(m => m.MembershipType)
                .WithMany(mt => mt.Member)
                .HasForeignKey(m => m.MembershipTypeId)
                .HasConstraintName("FK_Membership_Member")
                .OnDelete(DeleteBehavior.Restrict);

                m.HasIndex(m => m.Phone).IsUnique();
                m.HasIndex(m => m.Email).IsUnique();

                m.Property(m => m.IsActive)
                .HasDefaultValue(true);
            });

            modelBuilder.Entity<FinePayments>(f =>
            {
                f.HasKey(f => f.Id)
                .HasName("PK_FinePayment_Id");

                f.HasOne(f => f.Borrowing)
                .WithMany(br => br.FinePayments)
                .HasForeignKey(f => f.BorrowingId)
                .HasConstraintName("FK_FinePayment_Borrowing")
                .OnDelete(DeleteBehavior.Restrict);

                f.Property(f => f.AmountPaid)
                .HasPrecision(18, 2);

                f.Property(f => f.PaymentDate)
                  .HasDefaultValueSql("CURRENT_TIMESTAMP");
            });
        }
    }
}
