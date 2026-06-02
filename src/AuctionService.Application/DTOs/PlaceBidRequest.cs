using System.ComponentModel.DataAnnotations;

namespace AuctionService.Application.DTOs;

public class PlaceBidRequest
{
    [Range(1, double.MaxValue)]
    public decimal Amount { get; set; }
}