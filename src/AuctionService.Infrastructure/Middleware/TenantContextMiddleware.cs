using AuctionService.Application.Interfaces;
using AuctionService.Domain.Common;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace AuctionService.Infrastructure;

public class TenantContextMiddleware
{
    private readonly RequestDelegate _next;

    public TenantContextMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var userIdClaim = context.User.FindFirst("userId");
            var orgIdClaim = context.User.FindFirst("orgId");
            var roleClaim = context.User.FindFirst(ClaimTypes.Role);

            if (userIdClaim != null && orgIdClaim != null && roleClaim != null)
            {
                ((TenantContext)tenantContext).UserId = Guid.Parse(userIdClaim.Value);
                ((TenantContext)tenantContext).OrgId = Guid.Parse(orgIdClaim.Value);
                ((TenantContext)tenantContext).Role = Enum.Parse<UserRole>(roleClaim.Value);
            }
        }

        await _next(context);
    }
}