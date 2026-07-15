using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gulafshan.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class WishlistUseUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Wishlists_Customers_CustomerId",
                table: "Wishlists");

            migrationBuilder.RenameColumn(
                name: "CustomerId",
                table: "Wishlists",
                newName: "UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Wishlists_CustomerId",
                table: "Wishlists",
                newName: "IX_Wishlists_UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Wishlists",
                newName: "CustomerId");

            migrationBuilder.RenameIndex(
                name: "IX_Wishlists_UserId",
                table: "Wishlists",
                newName: "IX_Wishlists_CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Wishlists_Customers_CustomerId",
                table: "Wishlists",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
