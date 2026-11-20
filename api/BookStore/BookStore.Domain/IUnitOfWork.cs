using BookStore.Domain.Books;

namespace BookStore.Domain;

public interface IUnitOfWork
{
    IBookRepository Books { get; }

    Task<int> CommitAsync();
}
