using Microsoft.EntityFrameworkCore.Migrations;
using static System.Runtime.InteropServices.JavaScript.JSType;

#nullable disable

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class _AddStoredProcedures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR REPLACE FUNCTION calculate_member_total_fine(member_id INT)
                RETURNS DECIMAL
                LANGUAGE plpgsql
                AS $$
                BEGIN
                    RETURN (SELECT COALESCE(SUM(""FineAmount""), 0) 
                            FROM ""Borrowings"" 
                            WHERE ""MemberId"" = member_id AND ""IsFinePaid"" = FALSE);
                END;
                $$;"
            );

            migrationBuilder.Sql(@"
                CREATE OR REPLACE FUNCTION get_available_books_by_category(category_id INT)
                RETURNS TABLE(
                    ""BookId"" INT,
                    ""Title"" TEXT,
                    ""Author"" TEXT,
                    ""ISBN"" TEXT,
                    ""Category"" TEXT
                )
                LANGUAGE plpgsql
                AS $$
                BEGIN
                    RETURN QUERY
                    SELECT DISTINCT b.""Id"", b.""Title"", b.""Author"", b.""ISBN"", c.""Name""
                    FROM ""Books"" b
                    JOIN ""Categories"" c ON b.""CategoryId"" = c.""Id""
                    JOIN ""BookCopies"" bc ON bc.""BookId"" = b.""Id""
                    WHERE b.""CategoryId"" = category_id AND bc.""Status"" = 'Available';
                END;
                $$;
            ");

            migrationBuilder.Sql(@"
                CREATE OR REPLACE FUNCTION get_member_borrowing_summary(
                    IN m_id INT,
                    OUT ""ActiveBorrowedCount"" INT,
                    OUT ""ReturnedBooksCount"" INT,
                    OUT ""TotalUnpaidFine"" DECIMAL
                )
                LANGUAGE plpgsql
                AS $$
                BEGIN
                    SELECT COUNT(*) INTO ""ActiveBorrowedCount""
                    FROM ""Borrowings""
                    WHERE ""MemberId"" = m_id AND ""ReturnDate"" IS NULL;

                    SELECT COUNT(*) INTO ""ReturnedBooksCount""
                    FROM ""Borrowings""
                    WHERE ""MemberId"" = m_id AND ""ReturnDate"" IS NOT NULL;

                    ""TotalUnpaidFine"" := calculate_member_total_fine(m_id);
                END;
                $$;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS calculate_member_total_fine(INT); ");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS get_available_books_by_category(INT)");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS get_member_borrowing_summary(INT);");
        }
    }
}
