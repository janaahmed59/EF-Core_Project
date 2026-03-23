using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopEasy.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCustomerTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CustomerId1",
                schema: "Shop",
                table: "Reviews",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_CustomerId1",
                schema: "Shop",
                table: "Reviews",
                column: "CustomerId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Customers_CustomerId1",
                schema: "Shop",
                table: "Reviews",
                column: "CustomerId1",
                principalSchema: "Shop",
                principalTable: "Customers",
                principalColumn: "CustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Customers_CustomerId1",
                schema: "Shop",
                table: "Reviews");

            migrationBuilder.DropIndex(
                name: "IX_Reviews_CustomerId1",
                schema: "Shop",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "CustomerId1",
                schema: "Shop",
                table: "Reviews");
        }
    }
}
