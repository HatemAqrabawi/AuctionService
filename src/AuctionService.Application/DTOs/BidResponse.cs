namespace AuctionService.Application.DTOs;

public class BidResponse
{
    public Guid BidId { get; set; }
    public decimal Amount { get; set; }
    public string State { get; set; } = string.Empty;
    public DateTime PlacedUtc { get; set; }
}