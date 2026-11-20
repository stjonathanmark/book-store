using BookStore.Domain.Books;
using BookStore.Domain.Books.Entities;
using BookStore.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly DbSet<Book> books;

    public BookRepository(DataContext context)
    {
        books = context.Set<Book>();
    }
}
