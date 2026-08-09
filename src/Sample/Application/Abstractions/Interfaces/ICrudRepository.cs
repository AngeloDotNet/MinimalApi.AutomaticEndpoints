namespace CrudMinimalApiSample.Application.Abstractions.Interfaces;

//TODO: clean up
//public interface ICrudRepository<TEntity, TKey>
//	where TEntity : class
//	where TKey : notnull
//{
//	Task<List<TEntity>> GetAllAsync(CancellationToken ct = default);
//	Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default);
//	Task<TEntity> AddAsync(TEntity entity, CancellationToken ct = default);
//	Task<TEntity?> UpdateAsync(TEntity entity, CancellationToken ct = default);
//	Task<bool> DeleteAsync(TKey id, CancellationToken ct = default);
//}