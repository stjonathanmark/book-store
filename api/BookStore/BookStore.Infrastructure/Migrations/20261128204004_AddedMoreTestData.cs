using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BookStore.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedMoreTestData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "books",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Genre", "Stock" },
                values: new object[] { 6, 17 });

            migrationBuilder.InsertData(
                table: "books",
                columns: new[] { "Id", "Author", "CoverUrl", "Description", "Genre", "Isbn", "OpenLibraryKey", "Price", "PublishedYear", "Stock", "Title" },
                values: new object[,]
                {
                    { 3, "T. McFall", "https://covers.openlibrary.org/b/id/9392273-m.jpg", null, 6, "9781349480944", "/works/OL20712503W", 18.00m, 2014, 21, "The  Economics of NCAA Basketball" },
                    { 4, "David Weber", "https://covers.openlibrary.org/b/id/479572-m.jpg", null, 7, "9780743499125", "/works/OL14951964W", 35.00m, 2005, 14, "The  stars at war II" },
                    { 5, "Patrick O'Kane", "https://covers.openlibrary.org/b/id/0-m.jpg", null, 3, "9781841065281", "/works/OL9982912W", 27.00m, 2001, 19, "Harry Potter and the Chamber of Secrets" },
                    { 6, "Edward L. Ayers", "https://covers.openlibrary.org/b/id/301856-m.jpg", null, 4, "9780471192640", "/works/OL2711532W", 21.00m, 1997, 34, "A House Divided..." },
                    { 7, "Arthur Conan Doyle", "https://covers.openlibrary.org/b/id/10828725-m.jpg", null, 5, "9781980551096", "/works/OL24312190W", 36.00m, 2014, 56, "The  Mystery of Sasassa Valley" },
                    { 8, "Suzanne Weyn", "https://covers.openlibrary.org/b/id/6793382-m.jpg", "Scooby-Doo and the gang are in Hawaii looking forward to the big kahuna surfing contest, but then a Wikki Tikki monster invades the island and begins to wreak havoc.", 1, "0439704286", "/works/OL15696181W", 40.00m, 2004, 23, "Aloha, Scooby-Doo!" },
                    { 9, "Mary Tillworth, Christopher Moroney", "https://covers.openlibrary.org/b/id/12865977-m.jpg", null, 1, "0307930114", "/works/OL28652532W", 14.00m, 2012, 45, "Busy As a Bee! (Dr. Seuss/Cat in the Hat" },
                    { 10, "Ruth Watson", "https://covers.openlibrary.org/b/id/9909036-m.jpg", "Describes the life of a colonial Massachusetts innkeeper, including his daily work, the rules he had to follow, and life in his town.", 0, "9780823954308", "/works/OL14850334W", 50.00m, 2000, 22, "A book as a places day in the life of a colonial innkeeper" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "books",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "books",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "books",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "books",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "books",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "books",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "books",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "books",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.UpdateData(
                table: "books",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Genre", "Stock" },
                values: new object[] { 4, 10 });
        }
    }
}
