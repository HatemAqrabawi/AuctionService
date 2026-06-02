using AuctionService.Application.Interfaces;
using AuctionService.Domain.Common;

namespace AuctionService.Infrastructure;

public class TenantContext : ITenantContext
{
    // These static values for testing purposes
    //public Guid UserId { get; set; } = Guid.Parse("E885CD8C-7276-4870-A89A-57D82B19B3C1"); // bidder1
    //public Guid OrgId { get; set; } = Guid.Parse("0BE226C5-FD91-48C1-9E3D-FC3F25235ED6");
    //public UserRole Role { get; set; } = UserRole.Bidder;

    public Guid UserId { get; set; }
    public Guid OrgId { get; set; }
    public UserRole Role { get; set; }

}