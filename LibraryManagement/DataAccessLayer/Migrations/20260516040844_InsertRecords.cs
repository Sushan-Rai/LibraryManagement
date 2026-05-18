using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class InsertRecords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Science Fiction" },
                    { 2, "History" },
                    { 3, "Biography" },
                    { 4, "Fantasy" },
                    { 5, "Mystery" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Title", "Author", "ISBN", "CategoryId" },
                values: new object[,]
                {
                    { 1, "Dune", "Frank Herbert", "9780441172719", 1 },
                    { 2, "Guns, Germs, and Steel", "Jared Diamond", "9780393317558", 2 },
                    { 3, "Steve Jobs", "Walter Isaacson", "9781451648539", 3 },
                    { 4, "The Hobbit", "J.R.R. Tolkien", "9780547928227", 4 },
                    { 5, "The Hound of the Baskervilles", "Arthur Conan Doyle", "9780451528018", 5 }
                });

            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "Id", "Name", "Phone", "Email", "Password", "IsActive", "MembershipTypeId" },
                values: new object[,]
                {
                    { 1, "John Doe", "1112223333", "john.doe@example.com", "pass1", true, 1 },
                    { 2, "Jane Smith", "4445556666", "jane.smith@example.com", "pass2", true, 2 },
                    { 3, "Sam Brown", "7778889999", "sam.brown@example.com", "pass3", true, 3 },
                    { 4, "Michael Scott", "1231231234", "mscott@example.com", "pass4", true, 1 },
                    { 5, "Pam Beesly", "3213214321", "pbeesly@example.com", "pass5", true, 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(table: "Members", keyColumn: "Id", keyValue: 1);
            migrationBuilder.DeleteData(table: "Members", keyColumn: "Id", keyValue: 2);
            migrationBuilder.DeleteData(table: "Members", keyColumn: "Id", keyValue: 3);
            migrationBuilder.DeleteData(table: "Members", keyColumn: "Id", keyValue: 4);
            migrationBuilder.DeleteData(table: "Members", keyColumn: "Id", keyValue: 5);

            migrationBuilder.DeleteData(table: "Books", keyColumn: "Id", keyValue: 1);
            migrationBuilder.DeleteData(table: "Books", keyColumn: "Id", keyValue: 2);
            migrationBuilder.DeleteData(table: "Books", keyColumn: "Id", keyValue: 3);
            migrationBuilder.DeleteData(table: "Books", keyColumn: "Id", keyValue: 4);
            migrationBuilder.DeleteData(table: "Books", keyColumn: "Id", keyValue: 5);

            migrationBuilder.DeleteData(table: "Categories", keyColumn: "Id", keyValue: 1);
            migrationBuilder.DeleteData(table: "Categories", keyColumn: "Id", keyValue: 2);
            migrationBuilder.DeleteData(table: "Categories", keyColumn: "Id", keyValue: 3);
            migrationBuilder.DeleteData(table: "Categories", keyColumn: "Id", keyValue: 4);
            migrationBuilder.DeleteData(table: "Categories", keyColumn: "Id", keyValue: 5);
        }
    }
}
