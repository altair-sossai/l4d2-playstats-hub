using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace L4D2PlayStats.Hub.Migrations.MySql.Migrations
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
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AbandonId",
                table: "Bans",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Abandons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CommunityId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    GameServerId = table.Column<int>(type: "int", nullable: false),
                    Map = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    LeftAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Step = table.Column<int>(type: "int", nullable: false),
                    Points = table.Column<int>(type: "int", nullable: false),
                    BanInHours = table.Column<int>(type: "int", nullable: false),
                    RevokedByCommunityId = table.Column<long>(type: "bigint", nullable: true),
                    RevokedByName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    RevokedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    RevocationReason = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true)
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
                })
                .Annotation("MySQL:Charset", "utf8mb4");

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
