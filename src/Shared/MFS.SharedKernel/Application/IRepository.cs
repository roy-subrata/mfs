using MFS.SharedKernel.Domain;

namespace MFS.SharedKernel.Application;

public interface IRepository<T> where T : AggregateRoot
{
    Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<T> AddAsync(T entity, CancellationToken ct = default);
    Task UpdateAsync(T entity, CancellationToken ct = default);
    Task DeleteAsync(T entity, CancellationToken ct = default);
}
