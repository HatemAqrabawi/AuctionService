using AuctionService.Domain.Common;
using AuctionService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuctionService.DataAccess.Configurations;

public class AuctionConfiguration
    : IEntityTypeConfiguration<Auction>
{
    public void Configure(
        EntityTypeBuilder<Auction> builder)
    {
        builder.ToTable("Auctions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ItemTitle)
            .HasMaxLength(300)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(4000);

        builder.Property(x => x.StartingPrice)
            .HasPrecision(18, 2);

        builder.Property(x => x.ReserveMinPrice)
            .HasPrecision(18, 2);

        builder.Property(x => x.MinIncrement)
            .HasPrecision(18, 2);

        builder.Property(x => x.StateId)
            .IsRequired();

        builder.Property(x => x.RowVersion)
            .IsRowVersion();

        builder.HasIndex(x =>
            new
            {
                x.OrgId,
                x.StateId,
                x.EndsUtc
            });

        builder.HasIndex(x =>
            new
            {
                x.OrgId,
                x.SellerUserId
            });

        builder.HasOne(x => x.Seller)
            .WithMany()
            .HasForeignKey(x => x.SellerUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x =>
            x.AvailabilityId != Availability.Deleted);
    }
}