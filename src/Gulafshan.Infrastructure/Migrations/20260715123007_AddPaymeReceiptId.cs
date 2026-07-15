using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gulafshan.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymeReceiptId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PaymeReceiptId",
                table: "Payments",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaymeReceiptId",
                table: "Payments");
        }
    }
}
