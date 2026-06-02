using AuctionService.Application.Interfaces.Repositories;
using AuctionService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuctionService.DataAccess.Repositories;

public class AuctionRepository : Repository<Auction>, IAuctionRepository
{
    public AuctionRepository(AuctionDbContext context) : base(context)
    {
    }

    public async Task<Auction?> GetAuctionForBiddingAsync(Guid auctionId, CancellationToken cancellationToken)
    {
        return await _context.Auctions
            .Include(x => x.Bids)
            .FirstOrDefaultAsync(
                x => x.Id == auctionId,
                cancellationToken);
    }

    public void AddOutboxMessage(OutboxMessage message)
    {
        _context.OutboxMessages.Add(message);
    }
    public async Task AddAuditLogAsync(AuctionAuditLog auditLog, CancellationToken cancellationToken)
    {
        await _context.AuctionAuditLogs.AddAsync(auditLog, cancellationToken);
    }
}