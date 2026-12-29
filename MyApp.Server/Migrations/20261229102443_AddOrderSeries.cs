using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyApp.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderSeries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrders_CompanyId_Number",
                table: "PurchaseOrders");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "PurchaseOrders",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OrderDigits",
                table: "Companies",
                type: "int",
                nullable: false,
                defaultValue: 4);

            migrationBuilder.AddColumn<int>(
                name: "OrderNextNumber",
                table: "Companies",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrderPrefix",
                table: "Companies",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                defaultValue: "PO-");

            migrationBuilder.AddColumn<string>(
                name: "OrderSuffix",
                table: "Companies",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_CompanyId_Code",
                table: "PurchaseOrders",
                columns: new[] { "CompanyId", "Code" },
                unique: true,
                filter: "[Code] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrders_CompanyId_Code",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "OrderDigits",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "OrderNextNumber",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "OrderPrefix",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "OrderSuffix",
                table: "Companies");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_CompanyId_Number",
                table: "PurchaseOrders",
                columns: new[] { "CompanyId", "Number" },
                unique: true);
        }
    }
}
