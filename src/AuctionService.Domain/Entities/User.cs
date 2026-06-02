using AuctionService.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuctionService.Domain.Entities
{
    public class User : BaseEntity
    {
        public Guid OrgId { get; set; }
        public string Email { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;

        #region Navigation Properties
        public UserRole Role { get; set; }
        public Organization Organization { get; set; } = default!;
        #endregion
    }
}
