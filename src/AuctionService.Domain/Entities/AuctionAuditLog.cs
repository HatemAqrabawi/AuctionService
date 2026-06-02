using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuctionService.Domain.Entities
{
    public class AuctionAuditLog : BaseEntity
    {
        public Guid AuctionId { get; set; }
        public string Action { get; set; } = string.Empty;
        public int? BeforeStateId { get; set; }
        public int? AfterStateId { get; set; }
        public string? Reason { get; set; }
        public string MetadataJson { get; set; } = "{}";

        #region Navigation Properties
        public Auction Auction { get; set; } = null!;
        #endregion
    }
}
