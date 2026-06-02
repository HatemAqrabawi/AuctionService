using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuctionService.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class StableSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Auctions",
                keyColumn: "Id",
                keyValue: new Guid("c88f10fd-ca5c-4a98-a433-f6f8312b7c42"),
                columns: new[] { "CreatedUtc", "EndsUtc", "StartsUtc" },
                values: new object[] { new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 2, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 1, 10, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Organizations",
                keyColumn: "Id",
                keyValue: new Guid("0be226c5-fd91-48c1-9e3d-fc3f25235ed6"),
                column: "CreatedUtc",
                value: new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bac06fcf-8f47-4c6d-85b8-360604c29557"),
                column: "CreatedUtc",
                value: new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("d3d6e3f3-a8a5-4f70-a682-352ff0c89b69"),
                column: "CreatedUtc",
                value: new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("e885cd8c-7276-4870-a89a-57d82b19b3c1"),
                column: "CreatedUtc",
                value: new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Auctions",
                keyColumn: "Id",
                keyValue: new Guid("c88f10fd-ca5c-4a98-a433-f6f8312b7c42"),
                columns: new[] { "CreatedUtc", "EndsUtc", "StartsUtc" },
                values: new object[] { new DateTime(2026, 6, 1, 16, 55, 45, 66, DateTimeKind.Utc).AddTicks(5995), new DateTime(2026, 6, 1, 17, 55, 45, 66, DateTimeKind.Utc).AddTicks(5785), new DateTime(2026, 6, 1, 16, 45, 45, 66, DateTimeKind.Utc).AddTicks(5653) });

            migrationBuilder.UpdateData(
                table: "Organizations",
                keyColumn: "Id",
                keyValue: new Guid("0be226c5-fd91-48c1-9e3d-fc3f25235ed6"),
                column: "CreatedUtc",
                value: new DateTime(2026, 6, 1, 16, 55, 45, 65, DateTimeKind.Utc).AddTicks(9545));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bac06fcf-8f47-4c6d-85b8-360604c29557"),
                column: "CreatedUtc",
                value: new DateTime(2026, 6, 1, 16, 55, 45, 66, DateTimeKind.Utc).AddTicks(3982));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("d3d6e3f3-a8a5-4f70-a682-352ff0c89b69"),
                column: "CreatedUtc",
                value: new DateTime(2026, 6, 1, 16, 55, 45, 66, DateTimeKind.Utc).AddTicks(3977));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("e885cd8c-7276-4870-a89a-57d82b19b3c1"),
                column: "CreatedUtc",
                value: new DateTime(2026, 6, 1, 16, 55, 45, 66, DateTimeKind.Utc).AddTicks(3980));
        }
    }
}
