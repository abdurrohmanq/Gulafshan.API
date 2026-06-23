using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gulafshan.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddVariantIdToProductMedia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "VariantId",
                table: "ProductMedias",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductMedias_ProductId_VariantId_SortOrder",
                table: "ProductMedias",
                columns: new[] { "ProductId", "VariantId", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductMedias_VariantId",
                table: "ProductMedias",
                column: "VariantId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductMedias_ProductVariants_VariantId",
                table: "ProductMedias",
                column: "VariantId",
                principalTable: "ProductVariants",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductMedias_ProductVariants_VariantId",
                table: "ProductMedias");

            migrationBuilder.DropIndex(
                name: "IX_ProductMedias_ProductId_VariantId_SortOrder",
                table: "ProductMedias");

            migrationBuilder.DropIndex(
                name: "IX_ProductMedias_VariantId",
                table: "ProductMedias");

            migrationBuilder.DropColumn(
                name: "VariantId",
                table: "ProductMedias");
        }
    }
}
