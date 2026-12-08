using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineElectronicsStore.Platform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RememberRateRefresh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "FetchedAt",
                table: "CurrencyRates",
                type: "TEXT",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "CurrencyRates",
                keyColumn: "Currency",
                keyValue: "Cny",
                column: "FetchedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "CurrencyRates",
                keyColumn: "Currency",
                keyValue: "Eur",
                column: "FetchedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "CurrencyRates",
                keyColumn: "Currency",
                keyValue: "Gbp",
                column: "FetchedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "CurrencyRates",
                keyColumn: "Currency",
                keyValue: "Jpy",
                column: "FetchedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "CurrencyRates",
                keyColumn: "Currency",
                keyValue: "Rub",
                column: "FetchedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "CurrencyRates",
                keyColumn: "Currency",
                keyValue: "Usd",
                column: "FetchedAt",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FetchedAt",
                table: "CurrencyRates");
        }
    }
}
