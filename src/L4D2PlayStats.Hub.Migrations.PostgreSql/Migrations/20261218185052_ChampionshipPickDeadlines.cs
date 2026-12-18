using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace L4D2PlayStats.Hub.Migrations.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class ChampionshipPickDeadlines : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "TeamAVetoDrawn",
                table: "ChampionshipSeries",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TeamBVetoDrawn",
                table: "ChampionshipSeries",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PickDeadlines",
                table: "Championships",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<int>(
                name: "PickHoursBefore",
                table: "Championships",
                type: "integer",
                nullable: false,
                defaultValue: 24);

            migrationBuilder.AddColumn<int>(
                name: "VetoHoursBefore",
                table: "Championships",
                type: "integer",
                nullable: false,
                defaultValue: 72);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TeamAVetoDrawn",
                table: "ChampionshipSeries");

            migrationBuilder.DropColumn(
                name: "TeamBVetoDrawn",
                table: "ChampionshipSeries");

            migrationBuilder.DropColumn(
                name: "PickDeadlines",
                table: "Championships");

            migrationBuilder.DropColumn(
                name: "PickHoursBefore",
                table: "Championships");

            migrationBuilder.DropColumn(
                name: "VetoHoursBefore",
                table: "Championships");
        }
    }
}
