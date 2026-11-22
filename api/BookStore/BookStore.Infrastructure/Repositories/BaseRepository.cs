using BookStore.Domain.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;

namespace BookStore.Infrastructure.Repositories;

public abstract class BaseRepository<TEntity, TId>(DbContext dbContext) : IBaseRepository<TEntity, TId>
    where TEntity : class
    where TId : IEquatable<TId>
{
    protected readonly DbSet<TEntity> set = dbContext.Set<TEntity>();
    protected readonly DbContext context = dbContext;

    public int EntitiesFound { get; protected set; }

    #region Create

    public async Task CreateAsync(TEntity entity)
    {
        await set.AddAsync(entity);
    }

    #endregion

    #region Read

    public async Task<List<TEntity>> GetAsync(string? orderBy = null, int? pageNumber = null, int? pageSize = null)
    {
        return await GetEntitiesAsync(null, null, pageNumber, pageSize, orderBy);
    }

    public async Task<List<TEntity>> GetAsync(string filter, string? orderBy = null, int? pageNumber = null, int? pageSize = null)
    {
        return await GetEntitiesAsync(null, filter, pageNumber, pageSize, orderBy);
    }

    public async Task<List<TEntity>> GetAsync(Expression<Func<TEntity, bool>>? predicate, string? orderBy = null, int? pageNumber = null, int? pageSize = null)
    {
        return await GetEntitiesAsync(predicate, null, pageNumber, pageSize, orderBy);
    }

    public async Task<TEntity?> GetAsync(TId id)
    {
        return await set.FindAsync(id);
    }

    #endregion

    #region Update

    public void Update(TEntity entity)
    {
        set.Update(entity);
    }

    #endregion

    #region Delete

    public DeletionStatus Delete(TEntity entity)
    {
        if (entity is null) return DeletionStatus.NotFound;

        set.Remove(entity);

        return context.Entry(entity).State == EntityState.Deleted
            ? DeletionStatus.Successful
            : DeletionStatus.NotDeleted;
    }

    public async Task<DeletionStatus> DeleteAsync(TId id)
    {
        var entity = await GetAsync(id);

        return Delete(entity!);
    }

    #endregion

    #region Helper Methods

    protected async Task<List<TEntity>> GetEntitiesAsync(Expression<Func<TEntity, bool>>? predicate = null, string? filter = null, int? pageNumber = null, int? pageSize = null, string? orderBy = null)
    {
        var query = GetCountQuery(predicate, filter);

        EntitiesFound = query.Count();

        query = GetDataQuery(query, pageNumber, pageSize, orderBy);

        return await query.ToListAsync();
    }

    private IQueryable<TEntity> GetCountQuery(Expression<Func<TEntity, bool>>? predicate = null, string? filter = null)
    {
        var query = predicate is null
            ? string.IsNullOrWhiteSpace(filter)
                ? set
                : set.Where(filter)
            : set.Where(predicate);

        return query;
    }

    private IQueryable<TEntity> GetDataQuery(IQueryable<TEntity> query, int? pageNumber = null, int? pageSize = null, string? orderBy = null)
    {
        var take = pageSize;
        var skip = (pageNumber.HasValue && pageSize.HasValue) ? (pageNumber.Value - 1) * pageSize : null;

        EntitiesFound = query.Count();

        if (!string.IsNullOrEmpty(orderBy))
            query = query.OrderBy(orderBy);

        if (skip.HasValue)
            query = query.Skip(skip.Value);

        if (take.HasValue)
            query = query.Take(take.Value);

        return query;
    }

    #endregion
}
