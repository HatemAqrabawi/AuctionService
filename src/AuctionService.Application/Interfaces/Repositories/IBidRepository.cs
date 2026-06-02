using AuctionService.Domain.Entities;

namespace AuctionService.Application.Interfaces.Repositories;

public interface IBidRepository : IRepository<Bid>
{
    Task<Bid?> GetByIdempotencyKeyAsync(Guid auctionId, string idempotencyKey, CancellationToken cancellationToken);
}