using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuctionService.Domain.Entities
{

    public class Organization : BaseEntity
    {
        public string Name { get; set; } = default!;
        public bool IsActive { get; set; }
    }
}
