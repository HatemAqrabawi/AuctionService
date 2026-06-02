using AuctionService.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuctionService.Domain.Entities
{
    public class Bid : BaseEntity
    {
        public Guid AuctionId { get; set; }
        public Guid BidderUserId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PlacedUtc { get; set; }
        public string IdempotencyKey { get; set; } = default!;
        public BidState StateId { get; set; }
        public string? RejectReason { get; set; }

        #region Navigation Properties
        public Auction Auction { get; set; } = default!;
        public User Bidder { get; set; } = default!;
        #endregion
    }
}
