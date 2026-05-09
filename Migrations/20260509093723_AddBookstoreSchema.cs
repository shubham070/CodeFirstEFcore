using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeFirstEFCore.Migrations
{
    /// <inheritdoc />
    public partial class AddBookstoreSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "bookstore");

            migrationBuilder.RenameTable(
                name: "Publishers",
                newName: "Publishers",
                newSchema: "bookstore");

            migrationBuilder.RenameTable(
                name: "Categories",
                newName: "Categories",
                newSchema: "bookstore");

            migrationBuilder.RenameTable(
                name: "Books",
                newName: "Books",
                newSchema: "bookstore");

            migrationBuilder.RenameTable(
                name: "Authors",
                newName: "Authors",
                newSchema: "bookstore");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "Publishers",
                schema: "bookstore",
                newName: "Publishers");

            migrationBuilder.RenameTable(
                name: "Categories",
                schema: "bookstore",
                newName: "Categories");

            migrationBuilder.RenameTable(
                name: "Books",
                schema: "bookstore",
                newName: "Books");

            migrationBuilder.RenameTable(
                name: "Authors",
                schema: "bookstore",
                newName: "Authors");
        }
    }
}
