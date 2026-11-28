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
        builder.HasIndex(b => b.OpenLibraryKey).IsUnique();

        builder.Ignore(b => b.GenreName);

        builder.HasData([
            new() { Id = 1, Isbn = "9798576691074", OpenLibraryKey = "/works/OL35753476W", Title = ". NET Programming for Beginners", Genre = Genre.NonFiction, Description = null, Author = "Engr. Michael David", PublishedYear = 2020, CoverUrl = "https://covers.openlibrary.org/b/id/0-m.jpg", Price = 15.00m, Stock = 10 },
            new() { Id = 2, Isbn = "9780852554593", OpenLibraryKey = "/works/OL28222215W", Title = "Civil Disorder Is the Disease of Ibadan", Genre = Genre.History, Description = null, Author = "Ruth Watson", PublishedYear = 2003, CoverUrl = "https://covers.openlibrary.org/b/id/0-m.jpg", Price = 25.00m, Stock = 10 }
        ]);
    }
}
