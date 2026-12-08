using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OnlineElectronicsStore.Platform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CurrencyRates",
                columns: table => new
                {
                    Currency = table.Column<string>(type: "TEXT", maxLength: 3, nullable: false),
                    RublesPerUnit = table.Column<decimal>(type: "TEXT", nullable: false),
                    Date = table.Column<DateOnly>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CurrencyRates", x => x.Currency);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 254, nullable: false),
                    Phone = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "CurrencyRates",
                columns: new[] { "Currency", "Date", "RublesPerUnit" },
                values: new object[,]
                {
                    { "Cny", new DateOnly(2026, 1, 1), 11m },
                    { "Eur", new DateOnly(2026, 1, 1), 94m },
                    { "Gbp", new DateOnly(2026, 1, 1), 108m },
                    { "Jpy", new DateOnly(2026, 1, 1), 0.52m },
                    { "Rub", new DateOnly(2026, 1, 1), 1m },
                    { "Usd", new DateOnly(2026, 1, 1), 80m }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Email", "Name", "Phone" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), "customer01@example.test", "Алёна Воронцова", "" },
                    { new Guid("10000000-0000-0000-0000-000000000002"), "customer02@example.test", "Андрей Белов", "" },
                    { new Guid("10000000-0000-0000-0000-000000000003"), "customer03@example.test", "Анна Лебедева", "" },
                    { new Guid("10000000-0000-0000-0000-000000000004"), "customer04@example.test", "Артём Горин", "" },
                    { new Guid("10000000-0000-0000-0000-000000000005"), "customer05@example.test", "Валерия Соколова", "" },
                    { new Guid("10000000-0000-0000-0000-000000000006"), "customer06@example.test", "Виктор Орлов", "" },
                    { new Guid("10000000-0000-0000-0000-000000000007"), "customer07@example.test", "Дарья Власова", "" },
                    { new Guid("10000000-0000-0000-0000-000000000008"), "customer08@example.test", "Денис Котов", "" },
                    { new Guid("10000000-0000-0000-0000-000000000009"), "customer09@example.test", "Елена Смирнова", "" },
                    { new Guid("10000000-0000-0000-0000-000000000010"), "customer10@example.test", "Иван Ковалёв", "" },
                    { new Guid("10000000-0000-0000-0000-000000000011"), "customer11@example.test", "Ирина Никитина", "" },
                    { new Guid("10000000-0000-0000-0000-000000000012"), "customer12@example.test", "Константин Серов", "" },
                    { new Guid("10000000-0000-0000-0000-000000000013"), "customer13@example.test", "Мария Волкова", "" },
                    { new Guid("10000000-0000-0000-0000-000000000014"), "customer14@example.test", "Михаил Громов", "" },
                    { new Guid("10000000-0000-0000-0000-000000000015"), "customer15@example.test", "Наталья Морозова", "" },
                    { new Guid("10000000-0000-0000-0000-000000000016"), "customer16@example.test", "Олег Новиков", "" },
                    { new Guid("10000000-0000-0000-0000-000000000017"), "customer17@example.test", "Павел Кузнецов", "" },
                    { new Guid("10000000-0000-0000-0000-000000000018"), "customer18@example.test", "Светлана Романова", "" },
                    { new Guid("10000000-0000-0000-0000-000000000019"), "customer19@example.test", "Сергей Макаров", "" },
                    { new Guid("10000000-0000-0000-0000-000000000020"), "customer20@example.test", "Юлия Павлова", "" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CurrencyRates");

            migrationBuilder.DropTable(
                name: "Customers");
        }
    }
}
