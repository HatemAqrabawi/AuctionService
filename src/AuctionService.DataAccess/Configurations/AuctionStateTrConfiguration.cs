using AuctionService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuctionService.DataAccess.Configurations;

public class AuctionStateTrConfiguration
    : IEntityTypeConfiguration<AuctionStateTr>
{
    public void Configure(
        EntityTypeBuilder<AuctionStateTr> builder)
    {
        builder.ToTable("AuctionStateTr");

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