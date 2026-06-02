namespace AuctionService.Domain.Common;

    public enum Availability
    {
        Active = 1,
        Deleted = 2
    }

    public enum UserRole
    {
        Admin = 1,
        Seller = 2,
        Bidder = 3
    }

    public enum AuctionState
    {
        Draft = 1,
        Scheduled = 2,
        Live = 3,
        Closed = 4,
        Settled = 5,
        Cancelled = 6
    }

    public enum BidState
    {
        Accepted = 1,
        Rejected = 2,
        Outbid = 3,
        Winning = 4
    }