using AuctionService.Application.DTOs;

namespace AuctionService.Application.Interfaces;

public interface IBidService
{
    Task<BidResponse> PlaceBidAsync(Guid auctionId, PlaceBidRequest request, string idempotencyKey, CancellationToken cancellationToken);
}