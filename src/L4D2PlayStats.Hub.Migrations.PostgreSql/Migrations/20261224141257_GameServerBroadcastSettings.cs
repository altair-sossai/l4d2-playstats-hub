using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace L4D2PlayStats.Hub.Migrations.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class GameServerBroadcastSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "BroadcastEnabled",
                table: "GameServers",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "BroadcastKeyHash",
                table: "GameServers",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BroadcastMinimumPlayers",
                table: "GameServers",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BroadcastPrivacy",
                table: "GameServers",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BroadcastStartAfterSeconds",
                table: "GameServers",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BroadcastStopAfterSeconds",
                table: "GameServers",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BroadcastTitle",
                table: "GameServers",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BroadcastEnabled",
                table: "GameServers");

            migrationBuilder.DropColumn(
                name: "BroadcastKeyHash",
                table: "GameServers");

            migrationBuilder.DropColumn(
                name: "BroadcastMinimumPlayers",
                table: "GameServers");

            migrationBuilder.DropColumn(
                name: "BroadcastPrivacy",
                table: "GameServers");

            migrationBuilder.DropColumn(
                name: "BroadcastStartAfterSeconds",
                table: "GameServers");

            migrationBuilder.DropColumn(
                name: "BroadcastStopAfterSeconds",
                table: "GameServers");

            migrationBuilder.DropColumn(
                name: "BroadcastTitle",
                table: "GameServers");
        }
    }
}
