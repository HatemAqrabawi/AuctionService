using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AuctionService.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuctionStateTr",
                columns: table => new
                {
                    StateId = table.Column<int>(type: "int", nullable: false),
                    Lang = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuctionStateTr", x => new { x.StateId, x.Lang });
                });

            migrationBuilder.CreateTable(
                name: "BidStateTr",
                columns: table => new
                {
                    StateId = table.Column<int>(type: "int", nullable: false),
                    Lang = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BidStateTr", x => new { x.StateId, x.Lang });
                });

            migrationBuilder.CreateTable(
                name: "Organizations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AvailabilityId = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organizations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OutboxMessages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PayloadJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProcessedUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Attempts = table.Column<int>(type: "int", nullable: false),
                    Error = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AvailabilityId = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutboxMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrgId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AvailabilityId = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Organizations_OrgId",
                        column: x => x.OrgId,
                        principalTable: "Organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Auctions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrgId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SellerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ItemTitle = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    StartingPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ReserveMinPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MinIncrement = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    StartsUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndsUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StateId = table.Column<int>(type: "int", nullable: false),
                    CurrentHighBidId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AvailabilityId = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Auctions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Auctions_Users_SellerUserId",
                        column: x => x.SellerUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AuctionAuditLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AuctionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BeforeStateId = table.Column<int>(type: "int", nullable: true),
                    AfterStateId = table.Column<int>(type: "int", nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    MetadataJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AvailabilityId = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuctionAuditLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuctionAuditLogs_Auctions_AuctionId",
                        column: x => x.AuctionId,
                        principalTable: "Auctions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Bids",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AuctionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BidderUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PlacedUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdempotencyKey = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    StateId = table.Column<int>(type: "int", nullable: false),
                    RejectReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AvailabilityId = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bids", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bids_Auctions_AuctionId",
                        column: x => x.AuctionId,
                        principalTable: "Auctions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bids_Users_BidderUserId",
                        column: x => x.BidderUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "AuctionStateTr",
                columns: new[] { "Lang", "StateId", "Name" },
                values: new object[,]
                {
                    { "ar", 1, "مسودة" },
                    { "en", 1, "Draft" },
                    { "ar", 2, "مجدول" },
                    { "en", 2, "Scheduled" },
                    { "ar", 3, "مباشر" },
                    { "en", 3, "Live" },
                    { "ar", 4, "مغلق" },
                    { "en", 4, "Closed" },
                    { "ar", 5, "مستقر" },
                    { "en", 5, "Settled" },
                    { "ar", 6, "ملغي" },
                    { "en", 6, "Cancelled" }
                });

            migrationBuilder.InsertData(
                table: "BidStateTr",
                columns: new[] { "Lang", "StateId", "Name" },
                values: new object[,]
                {
                    { "ar", 1, "مقبول" },
                    { "en", 1, "Accepted" },
                    { "ar", 2, "مرفوض" },
                    { "en", 2, "Rejected" },
                    { "ar", 3, "متجاوز" },
                    { "en", 3, "Outbid" },
                    { "ar", 4, "فائز" },
                    { "en", 4, "Winning" }
                });

            migrationBuilder.InsertData(
                table: "Organizations",
                columns: new[] { "Id", "AvailabilityId", "CreatedByUserId", "CreatedUtc", "IsActive", "ModifiedByUserId", "ModifiedUtc", "Name" },
                values: new object[] { new Guid("0be226c5-fd91-48c1-9e3d-fc3f25235ed6"), 1, null, new DateTime(2026, 6, 1, 16, 55, 45, 65, DateTimeKind.Utc).AddTicks(9545), true, null, null, "Demo Organization" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AvailabilityId", "CreatedByUserId", "CreatedUtc", "Email", "ModifiedByUserId", "ModifiedUtc", "OrgId", "PasswordHash", "Role" },
                values: new object[,]
                {
                    { new Guid("bac06fcf-8f47-4c6d-85b8-360604c29557"), 1, null, new DateTime(2026, 6, 1, 16, 55, 45, 66, DateTimeKind.Utc).AddTicks(3982), "bidder2@test.com", null, null, new Guid("0be226c5-fd91-48c1-9e3d-fc3f25235ed6"), "bidder2@1234@", 3 },
                    { new Guid("d3d6e3f3-a8a5-4f70-a682-352ff0c89b69"), 1, null, new DateTime(2026, 6, 1, 16, 55, 45, 66, DateTimeKind.Utc).AddTicks(3977), "seller@test.com", null, null, new Guid("0be226c5-fd91-48c1-9e3d-fc3f25235ed6"), "seller@1234@", 2 },
                    { new Guid("e885cd8c-7276-4870-a89a-57d82b19b3c1"), 1, null, new DateTime(2026, 6, 1, 16, 55, 45, 66, DateTimeKind.Utc).AddTicks(3980), "bidder1@test.com", null, null, new Guid("0be226c5-fd91-48c1-9e3d-fc3f25235ed6"), "bidder1@1234@", 3 }
                });

            migrationBuilder.InsertData(
                table: "Auctions",
                columns: new[] { "Id", "AvailabilityId", "CreatedByUserId", "CreatedUtc", "CurrentHighBidId", "Description", "EndsUtc", "ItemTitle", "MinIncrement", "ModifiedByUserId", "ModifiedUtc", "OrgId", "ReserveMinPrice", "SellerUserId", "StartingPrice", "StartsUtc", "StateId" },
                values: new object[] { new Guid("c88f10fd-ca5c-4a98-a433-f6f8312b7c42"), 1, null, new DateTime(2026, 6, 1, 16, 55, 45, 66, DateTimeKind.Utc).AddTicks(5995), null, "Demo auction", new DateTime(2026, 6, 1, 17, 55, 45, 66, DateTimeKind.Utc).AddTicks(5785), "iPhone 15 Pro", 10m, null, null, new Guid("0be226c5-fd91-48c1-9e3d-fc3f25235ed6"), 150m, new Guid("d3d6e3f3-a8a5-4f70-a682-352ff0c89b69"), 100m, new DateTime(2026, 6, 1, 16, 45, 45, 66, DateTimeKind.Utc).AddTicks(5653), 3 });

            migrationBuilder.CreateIndex(
                name: "IX_AuctionAuditLogs_AuctionId_CreatedUtc",
                table: "AuctionAuditLogs",
                columns: new[] { "AuctionId", "CreatedUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Auctions_OrgId_SellerUserId",
                table: "Auctions",
                columns: new[] { "OrgId", "SellerUserId" });

            migrationBuilder.CreateIndex(
                name: "IX_Auctions_OrgId_StateId_EndsUtc",
                table: "Auctions",
                columns: new[] { "OrgId", "StateId", "EndsUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Auctions_SellerUserId",
                table: "Auctions",
                column: "SellerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Bids_AuctionId_IdempotencyKey",
                table: "Bids",
                columns: new[] { "AuctionId", "IdempotencyKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bids_AuctionId_StateId",
                table: "Bids",
                columns: new[] { "AuctionId", "StateId" });

            migrationBuilder.CreateIndex(
                name: "IX_Bids_BidderUserId",
                table: "Bids",
                column: "BidderUserId");

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessages_ProcessedUtc",
                table: "OutboxMessages",
                column: "ProcessedUtc");

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessages_ProcessedUtc_CreatedUtc",
                table: "OutboxMessages",
                columns: new[] { "ProcessedUtc", "CreatedUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Users_OrgId_Email",
                table: "Users",
                columns: new[] { "OrgId", "Email" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuctionAuditLogs");

            migrationBuilder.DropTable(
                name: "AuctionStateTr");

            migrationBuilder.DropTable(
                name: "Bids");

            migrationBuilder.DropTable(
                name: "BidStateTr");

            migrationBuilder.DropTable(
                name: "OutboxMessages");

            migrationBuilder.DropTable(
                name: "Auctions");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Organizations");
        }
    }
}
