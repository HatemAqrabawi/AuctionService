using AuctionService.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuctionService.Domain.Entities
{
    public abstract class BaseEntity
    {
        public Guid Id { get; set; }
        public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
        public Availability AvailabilityId { get; set; } = Availability.Active;
        [Timestamp]
        public byte[] RowVersion { get; set; } = default!;
        public Guid? CreatedByUserId { get; set; }
        public DateTime? ModifiedUtc { get; set; }
        public Guid? ModifiedByUserId { get; set; }
    }
}
