using AuctionService.Domain.Common;
using AuctionService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuctionService.DataAccess.Configurations;

public class BidConfiguration
    : IEntityTypeConfiguration<Bid>
{
    public void Configure(
        EntityTypeBuilder<Bid> builder)
    {
        builder.ToTable("Bids");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Amount)
            .HasPrecision(18, 2);

        builder.Property(x => x.IdempotencyKey)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.RejectReason)
            .HasMaxLength(500);

        builder.Property(x => x.RowVersion)
            .IsRowVersion();

        builder.HasIndex(x =>
            new
            {
                x.AuctionId,
                x.StateId
            });

        builder.HasIndex(x =>
            new
            {
                x.AuctionId,
                x.IdempotencyKey
            })
            .IsUnique();

        builder.HasOne(x => x.Auction)
            .WithMany(x => x.Bids)
            .HasForeignKey(x => x.AuctionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Bidder)
            .WithMany()
            .HasForeignKey(x => x.BidderUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x =>
            x.AvailabilityId != Availability.Deleted);
    }
}