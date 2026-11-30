using BookStore.Domain.Books.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Infrastructure.Database.Configuration;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("books");

        builder.HasKey(b => b.Id);
        builder.HasIndex(b => b.Title);
        builder.HasIndex(b => b.Author);
        builder.HasIndex(b => b.Genre);
        builder.HasIndex(b => b.Isbn).IsUnique();
        builder.HasIndex(b => b.OpenLibraryKey).IsUnique();

        builder.Ignore(b => b.GenreName);

        builder.HasData([
            new() { Id = 1, Isbn = "9798576691074", OpenLibraryKey = "/works/OL35753476W", Title = ". NET Programming for Beginners", Genre = Genre.NonFiction, Description = null, Author = "Engr. Michael David", PublishedYear = 2020, CoverUrl = "https://covers.openlibrary.org/b/id/0-m.jpg", Price = 15.00m, Stock = 10 },
            new() { Id = 2, Isbn = "9780852554593", OpenLibraryKey = "/works/OL28222215W", Title = "Civil Disorder Is the Disease of Ibadan", Genre = Genre.NonFiction, Description = null, Author = "Ruth Watson", PublishedYear = 2003, CoverUrl = "https://covers.openlibrary.org/b/id/0-m.jpg", Price = 25.00m, Stock = 17 },
            new() { Id = 3, Isbn = "9781349480944", OpenLibraryKey = "/works/OL20712503W", Title = "The  Economics of NCAA Basketball", Genre = Genre.NonFiction, Description = null, Author = "T. McFall", PublishedYear = 2014, CoverUrl = "https://covers.openlibrary.org/b/id/9392273-m.jpg", Price = 18.00m, Stock = 21 },
            new() { Id = 4, Isbn = "9780743499125", OpenLibraryKey = "/works/OL14951964W", Title = "The  stars at war II", Genre = Genre.SciFi, Description = null, Author = "David Weber", PublishedYear = 2005, CoverUrl = "https://covers.openlibrary.org/b/id/479572-m.jpg", Price = 35.00m, Stock = 14 },
            new() { Id = 5, Isbn = "9781841065281", OpenLibraryKey = "/works/OL9982912W", Title = "Harry Potter and the Chamber of Secrets", Genre = Genre.Fiction, Description = null, Author = "Patrick O'Kane", PublishedYear = 2001, CoverUrl = "https://covers.openlibrary.org/b/id/0-m.jpg", Price = 27.00m, Stock = 19 },
            new() { Id = 6, Isbn = "9780471192640", OpenLibraryKey = "/works/OL2711532W", Title = "A House Divided...", Genre = Genre.History, Description = null, Author = "Edward L. Ayers", PublishedYear = 1997, CoverUrl = "https://covers.openlibrary.org/b/id/301856-m.jpg", Price = 21.00m, Stock = 34 },
            new() { Id = 7, Isbn = "9781980551096", OpenLibraryKey = "/works/OL24312190W", Title = "The  Mystery of Sasassa Valley", Genre = Genre.Mystery, Description = null, Author = "Arthur Conan Doyle", PublishedYear = 2014, CoverUrl = "https://covers.openlibrary.org/b/id/10828725-m.jpg", Price = 36.00m, Stock = 56 },
            new() { Id = 8, Isbn = "0439704286", OpenLibraryKey = "/works/OL15696181W", Title = "Aloha, Scooby-Doo!", Genre = Genre.Children, Description = "Scooby-Doo and the gang are in Hawaii looking forward to the big kahuna surfing contest, but then a Wikki Tikki monster invades the island and begins to wreak havoc.", Author = "Suzanne Weyn", PublishedYear = 2004, CoverUrl = "https://covers.openlibrary.org/b/id/6793382-m.jpg", Price = 40.00m, Stock = 23 },
            new() { Id = 9, Isbn = "0307930114", OpenLibraryKey = "/works/OL28652532W", Title = "Busy As a Bee! (Dr. Seuss/Cat in the Hat", Genre = Genre.Children, Description = null, Author = "Mary Tillworth, Christopher Moroney", PublishedYear = 2012, CoverUrl = "https://covers.openlibrary.org/b/id/12865977-m.jpg", Price = 14.00m, Stock = 45 },
            new() { Id = 10, Isbn = "9780823954308", OpenLibraryKey = "/works/OL14850334W", Title = "A book as a places day in the life of a colonial innkeeper", Genre = Genre.Biography, Description = "Describes the life of a colonial Massachusetts innkeeper, including his daily work, the rules he had to follow, and life in his town.", Author = "Ruth Watson", PublishedYear = 2000, CoverUrl = "https://covers.openlibrary.org/b/id/9909036-m.jpg", Price = 50.00m, Stock = 22 }
        ]);
    }
}
