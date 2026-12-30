using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace L4D2PlayStats.Hub.Migrations.PostgreSql.Migrations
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
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AbandonId",
                table: "Bans",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Abandons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CommunityId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    GameServerId = table.Column<int>(type: "integer", nullable: false),
                    Map = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Kind = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    LeftAtUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Step = table.Column<int>(type: "integer", nullable: false),
                    Points = table.Column<int>(type: "integer", nullable: false),
                    BanInHours = table.Column<int>(type: "integer", nullable: false),
                    RevokedByCommunityId = table.Column<long>(type: "bigint", nullable: true),
                    RevokedByName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    RevokedAtUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RevocationReason = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true)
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
