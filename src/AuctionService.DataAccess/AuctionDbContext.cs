using AuctionService.DataAccess.Seeds;
using AuctionService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace AuctionService.DataAccess;

public class AuctionDbContext : DbContext
{
    public AuctionDbContext(
        DbContextOptions<AuctionDbContext> options)
        : base(options)
    {
    }

    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Auction> Auctions => Set<Auction>();
    public DbSet<Bid> Bids => Set<Bid>();
    public DbSet<AuctionAuditLog> AuctionAuditLogs => Set<AuctionAuditLog>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<AuctionStateTr> AuctionStateTranslations => Set<AuctionStateTr>();
    public DbSet<BidStateTr> BidStateTranslations => Set<BidStateTr>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AuctionDbContext).Assembly);

        SeedData.Seed(modelBuilder);
    }
}