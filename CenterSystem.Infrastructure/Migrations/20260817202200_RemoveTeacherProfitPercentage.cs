using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CenterSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTeacherProfitPercentage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProfitPercentage",
                table: "Teachers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ProfitPercentage",
                table: "Teachers",
                type: "decimal(5,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
