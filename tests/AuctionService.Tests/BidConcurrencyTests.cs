using AuctionService.Application.DTOs;
using AuctionService.Application.Services;
using AuctionService.DataAccess;
using AuctionService.DataAccess.Repositories;
using AuctionService.Domain.Common;
using AuctionService.Domain.Entities;
using AuctionService.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace AuctionService.Tests;

public class BidConcurrencyTests
{
    [Fact]
    public async Task ConcurrentBids_ShouldHaveExactlyOneWinner()
    {
        var options = new DbContextOptionsBuilder<AuctionDbContext>()
            .UseInMemoryDatabase(databaseName: "TestDb_Concurrent_" + Guid.NewGuid())
            .Options;

        var orgId = Guid.NewGuid();
        var sellerId = Guid.NewGuid();
        var auctionId = Guid.NewGuid();

        using (var context = new AuctionDbContext(options))
        {
            context.Organizations.Add(new Organization
            {
                Id = orgId,
                Name = "Test Org",
                IsActive = true,
                CreatedUtc = DateTime.UtcNow,
                RowVersion = new byte[] { 0, 0, 0, 0, 0, 0, 0, 1 }
            });

            context.Users.Add(new User
            {
                Id = sellerId,
                OrgId = orgId,
                Email = "seller@test.com",
                PasswordHash = "hash",
                Role = UserRole.Seller,
                CreatedUtc = DateTime.UtcNow,
                RowVersion = new byte[] { 0, 0, 0, 0, 0, 0, 0, 1 }
            });

            context.Auctions.Add(new Auction
            {
                Id = auctionId,
                OrgId = orgId,
                SellerUserId = sellerId,
                ItemTitle = "Test Item",
                Description = "Test",
                StartingPrice = 100,
                ReserveMinPrice = 150,
                MinIncrement = 10,
                StartsUtc = DateTime.UtcNow.AddHours(-1),
                EndsUtc = DateTime.UtcNow.AddHours(1),
                StateId = AuctionState.Live,
                CreatedUtc = DateTime.UtcNow,
                RowVersion = new byte[] { 0, 0, 0, 0, 0, 0, 0, 1 }
            });

            var bidderIds = Enumerable.Range(1, 50)
                .Select(i => Guid.NewGuid())
                .ToList();

            foreach (var bidderId in bidderIds)
            {
                context.Users.Add(new User
                {
                    Id = bidderId,
                    OrgId = orgId,
                    Email = $"bidder{bidderId}@test.com",
                    PasswordHash = "hash",
                    Role = UserRole.Bidder,
                    CreatedUtc = DateTime.UtcNow,
                    RowVersion = new byte[] { 0, 0, 0, 0, 0, 0, 0, 1 }
                });
            }

            await context.SaveChangesAsync();
        }

        var tasks = Enumerable.Range(0, 50).Select(async index =>
        {
            try
            {
                using var context = new AuctionDbContext(options);
                var auctionRepo = new AuctionRepository(context);
                var bidRepo = new BidRepository(context);
                var tenantContext = new TenantContext
                {
                    UserId = await context.Users
                        .Where(u => u.Role == UserRole.Bidder)
                        .Skip(index)
                        .Select(u => u.Id)
                        .FirstAsync(),
                    OrgId = orgId,
                    Role = UserRole.Bidder
                };

                var bidService = new BidService(auctionRepo, bidRepo, tenantContext);

                var request = new PlaceBidRequest { Amount = 110 };
                await bidService.PlaceBidAsync(auctionId, request, $"key-{index}", CancellationToken.None);
                return true;
            }
            catch
            {
                return false;
            }
        }).ToList();

        await Task.WhenAll(tasks);

        using (var context = new AuctionDbContext(options))
        {
            var winningBids = await context.Bids
                .Where(b => b.AuctionId == auctionId && b.StateId == BidState.Winning)
                .ToListAsync();

            Assert.Single(winningBids);
        }
    }

    [Fact]
    public async Task IdempotencyKey_ShouldReturnSameResponse()
    {
        var options = new DbContextOptionsBuilder<AuctionDbContext>()
            .UseInMemoryDatabase(databaseName: "TestDb_Idempotency_" + Guid.NewGuid())
            .Options;

        var orgId = Guid.NewGuid();
        var sellerId = Guid.NewGuid();
        var bidderId = Guid.NewGuid();
        var auctionId = Guid.NewGuid();

        using (var context = new AuctionDbContext(options))
        {
            context.Organizations.Add(new Organization
            {
                Id = orgId,
                Name = "Test Org",
                IsActive = true,
                CreatedUtc = DateTime.UtcNow,
                RowVersion = new byte[] { 0, 0, 0, 0, 0, 0, 0, 1 }
            });

            context.Users.Add(new User
            {
                Id = sellerId,
                OrgId = orgId,
                Email = "seller@test.com",
                PasswordHash = "hash",
                Role = UserRole.Seller,
                CreatedUtc = DateTime.UtcNow,
                RowVersion = new byte[] { 0, 0, 0, 0, 0, 0, 0, 1 }
            });

            context.Users.Add(new User
            {
                Id = bidderId,
                OrgId = orgId,
                Email = "bidder@test.com",
                PasswordHash = "hash",
                Role = UserRole.Bidder,
                CreatedUtc = DateTime.UtcNow,
                RowVersion = new byte[] { 0, 0, 0, 0, 0, 0, 0, 1 }
            });

            context.Auctions.Add(new Auction
            {
                Id = auctionId,
                OrgId = orgId,
                SellerUserId = sellerId,
                ItemTitle = "Test Item",
                Description = "Test",
                StartingPrice = 100,
                ReserveMinPrice = 150,
                MinIncrement = 10,
                StartsUtc = DateTime.UtcNow.AddHours(-1),
                EndsUtc = DateTime.UtcNow.AddHours(1),
                StateId = AuctionState.Live,
                CreatedUtc = DateTime.UtcNow,
                RowVersion = new byte[] { 0, 0, 0, 0, 0, 0, 0, 1 }
            });

            await context.SaveChangesAsync();
        }

        var idempotencyKey = "test-key-123";
        BidResponse? result1;
        BidResponse? result2;

        using (var context = new AuctionDbContext(options))
        {
            var auctionRepo = new AuctionRepository(context);
            var bidRepo = new BidRepository(context);
            var tenantContext = new TenantContext
            {
                UserId = bidderId,
                OrgId = orgId,
                Role = UserRole.Bidder
            };

            var bidService = new BidService(auctionRepo, bidRepo, tenantContext);
            var request = new PlaceBidRequest { Amount = 110 };

            result1 = await bidService.PlaceBidAsync(auctionId, request, idempotencyKey, CancellationToken.None);
        }

        using (var context = new AuctionDbContext(options))
        {
            var auctionRepo = new AuctionRepository(context);
            var bidRepo = new BidRepository(context);
            var tenantContext = new TenantContext
            {
                UserId = bidderId,
                OrgId = orgId,
                Role = UserRole.Bidder
            };

            var bidService = new BidService(auctionRepo, bidRepo, tenantContext);
            var request = new PlaceBidRequest { Amount = 110 };

            result2 = await bidService.PlaceBidAsync(auctionId, request, idempotencyKey, CancellationToken.None);
        }

        Assert.Equal(result1.BidId, result2.BidId);
        Assert.Equal(result1.Amount, result2.Amount);

        using (var context = new AuctionDbContext(options))
        {
            var bidCount = await context.Bids
                .CountAsync(b => b.IdempotencyKey == idempotencyKey);

            Assert.Equal(1, bidCount);
        }
    }
}