using AuctionService.Domain.Common;
using AuctionService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuctionService.DataAccess.Configurations;

public class UserConfiguration
    : IEntityTypeConfiguration<User>
{
    public void Configure(
        EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.Organization)
          .WithMany()
          .HasForeignKey(x => x.OrgId)
          .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.Email)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.PasswordHash)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.Role)
            .IsRequired();

        builder.Property(x => x.RowVersion)
            .IsRowVersion();

        builder.HasIndex(x =>
            new { x.OrgId, x.Email })
            .IsUnique();

        builder.HasQueryFilter(x =>
            x.AvailabilityId != Availability.Deleted);
    }
}