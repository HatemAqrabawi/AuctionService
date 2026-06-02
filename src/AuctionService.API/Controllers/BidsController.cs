using AuctionService.Application.DTOs;
using AuctionService.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AuctionService.API.Controllers;

[ApiController]
[Route("auctions/{auctionId:guid}/bids")]
[Authorize]
[EnableRateLimiting("BidRateLimit")]
public class BidsController : ControllerBase
{
    private readonly IBidService _bidService;

    public BidsController(IBidService bidService)
    {
        _bidService = bidService;
    }

    [HttpPost]
    public async Task<IActionResult> PlaceBid(Guid auctionId, [FromBody] PlaceBidRequest request,
        CancellationToken cancellationToken)
    {
        if (!Request.Headers.TryGetValue("Idempotency-Key", out var idempotencyKey))
        {
            return BadRequest(new { message = "Idempotency-Key header is required" });
        }

        var result = await _bidService.PlaceBidAsync(
                auctionId,
                request,
                idempotencyKey!,
                cancellationToken);

        return Ok(result);
    }
}