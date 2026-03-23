using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopEasy.Migrations
{
    /// <inheritdoc />
    public partial class updateReviews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Customers_CustomerId1",
                schema: "Shop",
                table: "Reviews");

            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Products_ProductId1",
                schema: "Shop",
                table: "Reviews");

            migrationBuilder.DropIndex(
                name: "IX_Reviews_CustomerId1",
                schema: "Shop",
                table: "Reviews");

            migrationBuilder.DropIndex(
                name: "IX_Reviews_ProductId1",
                schema: "Shop",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "CustomerId1",
                schema: "Shop",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "ProductId1",
                schema: "Shop",
                table: "Reviews");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CustomerId1",
                schema: "Shop",
                table: "Reviews",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProductId1",
                schema: "Shop",
                table: "Reviews",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_CustomerId1",
                schema: "Shop",
                table: "Reviews",
                column: "CustomerId1");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ProductId1",
                schema: "Shop",
                table: "Reviews",
                column: "ProductId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Customers_CustomerId1",
                schema: "Shop",
                table: "Reviews",
                column: "CustomerId1",
                principalSchema: "Shop",
                principalTable: "Customers",
                principalColumn: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Products_ProductId1",
                schema: "Shop",
                table: "Reviews",
                column: "ProductId1",
                principalSchema: "Shop",
                principalTable: "Products",
                principalColumn: "ProductId");
        }
    }
}
