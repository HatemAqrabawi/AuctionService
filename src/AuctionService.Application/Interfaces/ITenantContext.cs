using AuctionService.Domain.Common;

namespace AuctionService.Application.Interfaces;

public interface ITenantContext
{
    Guid UserId { get; }
    Guid OrgId { get; }
    UserRole Role { get; }
}