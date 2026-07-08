using CrudMinimalApiSample.Application.Abstractions.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CrudMinimalApiSample.Infrastructure.Persistence;

public class CrudRepository<TEntity, TKey>(AppDbContext db) : ICrudRepository<TEntity, TKey>
    where TEntity : class
    where TKey : notnull
{
    public async Task<List<TEntity>> GetAllAsync(CancellationToken ct = default) => await db.Set<TEntity>().AsNoTracking().ToListAsync(ct);

    public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default) => await db.Set<TEntity>().FindAsync([id], ct);

    public async Task<TEntity> AddAsync(TEntity entity, CancellationToken ct = default)
    {
        db.Set<TEntity>().Add(entity);
        await db.SaveChangesAsync(ct);

        return entity;
    }

    public async Task<TEntity?> UpdateAsync(TEntity entity, CancellationToken ct = default)
    {
        var entry = db.Entry(entity);

        if (entry.State == EntityState.Detached)
        {
            db.Set<TEntity>().Attach(entity);
        }

        db.Set<TEntity>().Update(entity);
        await db.SaveChangesAsync(ct);

        return entity;
    }

    public async Task<bool> DeleteAsync(TKey id, CancellationToken ct = default)
    {
        var entity = await GetByIdAsync(id, ct);

        if (entity is null)
        {
            return false;
        }

        db.Set<TEntity>().Remove(entity);
        await db.SaveChangesAsync(ct);

        return true;
    }
}