using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace L4D2PlayStats.Hub.Migrations.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class ChampionshipTeamTagNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TeamTagHoursAfter",
                table: "Championships",
                type: "integer",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<int>(
                name: "TeamTagMinutesBefore",
                table: "Championships",
                type: "integer",
                nullable: false,
                defaultValue: 30);

            migrationBuilder.AddColumn<bool>(
                name: "TeamTagNames",
                table: "Championships",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TeamTagHoursAfter",
                table: "Championships");

            migrationBuilder.DropColumn(
                name: "TeamTagMinutesBefore",
                table: "Championships");

            migrationBuilder.DropColumn(
                name: "TeamTagNames",
                table: "Championships");
        }
    }
}
