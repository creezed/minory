using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OnlineElectronicsStore.Platform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Number = table.Column<string>(type: "TEXT", nullable: false),
                    CustomerId = table.Column<Guid>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderLines",
                columns: table => new
                {
                    OrderId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ProductId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "TEXT", nullable: false),
                    Currency = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderLines", x => new { x.OrderId, x.ProductId });
                    table.ForeignKey(
                        name: "FK_OrderLines_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderLines_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "CreatedAt", "CustomerId", "Number", "Status" },
                values: new object[,]
                {
                    { new Guid("40000000-0000-0000-0000-000000000001"), new DateTimeOffset(new DateTime(2026, 1, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000001"), "ЗК-001", 0 },
                    { new Guid("40000000-0000-0000-0000-000000000002"), new DateTimeOffset(new DateTime(2026, 1, 2, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000002"), "ЗК-002", 1 },
                    { new Guid("40000000-0000-0000-0000-000000000003"), new DateTimeOffset(new DateTime(2026, 1, 3, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000003"), "ЗК-003", 2 },
                    { new Guid("40000000-0000-0000-0000-000000000004"), new DateTimeOffset(new DateTime(2026, 1, 4, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000004"), "ЗК-004", 3 },
                    { new Guid("40000000-0000-0000-0000-000000000005"), new DateTimeOffset(new DateTime(2026, 1, 5, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000005"), "ЗК-005", 0 },
                    { new Guid("40000000-0000-0000-0000-000000000006"), new DateTimeOffset(new DateTime(2026, 1, 6, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000006"), "ЗК-006", 1 },
                    { new Guid("40000000-0000-0000-0000-000000000007"), new DateTimeOffset(new DateTime(2026, 1, 7, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000007"), "ЗК-007", 2 },
                    { new Guid("40000000-0000-0000-0000-000000000008"), new DateTimeOffset(new DateTime(2026, 1, 8, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000008"), "ЗК-008", 3 },
                    { new Guid("40000000-0000-0000-0000-000000000009"), new DateTimeOffset(new DateTime(2026, 1, 9, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000009"), "ЗК-009", 0 },
                    { new Guid("40000000-0000-0000-0000-000000000010"), new DateTimeOffset(new DateTime(2026, 1, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000010"), "ЗК-010", 1 },
                    { new Guid("40000000-0000-0000-0000-000000000011"), new DateTimeOffset(new DateTime(2026, 1, 11, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000011"), "ЗК-011", 2 },
                    { new Guid("40000000-0000-0000-0000-000000000012"), new DateTimeOffset(new DateTime(2026, 1, 12, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000012"), "ЗК-012", 3 },
                    { new Guid("40000000-0000-0000-0000-000000000013"), new DateTimeOffset(new DateTime(2026, 1, 13, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000013"), "ЗК-013", 0 },
                    { new Guid("40000000-0000-0000-0000-000000000014"), new DateTimeOffset(new DateTime(2026, 1, 14, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000014"), "ЗК-014", 1 },
                    { new Guid("40000000-0000-0000-0000-000000000015"), new DateTimeOffset(new DateTime(2026, 1, 15, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000015"), "ЗК-015", 2 },
                    { new Guid("40000000-0000-0000-0000-000000000016"), new DateTimeOffset(new DateTime(2026, 1, 16, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000016"), "ЗК-016", 3 },
                    { new Guid("40000000-0000-0000-0000-000000000017"), new DateTimeOffset(new DateTime(2026, 1, 17, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000017"), "ЗК-017", 0 },
                    { new Guid("40000000-0000-0000-0000-000000000018"), new DateTimeOffset(new DateTime(2026, 1, 18, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000018"), "ЗК-018", 1 },
                    { new Guid("40000000-0000-0000-0000-000000000019"), new DateTimeOffset(new DateTime(2026, 1, 19, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000019"), "ЗК-019", 2 },
                    { new Guid("40000000-0000-0000-0000-000000000020"), new DateTimeOffset(new DateTime(2026, 1, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000020"), "ЗК-020", 3 },
                    { new Guid("40000000-0000-0000-0000-000000000021"), new DateTimeOffset(new DateTime(2026, 1, 21, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000001"), "ЗК-021", 0 },
                    { new Guid("40000000-0000-0000-0000-000000000022"), new DateTimeOffset(new DateTime(2026, 1, 22, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000002"), "ЗК-022", 1 },
                    { new Guid("40000000-0000-0000-0000-000000000023"), new DateTimeOffset(new DateTime(2026, 1, 23, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000003"), "ЗК-023", 2 },
                    { new Guid("40000000-0000-0000-0000-000000000024"), new DateTimeOffset(new DateTime(2026, 1, 24, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000004"), "ЗК-024", 3 },
                    { new Guid("40000000-0000-0000-0000-000000000025"), new DateTimeOffset(new DateTime(2026, 1, 25, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000005"), "ЗК-025", 0 },
                    { new Guid("40000000-0000-0000-0000-000000000026"), new DateTimeOffset(new DateTime(2026, 1, 26, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000006"), "ЗК-026", 1 },
                    { new Guid("40000000-0000-0000-0000-000000000027"), new DateTimeOffset(new DateTime(2026, 1, 27, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000007"), "ЗК-027", 2 },
                    { new Guid("40000000-0000-0000-0000-000000000028"), new DateTimeOffset(new DateTime(2026, 1, 28, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000008"), "ЗК-028", 3 },
                    { new Guid("40000000-0000-0000-0000-000000000029"), new DateTimeOffset(new DateTime(2026, 1, 29, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000009"), "ЗК-029", 0 },
                    { new Guid("40000000-0000-0000-0000-000000000030"), new DateTimeOffset(new DateTime(2026, 1, 30, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("10000000-0000-0000-0000-000000000010"), "ЗК-030", 1 }
                });

            migrationBuilder.InsertData(
                table: "OrderLines",
                columns: new[] { "OrderId", "ProductId", "Currency", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { new Guid("40000000-0000-0000-0000-000000000001"), new Guid("30000000-0000-0000-0000-000000000001"), 0, 2, 4470m },
                    { new Guid("40000000-0000-0000-0000-000000000001"), new Guid("30000000-0000-0000-0000-000000000031"), 0, 1, 2450m },
                    { new Guid("40000000-0000-0000-0000-000000000002"), new Guid("30000000-0000-0000-0000-000000000002"), 0, 1, 4950m },
                    { new Guid("40000000-0000-0000-0000-000000000002"), new Guid("30000000-0000-0000-0000-000000000032"), 0, 1, 2600m },
                    { new Guid("40000000-0000-0000-0000-000000000003"), new Guid("30000000-0000-0000-0000-000000000003"), 0, 2, 5430m },
                    { new Guid("40000000-0000-0000-0000-000000000003"), new Guid("30000000-0000-0000-0000-000000000033"), 0, 1, 2750m },
                    { new Guid("40000000-0000-0000-0000-000000000004"), new Guid("30000000-0000-0000-0000-000000000004"), 0, 1, 5910m },
                    { new Guid("40000000-0000-0000-0000-000000000004"), new Guid("30000000-0000-0000-0000-000000000034"), 0, 1, 2900m },
                    { new Guid("40000000-0000-0000-0000-000000000005"), new Guid("30000000-0000-0000-0000-000000000005"), 0, 2, 6390m },
                    { new Guid("40000000-0000-0000-0000-000000000005"), new Guid("30000000-0000-0000-0000-000000000035"), 0, 1, 3050m },
                    { new Guid("40000000-0000-0000-0000-000000000006"), new Guid("30000000-0000-0000-0000-000000000006"), 0, 1, 6870m },
                    { new Guid("40000000-0000-0000-0000-000000000006"), new Guid("30000000-0000-0000-0000-000000000036"), 0, 1, 3200m },
                    { new Guid("40000000-0000-0000-0000-000000000007"), new Guid("30000000-0000-0000-0000-000000000007"), 0, 2, 7350m },
                    { new Guid("40000000-0000-0000-0000-000000000007"), new Guid("30000000-0000-0000-0000-000000000037"), 0, 1, 3350m },
                    { new Guid("40000000-0000-0000-0000-000000000008"), new Guid("30000000-0000-0000-0000-000000000008"), 0, 1, 7830m },
                    { new Guid("40000000-0000-0000-0000-000000000008"), new Guid("30000000-0000-0000-0000-000000000038"), 0, 1, 3500m },
                    { new Guid("40000000-0000-0000-0000-000000000009"), new Guid("30000000-0000-0000-0000-000000000009"), 0, 2, 8310m },
                    { new Guid("40000000-0000-0000-0000-000000000009"), new Guid("30000000-0000-0000-0000-000000000039"), 0, 1, 3650m },
                    { new Guid("40000000-0000-0000-0000-000000000010"), new Guid("30000000-0000-0000-0000-000000000010"), 0, 1, 8790m },
                    { new Guid("40000000-0000-0000-0000-000000000010"), new Guid("30000000-0000-0000-0000-000000000040"), 0, 1, 3800m },
                    { new Guid("40000000-0000-0000-0000-000000000011"), new Guid("30000000-0000-0000-0000-000000000011"), 0, 2, 9270m },
                    { new Guid("40000000-0000-0000-0000-000000000011"), new Guid("30000000-0000-0000-0000-000000000041"), 0, 1, 3950m },
                    { new Guid("40000000-0000-0000-0000-000000000012"), new Guid("30000000-0000-0000-0000-000000000012"), 0, 1, 9750m },
                    { new Guid("40000000-0000-0000-0000-000000000012"), new Guid("30000000-0000-0000-0000-000000000042"), 0, 1, 4100m },
                    { new Guid("40000000-0000-0000-0000-000000000013"), new Guid("30000000-0000-0000-0000-000000000013"), 0, 2, 10230m },
                    { new Guid("40000000-0000-0000-0000-000000000013"), new Guid("30000000-0000-0000-0000-000000000043"), 0, 1, 4250m },
                    { new Guid("40000000-0000-0000-0000-000000000014"), new Guid("30000000-0000-0000-0000-000000000014"), 0, 1, 10710m },
                    { new Guid("40000000-0000-0000-0000-000000000014"), new Guid("30000000-0000-0000-0000-000000000044"), 0, 1, 4400m },
                    { new Guid("40000000-0000-0000-0000-000000000015"), new Guid("30000000-0000-0000-0000-000000000015"), 0, 2, 11190m },
                    { new Guid("40000000-0000-0000-0000-000000000015"), new Guid("30000000-0000-0000-0000-000000000045"), 0, 1, 4550m },
                    { new Guid("40000000-0000-0000-0000-000000000016"), new Guid("30000000-0000-0000-0000-000000000016"), 0, 1, 11670m },
                    { new Guid("40000000-0000-0000-0000-000000000016"), new Guid("30000000-0000-0000-0000-000000000046"), 0, 1, 4700m },
                    { new Guid("40000000-0000-0000-0000-000000000017"), new Guid("30000000-0000-0000-0000-000000000017"), 0, 2, 12150m },
                    { new Guid("40000000-0000-0000-0000-000000000017"), new Guid("30000000-0000-0000-0000-000000000047"), 0, 1, 4850m },
                    { new Guid("40000000-0000-0000-0000-000000000018"), new Guid("30000000-0000-0000-0000-000000000018"), 0, 1, 12630m },
                    { new Guid("40000000-0000-0000-0000-000000000018"), new Guid("30000000-0000-0000-0000-000000000048"), 0, 1, 5000m },
                    { new Guid("40000000-0000-0000-0000-000000000019"), new Guid("30000000-0000-0000-0000-000000000019"), 0, 2, 13110m },
                    { new Guid("40000000-0000-0000-0000-000000000019"), new Guid("30000000-0000-0000-0000-000000000049"), 0, 1, 5150m },
                    { new Guid("40000000-0000-0000-0000-000000000020"), new Guid("30000000-0000-0000-0000-000000000020"), 0, 1, 13590m },
                    { new Guid("40000000-0000-0000-0000-000000000020"), new Guid("30000000-0000-0000-0000-000000000050"), 0, 1, 5300m },
                    { new Guid("40000000-0000-0000-0000-000000000021"), new Guid("30000000-0000-0000-0000-000000000021"), 0, 2, 14070m },
                    { new Guid("40000000-0000-0000-0000-000000000021"), new Guid("30000000-0000-0000-0000-000000000051"), 0, 1, 5450m },
                    { new Guid("40000000-0000-0000-0000-000000000022"), new Guid("30000000-0000-0000-0000-000000000022"), 0, 1, 14550m },
                    { new Guid("40000000-0000-0000-0000-000000000022"), new Guid("30000000-0000-0000-0000-000000000052"), 0, 1, 5600m },
                    { new Guid("40000000-0000-0000-0000-000000000023"), new Guid("30000000-0000-0000-0000-000000000023"), 0, 2, 15030m },
                    { new Guid("40000000-0000-0000-0000-000000000023"), new Guid("30000000-0000-0000-0000-000000000053"), 0, 1, 5750m },
                    { new Guid("40000000-0000-0000-0000-000000000024"), new Guid("30000000-0000-0000-0000-000000000024"), 0, 1, 15510m },
                    { new Guid("40000000-0000-0000-0000-000000000024"), new Guid("30000000-0000-0000-0000-000000000054"), 0, 1, 5900m },
                    { new Guid("40000000-0000-0000-0000-000000000025"), new Guid("30000000-0000-0000-0000-000000000025"), 0, 2, 15990m },
                    { new Guid("40000000-0000-0000-0000-000000000025"), new Guid("30000000-0000-0000-0000-000000000055"), 0, 1, 6050m },
                    { new Guid("40000000-0000-0000-0000-000000000026"), new Guid("30000000-0000-0000-0000-000000000026"), 0, 1, 16470m },
                    { new Guid("40000000-0000-0000-0000-000000000026"), new Guid("30000000-0000-0000-0000-000000000056"), 0, 1, 6200m },
                    { new Guid("40000000-0000-0000-0000-000000000027"), new Guid("30000000-0000-0000-0000-000000000027"), 0, 2, 16950m },
                    { new Guid("40000000-0000-0000-0000-000000000027"), new Guid("30000000-0000-0000-0000-000000000057"), 0, 1, 6350m },
                    { new Guid("40000000-0000-0000-0000-000000000028"), new Guid("30000000-0000-0000-0000-000000000028"), 0, 1, 17430m },
                    { new Guid("40000000-0000-0000-0000-000000000028"), new Guid("30000000-0000-0000-0000-000000000058"), 0, 1, 6500m },
                    { new Guid("40000000-0000-0000-0000-000000000029"), new Guid("30000000-0000-0000-0000-000000000029"), 0, 2, 17910m },
                    { new Guid("40000000-0000-0000-0000-000000000029"), new Guid("30000000-0000-0000-0000-000000000059"), 0, 1, 6650m },
                    { new Guid("40000000-0000-0000-0000-000000000030"), new Guid("30000000-0000-0000-0000-000000000030"), 0, 1, 18390m },
                    { new Guid("40000000-0000-0000-0000-000000000030"), new Guid("30000000-0000-0000-0000-000000000060"), 0, 1, 6800m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderLines_ProductId",
                table: "OrderLines",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_Number",
                table: "Orders",
                column: "Number",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderLines");

            migrationBuilder.DropTable(
                name: "Orders");
        }
    }
}
