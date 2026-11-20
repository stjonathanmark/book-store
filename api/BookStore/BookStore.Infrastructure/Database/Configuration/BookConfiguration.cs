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

        // Todo: Add seed data
        //builder.HasData([
        //    new() { Id = 1, Isbn = "", OpenLibraryKey = "", Title = "", Description = "", Author = "", PublishedYear = 2026, CoverUrl = "", Price = 1.00m, Stock = 1 }
        //]);
    }
}
