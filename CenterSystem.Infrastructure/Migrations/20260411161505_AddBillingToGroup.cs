using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CenterSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBillingToGroup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Attendances_StudentId",
                table: "Attendances");

            migrationBuilder.AddColumn<int>(
                name: "BillingType",
                table: "Groups",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "MonthlyFee",
                table: "Groups",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PricePerSession",
                table: "Groups",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "GroupId1",
                table: "Attendances",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_GroupId1",
                table: "Attendances",
                column: "GroupId1");

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_StudentId_Date",
                table: "Attendances",
                columns: new[] { "StudentId", "Date" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Attendances_Groups_GroupId1",
                table: "Attendances",
                column: "GroupId1",
                principalTable: "Groups",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attendances_Groups_GroupId1",
                table: "Attendances");

            migrationBuilder.DropIndex(
                name: "IX_Attendances_GroupId1",
                table: "Attendances");

            migrationBuilder.DropIndex(
                name: "IX_Attendances_StudentId_Date",
                table: "Attendances");

            migrationBuilder.DropColumn(
                name: "BillingType",
                table: "Groups");

            migrationBuilder.DropColumn(
                name: "MonthlyFee",
                table: "Groups");

            migrationBuilder.DropColumn(
                name: "PricePerSession",
                table: "Groups");

            migrationBuilder.DropColumn(
                name: "GroupId1",
                table: "Attendances");

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_StudentId",
                table: "Attendances",
                column: "StudentId");
        }
    }
}
