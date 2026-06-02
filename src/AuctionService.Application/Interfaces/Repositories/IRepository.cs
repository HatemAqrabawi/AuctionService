using AuctionService.Domain.Entities;

namespace AuctionService.Application.Interfaces.Repositories;

public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(Guid id,CancellationToken cancellationToken);

    Task AddAsync(T entity,CancellationToken cancellationToken);

    void Update(T entity);

    void Remove(T entity);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}