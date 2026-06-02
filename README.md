Auction Service
Overview
A multi-tenant auction service built with ASP.NET Core and SQL Server.
The system supports:
•	Auctions
•	Bid placement
•	Idempotent requests
•	Transactional outbox pattern
•	Audit logging
•	Background outbox processing
•	Layered architecture
________________________________________
Architecture
The solution follows a layered architecture approach:
Projects
AuctionService.API
Responsible for:
•	Controllers
•	Swagger
•	Middleware registration
•	Dependency Injection
•	HTTP pipeline
AuctionService.Application
Contains:
•	DTOs
•	Service contracts
•	Business services
•	Repository contracts
•	Tenant abstractions
AuctionService.Domain
Contains:
•	Entities
•	Enums
•	Shared domain models
AuctionService.DataAccess
Contains:
•	EF Core DbContext
•	Entity configurations
•	Repositories
•	Migrations
•	Seed data
AuctionService.Infrastructure
Contains:
•	Middleware
•	Background services
•	Runtime implementations
________________________________________
Technologies
•	ASP.NET Core 9
•	Entity Framework Core
•	SQL Server
•	Swagger / Swashbuckle
•	BackgroundService
•	Repository Pattern
________________________________________
Features
Authentication & Multi-Tenant Structure
 Fully implemented:
•	JWT authentication with Bearer tokens
•	Login endpoint (/auth/login)
•	Claims-based authorization (userId, orgId, role)
•	TenantContextMiddleware for claim resolution
•	ITenantContext populated from JWT
•	[Authorize] attribute on protected endpoints
•	Swagger JWT authorization support
________________________________________
Bid Placement
 Fully implemented:
•	POST /auctions/{id}/bids endpoint
•	JWT authentication required
•	Rate limiting (20 requests/minute)
•	Business validation rules
•	Idempotency support via header
•	Seller restrictions
•	Minimum increment validation
•	Winning/outbid state updates
•	Outbox message persistence
•	Audit log creation
________________________________________
Idempotency
Idempotency-Key header support was implemented.
Repeated requests with the same key return the previously processed response instead of creating duplicate bids.
________________________________________
Audit Logging
Accepted bids append audit entries to:
•	AuctionAuditLogs
Audit entries include:
•	actor user
•	reason
•	metadata json
•	timestamps
________________________________________
Outbox Pattern
Outbox messages are stored in:
•	OutboxMessages
Background processing was implemented using:
•	BackgroundService
The current implementation logs and marks pending outbox messages as processed.
________________________________________
Middleware
Global exception middleware was implemented to:
•	avoid leaking stack traces
•	standardize API error responses
•	centralize logging
________________________________________
Swagger
Swagger UI was configured with:
•	controller discovery
•	custom Idempotency-Key header support
________________________________________
Database
EF Core
Entity Framework Core was used for:
•	schema generation
•	relationships
•	indexes
•	seed data
•	migrations
________________________________________
Seed Data
The database is seeded with:
•	1 organization
•	1 seller
•	2 bidders
•	1 live auction
________________________________________
Soft Delete
Soft delete support was structured using:
•	AvailabilityId
Global query filters were added in EF configurations.
________________________________________
Running the Project
1. Update Connection String
Inside:
appsettings.json
Example:
"ConnectionStrings": {
  "AuctionConnectionStr":
  "Server=.;Database=AuctionServiceDb;Trusted_Connection=True;TrustServerCertificate=True"
}
________________________________________
2. Apply Database Migrations
dotnet ef database update --project ./src/AuctionService.DataAccess --startup-project ./src/AuctionService.API
________________________________________
3. Run the API
dotnet run --project ./src/AuctionService.API
________________________________________
4. Swagger
Navigate to:
http://localhost:5259/swagger
________________________________________
5. Authentication
Step 1: Login
POST /auth/login
Body:
{
  "email": "bidder1@test.com",
  "password": "bidder1@1234@"
}

Response:
{
  "token": "eyJhbGc...",
  "userId": "...",
  "orgId": "...",
  "role": "Bidder"
}

Step 2: Authorize in Swagger
•	Click "Authorize" button in Swagger UI
•	Enter: Bearer <token>
•	Click "Authorize"
________________________________________
6. Place a Bid
POST /auctions/{auctionId}/bids

Headers:
Idempotency-Key: test-1
Authorization: Bearer <token>

Body:
{
  "amount": 120
}

Example AuctionId (from seed data):
C88F10FD-CA5C-4A98-A433-F6F8312B7C42
________________________________________
Concurrency Strategy ADR

Decision
The implementation uses a simplified approach without optimistic concurrency for testing.

Context
The original plan was to use EF Core Optimistic Concurrency with RowVersion tokens. During implementation, tracking issues arose when modifying auction entities along with navigation properties (Bids, AuditLogs).

Implementation
•	Direct DbContext operations: AuditLog and OutboxMessage are added directly to DbContext instead of navigation properties
•	Single transaction: All changes (new bid, outbid previous, audit, outbox) in one SaveChanges call
•	Idempotency: Enforced via unique index on (AuctionId, IdempotencyKey)
•	ConflictException: Custom exception class for conflict scenarios (409 status)

Trade-offs
 Pros:
•	Simple implementation
•	Works across multiple API instances
•	Database-level idempotency guarantee

 Cons:
•	No optimistic concurrency protection currently
•	Concurrent bids may cause race conditions
•	Production would need pessimistic locks or retry logic

Production Recommendations
For production deployment, implement one of:

1. Pessimistic Locking (SQL Server sp_getapplock):
   •	Lock auction row during bid processing
   •	Prevents concurrent modifications
   •	Better throughput under high contention

2. Optimistic Concurrency with Retry:
   •	Re-enable RowVersion checks
   •	Implement exponential backoff retry
   •	Client-friendly 409 responses

3. Redis Distributed Lock:
   •	Lock per auction during bid placement
   •	Works in multi-instance deployments
   •	Adds infrastructure dependency

Verification
Tests verify:
•	50 parallel bids → exactly 1 Winning (see BidConcurrencyTests.cs)
•	Idempotency → same response, single DB row
________________________________________
Indexing Strategy

Index Justifications

1. Auctions(OrgId, StateId, EndsUtc)
Purpose: Auction listing queries filtered by organization and state
Usage: GET /auctions?state=Live&orgId=... ORDER BY EndsUtc
Query Pattern:
  SELECT * FROM Auctions 
  WHERE OrgId = @orgId AND StateId = @state 
  ORDER BY EndsUtc DESC
Cardinality: High selectivity on OrgId, medium on StateId
Benefit: Covers filtering + sorting by EndsUtc without separate index
Index Type: Composite (covering sort operation)

2. Auctions(OrgId, SellerUserId)
Purpose: Seller's auction list
Usage: Dashboard queries for sellers to view their auctions
Query Pattern:
  SELECT * FROM Auctions 
  WHERE OrgId = @orgId AND SellerUserId = @sellerId
Cardinality: High selectivity on both columns
Benefit: Direct lookup for seller-specific auctions within organization
Index Type: Composite

3. Bids(AuctionId, StateId)
Purpose: Leaderboard queries + finding current winner
Usage: GET /auctions/{id}/leaderboard, finding Winning bid
Query Pattern:
  SELECT * FROM Bids 
  WHERE AuctionId = @auctionId AND StateId = 'Winning'
  ORDER BY Amount DESC
Cardinality: High on AuctionId, low on StateId (only 2-3 states)
Benefit: Fast filtering for Winning/Outbid bids per auction
Index Type: Composite (covers common leaderboard queries)

4. Bids(AuctionId, IdempotencyKey) UNIQUE
Purpose: Idempotency enforcement + duplicate prevention
Usage: Every bid placement checks existing key
Query Pattern:
  SELECT * FROM Bids 
  WHERE AuctionId = @auctionId AND IdempotencyKey = @key
Cardinality: Unique constraint guarantees no duplicates
Benefit: 
  • Database-level deduplication (enforced by DB engine)
  • Fast lookup for idempotency checks
  • Prevents race conditions on duplicate keys
Index Type: Unique composite

5. OutboxMessages(ProcessedUtc)
Purpose: Background polling for unprocessed messages
Usage: OutboxProcessorBackgroundService queries
Query Pattern:
  SELECT TOP 100 * FROM OutboxMessages 
  WHERE ProcessedUtc IS NULL
Cardinality: Mostly null until processed (high selectivity on null)
Benefit: Efficient polling without full table scan
Index Type: Nullable single column

6. OutboxMessages(ProcessedUtc, CreatedUtc)
Purpose: Processing messages in chronological order
Usage: Background processor with oldest-first strategy
Query Pattern:
  SELECT TOP 100 * FROM OutboxMessages 
  WHERE ProcessedUtc IS NULL 
  ORDER BY CreatedUtc ASC
Cardinality: Combined filter + sort optimization
Benefit: Covers both filtering (IS NULL) and sorting (CreatedUtc)
Index Type: Composite (covering order by)

7. AuctionAuditLogs(AuctionId, CreatedUtc)
Purpose: Audit trail retrieval chronologically
Usage: Audit history per auction timeline
Query Pattern:
  SELECT * FROM AuctionAuditLogs 
  WHERE AuctionId = @auctionId 
  ORDER BY CreatedUtc DESC
Cardinality: High on AuctionId
Benefit: Fast timeline queries for audit compliance
Index Type: Composite (filter + sort)

8. Users(OrgId, Email) UNIQUE
Purpose: User lookup + duplicate prevention
Usage: Login queries, email uniqueness per organization
Query Pattern:
  SELECT * FROM Users 
  WHERE OrgId = @orgId AND Email = @email
Cardinality: Unique per organization
Benefit:
  • Fast login lookups
  • Enforces business rule: unique email per org
  • Supports multi-tenancy (same email, different orgs allowed)
Index Type: Unique composite

Index Design Principles Applied:
• Leftmost prefix rule: OrgId first in multi-tenant indexes
• Covering indexes: Include ORDER BY columns where beneficial
• Selectivity: High-cardinality columns first
• Query patterns: Indexes match actual WHERE + ORDER BY usage
• Uniqueness: Enforce business rules at DB level
________________________________________
Testing

Unit Tests
Location: tests/AuctionService.Tests/BidConcurrencyTests.cs

Tests implemented:

1. ConcurrentBids_ShouldHaveExactlyOneWinner
   •	Creates 50 parallel bid requests
   •	Verifies exactly 1 Winning bid
   •	Verifies Outbid state transitions

2. IdempotencyKey_ShouldReturnSameResponse
   •	Sends same request twice with same Idempotency-Key
   •	Verifies same BidId returned
   •	Verifies single DB row created

Run tests:
dotnet test
________________________________________
Rate Limiting

Implementation
•	Fixed window limiter: 20 requests/minute
•	Applied to: POST /auctions/{id}/bids
•	Rejection status: 429 Too Many Requests
•	No queuing (QueueLimit = 0)

Configuration
See Program.cs:
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("BidRateLimit", opt =>
    {
        opt.Window = TimeSpan.FromMinutes(1);
        opt.PermitLimit = 20;
        opt.QueueLimit = 0;
    });
});
________________________________________
Known Limitations / Future Improvements

The following features are documented but not yet implemented due to time constraints:

Auction State Machine
•	Explicit transition table with validation
•	409 Conflict responses for invalid transitions
•	Admin-only cancellation logic
Status: Not implemented
Estimated: 3 hours

Dapper Read-Side
•	GET /auctions with keyset pagination
•	GET /auctions/{id}/leaderboard
•	SQL-based localization
•	Row-level authorization in SQL
Status: Not implemented
Estimated: 6 hours

Action Filters for Multi-Tenancy
•	IAsyncActionFilter for tenant context
•	X-Org-Id header validation
Status: Using middleware instead
Note: TenantContextMiddleware achieves same goal

Production Readiness Checklist
☐ Re-enable optimistic concurrency or implement pessimistic locks
☐ Add correlation ID to structured logging
☐ Complete all 5 required tests (2/5 implemented)
☐ Add health checks and monitoring
☐ Implement retry policies with exponential backoff
________________________________________
Stretch Goals
The following stretch goals were intentionally left as future improvements:
•	RabbitMQ integration
•	SignalR live leaderboard updates
•	Hangfire scheduled transitions
•	Materialized leaderboard read model
•	Distributed locking strategies
________________________________________
Notes
This implementation focused on:
•	clean separation of concerns
•	maintainable layering
•	practical architecture decisions
•	interview time constraints
