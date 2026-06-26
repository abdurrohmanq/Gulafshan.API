using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gulafshan.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProductSoldCount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SoldCount",
                table: "Products",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            // Mavjud buyurtmalardan SoldCount'ni backfill qilamiz (OrderItem.Quantity yig'indisi).
            migrationBuilder.Sql("""
                UPDATE "Products" AS p
                SET "SoldCount" = COALESCE(s.total, 0)
                FROM (
                    SELECT pv."ProductId" AS pid, SUM(oi."Quantity") AS total
                    FROM "OrderItems" oi
                    JOIN "ProductVariants" pv ON pv."Id" = oi."VariantId"
                    GROUP BY pv."ProductId"
                ) AS s
                WHERE p."Id" = s.pid;
            """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SoldCount",
                table: "Products");
        }
    }
}
