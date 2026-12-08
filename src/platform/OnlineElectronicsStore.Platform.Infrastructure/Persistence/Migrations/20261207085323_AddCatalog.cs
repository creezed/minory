using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OnlineElectronicsStore.Platform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    NormalizedName = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Sku = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Brand = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    CategoryId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    Currency = table.Column<int>(type: "INTEGER", nullable: false),
                    Rating = table.Column<double>(type: "REAL", nullable: false),
                    Stock = table.Column<int>(type: "INTEGER", nullable: false),
                    Released = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    ImagePath = table.Column<string>(type: "TEXT", nullable: true),
                    SourceUrl = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { new Guid("20000000-0000-0000-0000-000000000001"), "Ноутбуки", "НОУТБУКИ" },
                    { new Guid("20000000-0000-0000-0000-000000000002"), "Смартфоны", "СМАРТФОНЫ" },
                    { new Guid("20000000-0000-0000-0000-000000000003"), "Мониторы", "МОНИТОРЫ" },
                    { new Guid("20000000-0000-0000-0000-000000000004"), "Наушники", "НАУШНИКИ" },
                    { new Guid("20000000-0000-0000-0000-000000000005"), "Камеры", "КАМЕРЫ" },
                    { new Guid("20000000-0000-0000-0000-000000000006"), "Планшеты", "ПЛАНШЕТЫ" },
                    { new Guid("20000000-0000-0000-0000-000000000007"), "Клавиатуры", "КЛАВИАТУРЫ" },
                    { new Guid("20000000-0000-0000-0000-000000000008"), "Роутеры", "РОУТЕРЫ" },
                    { new Guid("20000000-0000-0000-0000-000000000009"), "Накопители", "НАКОПИТЕЛИ" },
                    { new Guid("20000000-0000-0000-0000-000000000010"), "Колонки", "КОЛОНКИ" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Brand", "CategoryId", "Currency", "Description", "ImagePath", "Name", "Price", "Rating", "Released", "Sku", "SourceUrl", "Stock", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("30000000-0000-0000-0000-000000000001"), "Aster", new Guid("20000000-0000-0000-0000-000000000001"), 0, "Учебная модель. Категория «Ноутбуки», серия Book.", "catalog-01.png", "Aster Book 01", 42890.00m, 3.8999999999999999, new DateOnly(2024, 1, 3), "DEMO-001", null, 7, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000002"), "Nord", new Guid("20000000-0000-0000-0000-000000000001"), 0, "Учебная модель. Категория «Ноутбуки», серия Book.", "catalog-01.png", "Nord Book 02", 46106.75m, 4.0, new DateOnly(2025, 1, 4), "DEMO-002", null, 14, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000003"), "Vector", new Guid("20000000-0000-0000-0000-000000000001"), 0, "Учебная модель. Категория «Ноутбуки», серия Book.", "catalog-01.png", "Vector Book 03", 49323.50m, 4.0999999999999996, new DateOnly(2024, 1, 5), "DEMO-003", null, 21, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000004"), "Orion", new Guid("20000000-0000-0000-0000-000000000001"), 0, "Учебная модель. Категория «Ноутбуки», серия Book.", "catalog-01.png", "Orion Book 04", 52540.25m, 4.2000000000000002, new DateOnly(2025, 1, 6), "DEMO-004", null, 28, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000005"), "Lumen", new Guid("20000000-0000-0000-0000-000000000001"), 0, "Учебная модель. Категория «Ноутбуки», серия Book.", "catalog-01.png", "Lumen Book 05", 55757.00m, 4.2999999999999998, new DateOnly(2024, 1, 7), "DEMO-005", null, 0, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000006"), "Vega", new Guid("20000000-0000-0000-0000-000000000001"), 0, "Учебная модель. Категория «Ноутбуки», серия Book.", "catalog-01.png", "Vega Book 06", 58973.75m, 4.4000000000000004, new DateOnly(2025, 1, 8), "DEMO-006", null, 7, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000007"), "Aster", new Guid("20000000-0000-0000-0000-000000000002"), 0, "Учебная модель. Категория «Смартфоны», серия Phone.", "catalog-02.png", "Aster Phone 01", 23700.00m, 4.5, new DateOnly(2024, 2, 3), "DEMO-007", null, 14, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000008"), "Nord", new Guid("20000000-0000-0000-0000-000000000002"), 0, "Учебная модель. Категория «Смартфоны», серия Phone.", "catalog-02.png", "Nord Phone 02", 25477.50m, 4.5999999999999996, new DateOnly(2025, 2, 4), "DEMO-008", null, 21, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000009"), "Vector", new Guid("20000000-0000-0000-0000-000000000002"), 0, "Учебная модель. Категория «Смартфоны», серия Phone.", "catalog-02.png", "Vector Phone 03", 27255.00m, 4.7000000000000002, new DateOnly(2024, 2, 5), "DEMO-009", null, 28, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000010"), "Orion", new Guid("20000000-0000-0000-0000-000000000002"), 0, "Учебная модель. Категория «Смартфоны», серия Phone.", "catalog-02.png", "Orion Phone 04", 29032.50m, 4.7999999999999998, new DateOnly(2025, 2, 6), "DEMO-010", null, 0, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000011"), "Lumen", new Guid("20000000-0000-0000-0000-000000000002"), 0, "Учебная модель. Категория «Смартфоны», серия Phone.", "catalog-02.png", "Lumen Phone 05", 30810.00m, 4.9000000000000004, new DateOnly(2024, 2, 7), "DEMO-011", null, 7, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000012"), "Vega", new Guid("20000000-0000-0000-0000-000000000002"), 0, "Учебная модель. Категория «Смартфоны», серия Phone.", "catalog-02.png", "Vega Phone 06", 32587.50m, 5.0, new DateOnly(2025, 2, 8), "DEMO-012", null, 14, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000013"), "Aster", new Guid("20000000-0000-0000-0000-000000000003"), 0, "Учебная модель. Категория «Мониторы», серия View.", "catalog-03.png", "Aster View 01", 15290.00m, 3.7999999999999998, new DateOnly(2024, 3, 3), "DEMO-013", null, 21, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000014"), "Nord", new Guid("20000000-0000-0000-0000-000000000003"), 0, "Учебная модель. Категория «Мониторы», серия View.", "catalog-03.png", "Nord View 02", 16436.75m, 3.8999999999999999, new DateOnly(2025, 3, 4), "DEMO-014", null, 28, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000015"), "Vector", new Guid("20000000-0000-0000-0000-000000000003"), 0, "Учебная модель. Категория «Мониторы», серия View.", "catalog-03.png", "Vector View 03", 17583.50m, 4.0, new DateOnly(2024, 3, 5), "DEMO-015", null, 0, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000016"), "Orion", new Guid("20000000-0000-0000-0000-000000000003"), 0, "Учебная модель. Категория «Мониторы», серия View.", "catalog-03.png", "Orion View 04", 18730.25m, 4.0999999999999996, new DateOnly(2025, 3, 6), "DEMO-016", null, 7, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000017"), "Lumen", new Guid("20000000-0000-0000-0000-000000000003"), 0, "Учебная модель. Категория «Мониторы», серия View.", "catalog-03.png", "Lumen View 05", 19877.00m, 4.2000000000000002, new DateOnly(2024, 3, 7), "DEMO-017", null, 14, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000018"), "Vega", new Guid("20000000-0000-0000-0000-000000000003"), 0, "Учебная модель. Категория «Мониторы», серия View.", "catalog-03.png", "Vega View 06", 21023.75m, 4.2999999999999998, new DateOnly(2025, 3, 8), "DEMO-018", null, 21, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000019"), "Aster", new Guid("20000000-0000-0000-0000-000000000004"), 0, "Учебная модель. Категория «Наушники», серия Sound.", "catalog-04.png", "Aster Sound 01", 3290.00m, 4.4000000000000004, new DateOnly(2024, 4, 3), "DEMO-019", null, 28, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000020"), "Nord", new Guid("20000000-0000-0000-0000-000000000004"), 0, "Учебная модель. Категория «Наушники», серия Sound.", "catalog-04.png", "Nord Sound 02", 3536.75m, 4.5, new DateOnly(2025, 4, 4), "DEMO-020", null, 0, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000021"), "Vector", new Guid("20000000-0000-0000-0000-000000000004"), 0, "Учебная модель. Категория «Наушники», серия Sound.", "catalog-04.png", "Vector Sound 03", 3783.50m, 4.5999999999999996, new DateOnly(2024, 4, 5), "DEMO-021", null, 7, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000022"), "Orion", new Guid("20000000-0000-0000-0000-000000000004"), 0, "Учебная модель. Категория «Наушники», серия Sound.", "catalog-04.png", "Orion Sound 04", 4030.25m, 4.7000000000000002, new DateOnly(2025, 4, 6), "DEMO-022", null, 14, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000023"), "Lumen", new Guid("20000000-0000-0000-0000-000000000004"), 0, "Учебная модель. Категория «Наушники», серия Sound.", "catalog-04.png", "Lumen Sound 05", 4277.00m, 4.7999999999999998, new DateOnly(2024, 4, 7), "DEMO-023", null, 21, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000024"), "Vega", new Guid("20000000-0000-0000-0000-000000000004"), 0, "Учебная модель. Категория «Наушники», серия Sound.", "catalog-04.png", "Vega Sound 06", 4523.75m, 4.9000000000000004, new DateOnly(2025, 4, 8), "DEMO-024", null, 28, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000025"), "Aster", new Guid("20000000-0000-0000-0000-000000000005"), 0, "Учебная модель. Категория «Камеры», серия Frame.", "catalog-05.png", "Aster Frame 01", 24990.00m, 5.0, new DateOnly(2024, 5, 3), "DEMO-025", null, 0, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000026"), "Nord", new Guid("20000000-0000-0000-0000-000000000005"), 0, "Учебная модель. Категория «Камеры», серия Frame.", "catalog-05.png", "Nord Frame 02", 26864.25m, 3.7999999999999998, new DateOnly(2025, 5, 4), "DEMO-026", null, 7, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000027"), "Vector", new Guid("20000000-0000-0000-0000-000000000005"), 0, "Учебная модель. Категория «Камеры», серия Frame.", "catalog-05.png", "Vector Frame 03", 28738.50m, 3.8999999999999999, new DateOnly(2024, 5, 5), "DEMO-027", null, 14, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000028"), "Orion", new Guid("20000000-0000-0000-0000-000000000005"), 0, "Учебная модель. Категория «Камеры», серия Frame.", "catalog-05.png", "Orion Frame 04", 30612.75m, 4.0, new DateOnly(2025, 5, 6), "DEMO-028", null, 21, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000029"), "Lumen", new Guid("20000000-0000-0000-0000-000000000005"), 0, "Учебная модель. Категория «Камеры», серия Frame.", "catalog-05.png", "Lumen Frame 05", 32487.00m, 4.0999999999999996, new DateOnly(2024, 5, 7), "DEMO-029", null, 28, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000030"), "Vega", new Guid("20000000-0000-0000-0000-000000000005"), 0, "Учебная модель. Категория «Камеры», серия Frame.", "catalog-05.png", "Vega Frame 06", 34361.25m, 4.2000000000000002, new DateOnly(2025, 5, 8), "DEMO-030", null, 0, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000031"), "Aster", new Guid("20000000-0000-0000-0000-000000000006"), 0, "Учебная модель. Категория «Планшеты», серия Tab.", "catalog-06.png", "Aster Tab 01", 19200.00m, 4.2999999999999998, new DateOnly(2024, 6, 3), "DEMO-031", null, 7, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000032"), "Nord", new Guid("20000000-0000-0000-0000-000000000006"), 0, "Учебная модель. Категория «Планшеты», серия Tab.", "catalog-06.png", "Nord Tab 02", 20640.00m, 4.4000000000000004, new DateOnly(2025, 6, 4), "DEMO-032", null, 14, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000033"), "Vector", new Guid("20000000-0000-0000-0000-000000000006"), 0, "Учебная модель. Категория «Планшеты», серия Tab.", "catalog-06.png", "Vector Tab 03", 22080.00m, 4.5, new DateOnly(2024, 6, 5), "DEMO-033", null, 21, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000034"), "Orion", new Guid("20000000-0000-0000-0000-000000000006"), 0, "Учебная модель. Категория «Планшеты», серия Tab.", "catalog-06.png", "Orion Tab 04", 23520.00m, 4.5999999999999996, new DateOnly(2025, 6, 6), "DEMO-034", null, 28, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000035"), "Lumen", new Guid("20000000-0000-0000-0000-000000000006"), 0, "Учебная модель. Категория «Планшеты», серия Tab.", "catalog-06.png", "Lumen Tab 05", 24960.00m, 4.7000000000000002, new DateOnly(2024, 6, 7), "DEMO-035", null, 0, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000036"), "Vega", new Guid("20000000-0000-0000-0000-000000000006"), 0, "Учебная модель. Категория «Планшеты», серия Tab.", "catalog-06.png", "Vega Tab 06", 26400.00m, 4.7999999999999998, new DateOnly(2025, 6, 8), "DEMO-036", null, 7, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000037"), "Aster", new Guid("20000000-0000-0000-0000-000000000007"), 0, "Учебная модель. Категория «Клавиатуры», серия Key.", "catalog-07.png", "Aster Key 01", 3800.00m, 4.9000000000000004, new DateOnly(2024, 7, 3), "DEMO-037", null, 14, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000038"), "Nord", new Guid("20000000-0000-0000-0000-000000000007"), 0, "Учебная модель. Категория «Клавиатуры», серия Key.", "catalog-07.png", "Nord Key 02", 4085.00m, 5.0, new DateOnly(2025, 7, 4), "DEMO-038", null, 21, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000039"), "Vector", new Guid("20000000-0000-0000-0000-000000000007"), 0, "Учебная модель. Категория «Клавиатуры», серия Key.", "catalog-07.png", "Vector Key 03", 4370.00m, 3.7999999999999998, new DateOnly(2024, 7, 5), "DEMO-039", null, 28, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000040"), "Orion", new Guid("20000000-0000-0000-0000-000000000007"), 0, "Учебная модель. Категория «Клавиатуры», серия Key.", "catalog-07.png", "Orion Key 04", 4655.00m, 3.8999999999999999, new DateOnly(2025, 7, 6), "DEMO-040", null, 0, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000041"), "Lumen", new Guid("20000000-0000-0000-0000-000000000007"), 0, "Учебная модель. Категория «Клавиатуры», серия Key.", "catalog-07.png", "Lumen Key 05", 4940.00m, 4.0, new DateOnly(2024, 7, 7), "DEMO-041", null, 7, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000042"), "Vega", new Guid("20000000-0000-0000-0000-000000000007"), 0, "Учебная модель. Категория «Клавиатуры», серия Key.", "catalog-07.png", "Vega Key 06", 5225.00m, 4.0999999999999996, new DateOnly(2025, 7, 8), "DEMO-042", null, 14, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000043"), "Aster", new Guid("20000000-0000-0000-0000-000000000008"), 0, "Учебная модель. Категория «Роутеры», серия Link.", "catalog-08.png", "Aster Link 01", 4400.00m, 4.2000000000000002, new DateOnly(2024, 8, 3), "DEMO-043", null, 21, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000044"), "Nord", new Guid("20000000-0000-0000-0000-000000000008"), 0, "Учебная модель. Категория «Роутеры», серия Link.", "catalog-08.png", "Nord Link 02", 4730.00m, 4.2999999999999998, new DateOnly(2025, 8, 4), "DEMO-044", null, 28, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000045"), "Vector", new Guid("20000000-0000-0000-0000-000000000008"), 0, "Учебная модель. Категория «Роутеры», серия Link.", "catalog-08.png", "Vector Link 03", 5060.00m, 4.4000000000000004, new DateOnly(2024, 8, 5), "DEMO-045", null, 0, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000046"), "Orion", new Guid("20000000-0000-0000-0000-000000000008"), 0, "Учебная модель. Категория «Роутеры», серия Link.", "catalog-08.png", "Orion Link 04", 5390.00m, 4.5, new DateOnly(2025, 8, 6), "DEMO-046", null, 7, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000047"), "Lumen", new Guid("20000000-0000-0000-0000-000000000008"), 0, "Учебная модель. Категория «Роутеры», серия Link.", "catalog-08.png", "Lumen Link 05", 5720.00m, 4.5999999999999996, new DateOnly(2024, 8, 7), "DEMO-047", null, 14, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000048"), "Vega", new Guid("20000000-0000-0000-0000-000000000008"), 0, "Учебная модель. Категория «Роутеры», серия Link.", "catalog-08.png", "Vega Link 06", 6050.00m, 4.7000000000000002, new DateOnly(2025, 8, 8), "DEMO-048", null, 21, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000049"), "Aster", new Guid("20000000-0000-0000-0000-000000000009"), 0, "Учебная модель. Категория «Накопители», серия Drive.", "catalog-09.png", "Aster Drive 01", 6300.00m, 4.7999999999999998, new DateOnly(2024, 9, 3), "DEMO-049", null, 28, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000050"), "Nord", new Guid("20000000-0000-0000-0000-000000000009"), 0, "Учебная модель. Категория «Накопители», серия Drive.", "catalog-09.png", "Nord Drive 02", 6772.50m, 4.9000000000000004, new DateOnly(2025, 9, 4), "DEMO-050", null, 0, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000051"), "Vector", new Guid("20000000-0000-0000-0000-000000000009"), 0, "Учебная модель. Категория «Накопители», серия Drive.", "catalog-09.png", "Vector Drive 03", 7245.00m, 5.0, new DateOnly(2024, 9, 5), "DEMO-051", null, 7, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000052"), "Orion", new Guid("20000000-0000-0000-0000-000000000009"), 0, "Учебная модель. Категория «Накопители», серия Drive.", "catalog-09.png", "Orion Drive 04", 7717.50m, 3.7999999999999998, new DateOnly(2025, 9, 6), "DEMO-052", null, 14, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000053"), "Lumen", new Guid("20000000-0000-0000-0000-000000000009"), 0, "Учебная модель. Категория «Накопители», серия Drive.", "catalog-09.png", "Lumen Drive 05", 8190.00m, 3.8999999999999999, new DateOnly(2024, 9, 7), "DEMO-053", null, 21, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000054"), "Vega", new Guid("20000000-0000-0000-0000-000000000009"), 0, "Учебная модель. Категория «Накопители», серия Drive.", "catalog-09.png", "Vega Drive 06", 8662.50m, 4.0, new DateOnly(2025, 9, 8), "DEMO-054", null, 28, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000055"), "Aster", new Guid("20000000-0000-0000-0000-000000000010"), 0, "Учебная модель. Категория «Колонки», серия Audio.", "catalog-10.png", "Aster Audio 01", 5400.00m, 4.0999999999999996, new DateOnly(2024, 10, 3), "DEMO-055", null, 0, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000056"), "Nord", new Guid("20000000-0000-0000-0000-000000000010"), 0, "Учебная модель. Категория «Колонки», серия Audio.", "catalog-10.png", "Nord Audio 02", 5805.00m, 4.2000000000000002, new DateOnly(2025, 10, 4), "DEMO-056", null, 7, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000057"), "Vector", new Guid("20000000-0000-0000-0000-000000000010"), 0, "Учебная модель. Категория «Колонки», серия Audio.", "catalog-10.png", "Vector Audio 03", 6210.00m, 4.2999999999999998, new DateOnly(2024, 10, 5), "DEMO-057", null, 14, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000058"), "Orion", new Guid("20000000-0000-0000-0000-000000000010"), 0, "Учебная модель. Категория «Колонки», серия Audio.", "catalog-10.png", "Orion Audio 04", 6615.00m, 4.4000000000000004, new DateOnly(2025, 10, 6), "DEMO-058", null, 21, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000059"), "Lumen", new Guid("20000000-0000-0000-0000-000000000010"), 0, "Учебная модель. Категория «Колонки», серия Audio.", "catalog-10.png", "Lumen Audio 05", 7020.00m, 4.5, new DateOnly(2024, 10, 7), "DEMO-059", null, 28, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("30000000-0000-0000-0000-000000000060"), "Vega", new Guid("20000000-0000-0000-0000-000000000010"), 0, "Учебная модель. Категория «Колонки», серия Audio.", "catalog-10.png", "Vega Audio 06", 7425.00m, 4.5999999999999996, new DateOnly(2025, 10, 8), "DEMO-060", null, 0, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_NormalizedName",
                table: "Categories",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Sku",
                table: "Products",
                column: "Sku",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_SourceUrl",
                table: "Products",
                column: "SourceUrl",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
