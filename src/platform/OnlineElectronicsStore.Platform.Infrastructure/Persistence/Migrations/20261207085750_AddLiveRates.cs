using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineElectronicsStore.Platform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddLiveRates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsLive",
                table: "CurrencyRates",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "CurrencyRates",
                keyColumn: "Currency",
                keyValue: "Cny",
                column: "IsLive",
                value: false);

            migrationBuilder.UpdateData(
                table: "CurrencyRates",
                keyColumn: "Currency",
                keyValue: "Eur",
                column: "IsLive",
                value: false);

            migrationBuilder.UpdateData(
                table: "CurrencyRates",
                keyColumn: "Currency",
                keyValue: "Gbp",
                column: "IsLive",
                value: false);

            migrationBuilder.UpdateData(
                table: "CurrencyRates",
                keyColumn: "Currency",
                keyValue: "Jpy",
                column: "IsLive",
                value: false);

            migrationBuilder.UpdateData(
                table: "CurrencyRates",
                keyColumn: "Currency",
                keyValue: "Rub",
                column: "IsLive",
                value: false);

            migrationBuilder.UpdateData(
                table: "CurrencyRates",
                keyColumn: "Currency",
                keyValue: "Usd",
                column: "IsLive",
                value: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsLive",
                table: "CurrencyRates");
        }
    }
}
