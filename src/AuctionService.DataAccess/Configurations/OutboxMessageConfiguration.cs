using AuctionService.Domain.Common;
using AuctionService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuctionService.DataAccess.Configurations;

public class OutboxMessageConfiguration
    : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(
        EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("OutboxMessages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Type)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.PayloadJson)
            .HasColumnType("nvarchar(max)");

        builder.HasIndex(x =>
            x.ProcessedUtc);

        builder.HasIndex(x =>
            new
            {
                x.ProcessedUtc,
                x.CreatedUtc
            });

        builder.Property(x => x.RowVersion)
            .IsRowVersion();
    }
}