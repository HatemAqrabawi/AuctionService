using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuctionService.Domain.Entities
{
    public class AuctionStateTr
    {
        public int StateId { get; set; }  
        public string Lang { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}
