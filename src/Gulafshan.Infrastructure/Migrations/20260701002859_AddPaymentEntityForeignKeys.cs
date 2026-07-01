using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gulafshan.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentEntityForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddForeignKey(
                name: "FK_refund_requests_Customers_CustomerId",
                table: "refund_requests",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_refund_requests_Sellers_SellerId",
                table: "refund_requests",
                column: "SellerId",
                principalTable: "Sellers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_seller_earnings_Sellers_SellerId",
                table: "seller_earnings",
                column: "SellerId",
                principalTable: "Sellers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_refund_requests_Customers_CustomerId",
                table: "refund_requests");

            migrationBuilder.DropForeignKey(
                name: "FK_refund_requests_Sellers_SellerId",
                table: "refund_requests");

            migrationBuilder.DropForeignKey(
                name: "FK_seller_earnings_Sellers_SellerId",
                table: "seller_earnings");
        }
    }
}
