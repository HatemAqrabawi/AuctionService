using AuctionService.Application.Interfaces.Repositories;
using AuctionService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuctionService.DataAccess.Repositories;

public class BidRepository : Repository<Bid>, IBidRepository
{
    public BidRepository(AuctionDbContext context) : base(context)
    {
    }

    public async Task<Bid?> GetByIdempotencyKeyAsync(Guid auctionId, string idempotencyKey, CancellationToken cancellationToken)
    {
        return await _context.Bids
            .FirstOrDefaultAsync(
                x =>
                    x.AuctionId == auctionId &&
                    x.IdempotencyKey == idempotencyKey,
                cancellationToken);
    }
}