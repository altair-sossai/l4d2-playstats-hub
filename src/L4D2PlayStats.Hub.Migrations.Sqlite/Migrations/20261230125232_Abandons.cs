using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace L4D2PlayStats.Hub.Migrations.Sqlite.Migrations
{
    /// <inheritdoc />
    public partial class Abandons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AbandonId",
                table: "Punishments",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AbandonId",
                table: "Bans",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Abandons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CommunityId = table.Column<long>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    GameServerId = table.Column<int>(type: "INTEGER", nullable: false),
                    Map = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Kind = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    LeftAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Step = table.Column<int>(type: "INTEGER", nullable: false),
                    Points = table.Column<int>(type: "INTEGER", nullable: false),
                    BanInHours = table.Column<int>(type: "INTEGER", nullable: false),
                    RevokedByCommunityId = table.Column<long>(type: "INTEGER", nullable: true),
                    RevokedByName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    RevokedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    RevocationReason = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Abandons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Abandons_GameServers_GameServerId",
                        column: x => x.GameServerId,
                        principalTable: "GameServers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Abandons_CommunityId_Status_LeftAtUtc",
                table: "Abandons",
                columns: new[] { "CommunityId", "Status", "LeftAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Abandons_GameServerId",
                table: "Abandons",
                column: "GameServerId");

            migrationBuilder.CreateIndex(
                name: "IX_Abandons_LeftAtUtc",
                table: "Abandons",
                column: "LeftAtUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Abandons");

            migrationBuilder.DropColumn(
                name: "AbandonId",
                table: "Punishments");

            migrationBuilder.DropColumn(
                name: "AbandonId",
                table: "Bans");
        }
    }
}
