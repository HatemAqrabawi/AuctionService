using AuctionService.Domain.Common;
using AuctionService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuctionService.DataAccess.Configurations;

public class AuctionAuditLogConfiguration
    : IEntityTypeConfiguration<AuctionAuditLog>
{
    public void Configure(
        EntityTypeBuilder<AuctionAuditLog> builder)
    {
        builder.ToTable("AuctionAuditLogs");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Reason)
            .HasMaxLength(1000);

        builder.Property(x => x.MetadataJson)
            .HasColumnType("nvarchar(max)");

        builder.Property(x => x.RowVersion)
            .IsRowVersion();

        builder.HasIndex(x =>
            new
            {
                x.AuctionId,
                x.CreatedUtc
            });

        builder.HasQueryFilter(x =>
            x.AvailabilityId != Availability.Deleted);
    }
}