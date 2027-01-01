using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LeaderboardService.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddHidden : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsHidden",
                table: "Leaderboards",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsHidden",
                table: "Games",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsHidden",
                table: "Leaderboards");

            migrationBuilder.DropColumn(
                name: "IsHidden",
                table: "Games");
        }
    }
}
