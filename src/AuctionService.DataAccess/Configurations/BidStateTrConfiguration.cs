using AuctionService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuctionService.DataAccess.Configurations;

public class BidStateTrConfiguration
    : IEntityTypeConfiguration<BidStateTr>
{
    public void Configure(
        EntityTypeBuilder<BidStateTr> builder)
    {
        builder.ToTable("BidStateTr");

        builder.HasKey(x =>
            new
            {
                x.StateId,
                x.Lang
            });

        builder.Property(x => x.Lang)
            .HasMaxLength(5);

        builder.Property(x => x.Name)
            .HasMaxLength(100)
            .IsRequired();
    }
}