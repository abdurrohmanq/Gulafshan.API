using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gulafshan.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymeIntegration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MxikCode",
                table: "Categories",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PackageCode",
                table: "Categories",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VatPercent",
                table: "Categories",
                type: "numeric(5,2)",
                precision: 5,
                scale: 2,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "payme_transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PaymeTransactionId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PaymentId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    Amount = table.Column<long>(type: "bigint", nullable: false),
                    State = table.Column<int>(type: "integer", nullable: false),
                    Reason = table.Column<int>(type: "integer", nullable: true),
                    Time = table.Column<long>(type: "bigint", nullable: false),
                    CreateTime = table.Column<long>(type: "bigint", nullable: false),
                    PerformTime = table.Column<long>(type: "bigint", nullable: false),
                    CancelTime = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_payme_transactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_payme_transactions_Payments_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "Payments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_payme_transactions_CreateTime",
                table: "payme_transactions",
                column: "CreateTime");

            migrationBuilder.CreateIndex(
                name: "IX_payme_transactions_PaymentId_State",
                table: "payme_transactions",
                columns: new[] { "PaymentId", "State" });

            migrationBuilder.CreateIndex(
                name: "IX_payme_transactions_PaymeTransactionId",
                table: "payme_transactions",
                column: "PaymeTransactionId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "payme_transactions");

            migrationBuilder.DropColumn(
                name: "MxikCode",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "PackageCode",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "VatPercent",
                table: "Categories");
        }
    }
}
