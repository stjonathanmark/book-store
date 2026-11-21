using BookStore.Domain.Books;

namespace BookStore.Domain.Data;

public interface IUnitOfWork
{
    IBookRepository Books { get; }

    Task<int> CommitAsync();
}
