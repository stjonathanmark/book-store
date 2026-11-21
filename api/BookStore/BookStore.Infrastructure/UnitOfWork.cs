using BookStore.Domain.Books;
using BookStore.Domain.Data;
using BookStore.Infrastructure.Database;
using BookStore.Infrastructure.Repositories;

namespace BookStore.Infrastructure;

public class UnitOfWork(DataContext context) : IUnitOfWork
{
    private readonly Dictionary<string, object> repos = [];

    public IBookRepository Books => GetRepository<BookRepository>();

    public async Task<int> CommitAsync()
    {
        return await context.SaveChangesAsync();
    }

    private TRepository GetRepository<TRepository>()
    {
        var repoName = typeof(TRepository).Name;

        repos.TryAdd(repoName, Activator.CreateInstance(typeof(TRepository), [context])!);

        return (TRepository)repos[repoName];
    }
}
