using BookStore.Domain.Books.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Database;

public class DataContext : DbContext
{
    public DataContext()
    { }

    public DataContext(DbContextOptions options)
        : base(options)
    { }

    public DbSet<Book> Books { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=bookstore.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
    }
}
