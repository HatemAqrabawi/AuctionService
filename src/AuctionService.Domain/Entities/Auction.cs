using AuctionService.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AuctionService.Domain.Entities
{
    public class Auction : BaseEntity
    {
        public Guid OrgId { get; set; }
        public Guid SellerUserId { get; set; }
        public string ItemTitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal StartingPrice { get; set; }
        public decimal ReserveMinPrice { get; set; }
        public decimal MinIncrement { get; set; }
        public DateTime StartsUtc { get; set; }
        public DateTime EndsUtc { get; set; }
        public AuctionState StateId { get; set; }
        public Guid? CurrentHighBidId { get; set; }

        #region Navigation Properties
        public User Seller { get; set; } = null!;
        public ICollection<Bid> Bids { get; set; } = new List<Bid>();
        public ICollection<AuctionAuditLog> AuditLogs { get; set; } = new List<AuctionAuditLog>();
        #endregion
    }
}
