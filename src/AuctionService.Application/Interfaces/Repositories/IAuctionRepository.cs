using AuctionService.Domain.Entities;
namespace AuctionService.Application.Interfaces.Repositories;

public interface IAuctionRepository: IRepository<Auction>
{
    Task<Auction?> GetAuctionForBiddingAsync(Guid auctionId, CancellationToken cancellationToken);
    void AddOutboxMessage(OutboxMessage message);
    Task AddAuditLogAsync(AuctionAuditLog auditLog, CancellationToken cancellationToken);
}