using CrudMinimalApiSample.Application.Abstractions.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CrudMinimalApiSample.Infrastructure.Persistence;

public class CrudRepository<TEntity, TKey> : ICrudRepository<TEntity, TKey>
    where TEntity : class
    where TKey : notnull
{
    private readonly AppDbContext _db;

    public CrudRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<TEntity>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Set<TEntity>()
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
    {
        return await _db.Set<TEntity>().FindAsync([id], ct);
    }

    public async Task<TEntity> AddAsync(TEntity entity, CancellationToken ct = default)
    {
        _db.Set<TEntity>().Add(entity);
        await _db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task<TEntity?> UpdateAsync(TEntity entity, CancellationToken ct = default)
    {
        var entry = _db.Entry(entity);
        if (entry.State == EntityState.Detached)
        {
            _db.Set<TEntity>().Attach(entity);
        }

        _db.Set<TEntity>().Update(entity);
        await _db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task<bool> DeleteAsync(TKey id, CancellationToken ct = default)
    {
        var entity = await GetByIdAsync(id, ct);

        if (entity is null)
        {
            return false;
        }

        _db.Set<TEntity>().Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}