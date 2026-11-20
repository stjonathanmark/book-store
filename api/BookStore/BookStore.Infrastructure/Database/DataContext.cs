using BookStore.Domain.Books.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Database;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions options)
        : base(options)
    { }

    public DbSet<Book> Books { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
    }
}
