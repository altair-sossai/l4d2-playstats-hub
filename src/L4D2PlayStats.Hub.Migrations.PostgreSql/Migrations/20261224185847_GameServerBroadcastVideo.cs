using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace L4D2PlayStats.Hub.Migrations.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class GameServerBroadcastVideo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BroadcastFramesPerSecond",
                table: "GameServers",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BroadcastVideoBitrateInKbps",
                table: "GameServers",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BroadcastVideoQuality",
                table: "GameServers",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BroadcastFramesPerSecond",
                table: "GameServers");

            migrationBuilder.DropColumn(
                name: "BroadcastVideoBitrateInKbps",
                table: "GameServers");

            migrationBuilder.DropColumn(
                name: "BroadcastVideoQuality",
                table: "GameServers");
        }
    }
}
