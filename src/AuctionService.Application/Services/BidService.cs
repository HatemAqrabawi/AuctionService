using AuctionService.Application.DTOs;
using AuctionService.Application.Interfaces;
using AuctionService.Application.Interfaces.Repositories;
using AuctionService.Domain.Common;
using AuctionService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using AuctionService.Domain.Exceptions;

namespace AuctionService.Application.Services;
 
public class BidService : IBidService
{
    private readonly IAuctionRepository _auctionRepository;

    private readonly IBidRepository _bidRepository;

    private readonly ITenantContext _tenantContext;

    public BidService(
        IAuctionRepository auctionRepository,
        IBidRepository bidRepository,
        ITenantContext tenantContext)
    {
        _auctionRepository = auctionRepository;

        _bidRepository = bidRepository;

        _tenantContext = tenantContext;
    }

    public async Task<BidResponse> PlaceBidAsync(
        Guid auctionId,
        PlaceBidRequest request,
        string idempotencyKey,
        CancellationToken cancellationToken)
    {
        var existingBid =
            await _bidRepository.GetByIdempotencyKeyAsync(
                auctionId,
                idempotencyKey,
                cancellationToken);

        if (existingBid is not null)
        {
            return new BidResponse
            {
                BidId = existingBid.Id,
                Amount = existingBid.Amount,
                State = existingBid.StateId.ToString(),
                PlacedUtc = existingBid.PlacedUtc
            };
        }


        var auction =
            await _auctionRepository.GetAuctionForBiddingAsync(
                auctionId,
                cancellationToken);

        if (auction is null)
        {
            throw new Exception("Auction not found");
        }


        if (auction.StateId != AuctionState.Live)
        {
            throw new Exception("Auction is not live");
        }


        if (auction.SellerUserId == _tenantContext.UserId)
        {
            throw new Exception(
                "Seller cannot bid on own auction");
        }


        var currentWinningBid =
            auction.Bids
                .FirstOrDefault(x =>
                    x.StateId == BidState.Winning);


        var minimumAmount =
            currentWinningBid is null
                ? auction.StartingPrice
                : currentWinningBid.Amount +
                  auction.MinIncrement;


        if (request.Amount < minimumAmount)
        {
            throw new Exception(
                $"Minimum allowed bid is {minimumAmount}");
        }


        if (currentWinningBid is not null)
        {
            if (currentWinningBid.BidderUserId ==
                _tenantContext.UserId)
            {
                throw new Exception(
                    "Cannot outbid your own winning bid");
            }

            currentWinningBid.StateId = BidState.Outbid;
        }


        var newBid = new Bid
        {
            Id = Guid.NewGuid(),
            AuctionId = auction.Id,
            BidderUserId = _tenantContext.UserId,
            Amount = request.Amount,
            PlacedUtc = DateTime.UtcNow,
            IdempotencyKey = idempotencyKey,
            StateId = BidState.Winning,
            CreatedUtc = DateTime.UtcNow,
            RowVersion = new byte[] { 0, 0, 0, 0, 0, 0, 0, 1 }
        };


        await _bidRepository.AddAsync(
            newBid,
            cancellationToken);


        auction.CurrentHighBidId = newBid.Id;


        var auditLog = new AuctionAuditLog
        {
            Id = Guid.NewGuid(),
            AuctionId = auction.Id,
            CreatedByUserId = _tenantContext.UserId,
            Reason = "Bid placed",
            MetadataJson =
                $"{{\"amount\": {request.Amount}}}",
            CreatedUtc = DateTime.UtcNow,
            RowVersion = new byte[] { 0, 0, 0, 0, 0, 0, 0, 1 }
        };


        var outboxMessage = new OutboxMessage
        {
            Id = Guid.NewGuid(),
            Type = "BidAccepted",
            PayloadJson =$"{{\"bidId\":\"{newBid.Id}\"}}",
            CreatedUtc = DateTime.UtcNow,
            RowVersion = new byte[] { 0, 0, 0, 0, 0, 0, 0, 1 }
        };

        //auction.AuditLogs.Add(auditLog);
        //_auctionRepository.AddOutboxMessage(outboxMessage);

        //try
        //{
        //    await _auctionRepository.SaveChangesAsync(
        //        cancellationToken);
        //}
        //catch (DbUpdateConcurrencyException)
        //{
        //    throw new ConflictException(
        //        "Auction was modified by another bidder. Please retry.");
        //}
        //auction.AuditLogs.Add(auditLog);
        //_auctionRepository.AddOutboxMessage(outboxMessage);

        //await _auctionRepository.SaveChangesAsync(cancellationToken);

        await _auctionRepository.AddAuditLogAsync(auditLog, cancellationToken);
        _auctionRepository.AddOutboxMessage(outboxMessage);

        await _auctionRepository.SaveChangesAsync(cancellationToken);

        return new BidResponse
        {
            BidId = newBid.Id,
            Amount = newBid.Amount,
            State = newBid.StateId.ToString(),
            PlacedUtc = newBid.PlacedUtc
        };
    }
}