using System.Linq.Expressions;

namespace BookStore.Domain.Data.Repositories;

public interface IBaseRepository<TEntity, TId>
    where TEntity : class
    where TId : IEquatable<TId>
{
    int EntitiesFound { get; }

    #region Create 

    Task CreateAsync(TEntity entity);

    #endregion

    #region Read

    Task<List<TEntity>> GetAsync(string? orderBy = null, int? pageNumer = null, int? pageSize = null);

    Task<List<TEntity>> GetAsync(string filter, string? orderBy = null, int? pageNumer = null, int? pageSize = null);

    Task<List<TEntity>> GetAsync(Expression<Func<TEntity, bool>>? predicate, string? orderBy = null, int? pageNumber = null, int? pageSize = null);

    Task<TEntity?> GetAsync(TId id);

    #endregion

    #region Update

    void Update(TEntity entity);

    #endregion

    #region Delete

    DeletionStatus Delete(TEntity entity);

    Task<DeletionStatus> DeleteAsync(TId id);

    #endregion
}
