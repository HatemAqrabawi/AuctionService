using AuctionService.Domain.Common;
using AuctionService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuctionService.DataAccess.Seeds;

public static class SeedData
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        var orgId = Guid.Parse("0BE226C5-FD91-48C1-9E3D-FC3F25235ED6");

        var sellerId = Guid.Parse("D3D6E3F3-A8A5-4F70-A682-352FF0C89B69");

        var bidder1Id = Guid.Parse("E885CD8C-7276-4870-A89A-57D82B19B3C1");

        var bidder2Id = Guid.Parse("BAC06FCF-8F47-4C6D-85B8-360604C29557");

        var auctionId = Guid.Parse("C88F10FD-CA5C-4A98-A433-F6F8312B7C42");

        var createdUtc = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc);
        var StartsUtc = new DateTime(2026, 6, 1, 10, 0, 0, DateTimeKind.Utc);
        var EndsUtc = new DateTime(2026, 6, 2, 10, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<Organization>()
            .HasData(new Organization
            {
                Id = orgId,
                Name = "Demo Organization",
                IsActive = true,
                AvailabilityId = Availability.Active,
                CreatedUtc = createdUtc
            });


        modelBuilder.Entity<User>()
            .HasData(
                new User
                {
                    Id = sellerId,
                    OrgId = orgId,
                    Email = "seller@test.com",
                    PasswordHash = "seller@1234@",
                    Role = UserRole.Seller,
                    AvailabilityId = Availability.Active,
                    CreatedUtc = createdUtc
                },

                new User
                {
                    Id = bidder1Id,
                    OrgId = orgId,
                    Email = "bidder1@test.com",
                    PasswordHash = "bidder1@1234@",
                    Role = UserRole.Bidder,
                    AvailabilityId = Availability.Active,
                    CreatedUtc = createdUtc
                },

                new User
                {
                    Id = bidder2Id,
                    OrgId = orgId,
                    Email = "bidder2@test.com",
                    PasswordHash = "bidder2@1234@",
                    Role = UserRole.Bidder,
                    AvailabilityId = Availability.Active,
                    CreatedUtc = createdUtc
                });


        modelBuilder.Entity<Auction>()
            .HasData(new Auction
            {
                Id = auctionId,
                OrgId = orgId,
                SellerUserId = sellerId,
                ItemTitle = "iPhone 15 Pro",
                Description = "Demo auction",
                StartingPrice = 100,
                ReserveMinPrice = 150,
                MinIncrement = 10,
                StartsUtc = StartsUtc,
                EndsUtc = EndsUtc,
                StateId = AuctionState.Live,
                AvailabilityId = Availability.Active,
                CreatedUtc = createdUtc
            });


        modelBuilder.Entity<AuctionStateTr>().HasData(
              new AuctionStateTr { StateId = (int)AuctionState.Draft, Lang = "en", Name = "Draft" },
              new AuctionStateTr { StateId = (int)AuctionState.Draft, Lang = "ar", Name = "مسودة" },
              new AuctionStateTr { StateId = (int)AuctionState.Scheduled, Lang = "en", Name = "Scheduled" },
              new AuctionStateTr { StateId = (int)AuctionState.Scheduled, Lang = "ar", Name = "مجدول" },
              new AuctionStateTr { StateId = (int)AuctionState.Live, Lang = "en", Name = "Live" },
              new AuctionStateTr { StateId = (int)AuctionState.Live, Lang = "ar", Name = "مباشر" },
              new AuctionStateTr { StateId = (int)AuctionState.Closed, Lang = "en", Name = "Closed" },
              new AuctionStateTr { StateId = (int)AuctionState.Closed, Lang = "ar", Name = "مغلق" },
              new AuctionStateTr { StateId = (int)AuctionState.Settled, Lang = "en", Name = "Settled" },
              new AuctionStateTr { StateId = (int)AuctionState.Settled, Lang = "ar", Name = "مستقر" },
              new AuctionStateTr { StateId = (int)AuctionState.Cancelled, Lang = "en", Name = "Cancelled" },
              new AuctionStateTr { StateId = (int)AuctionState.Cancelled, Lang = "ar", Name = "ملغي" }
          );


        modelBuilder.Entity<BidStateTr>().HasData(
            new BidStateTr { StateId = (int)BidState.Accepted, Lang = "en", Name = "Accepted" },
            new BidStateTr { StateId = (int)BidState.Accepted, Lang = "ar", Name = "مقبول" },
            new BidStateTr { StateId = (int)BidState.Rejected, Lang = "en", Name = "Rejected" },
            new BidStateTr { StateId = (int)BidState.Rejected, Lang = "ar", Name = "مرفوض" },
            new BidStateTr { StateId = (int)BidState.Outbid, Lang = "en", Name = "Outbid" },
            new BidStateTr { StateId = (int)BidState.Outbid, Lang = "ar", Name = "متجاوز" },
            new BidStateTr { StateId = (int)BidState.Winning, Lang = "en", Name = "Winning" },
            new BidStateTr { StateId = (int)BidState.Winning, Lang = "ar", Name = "فائز" }
        );
    }
}