using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace L4D2PlayStats.Hub.Migrations.MySql.Migrations
{
    /// <inheritdoc />
    public partial class Incidents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IncidentId",
                table: "Punishments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Automatic",
                table: "Clips",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "IncidentId",
                table: "Bans",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Incidents",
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
                    HappenedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Details = table.Column<string>(type: "longtext", nullable: false),
                    ClipId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_Incidents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Incidents_Clips_ClipId",
                        column: x => x.ClipId,
                        principalTable: "Clips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Incidents_GameServers_GameServerId",
                        column: x => x.GameServerId,
                        principalTable: "GameServers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_ClipId",
                table: "Incidents",
                column: "ClipId");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_CommunityId_Kind_HappenedAtUtc",
                table: "Incidents",
                columns: new[] { "CommunityId", "Kind", "HappenedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_GameServerId",
                table: "Incidents",
                column: "GameServerId");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_Kind_HappenedAtUtc",
                table: "Incidents",
                columns: new[] { "Kind", "HappenedAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Incidents");

            migrationBuilder.DropColumn(
                name: "IncidentId",
                table: "Punishments");

            migrationBuilder.DropColumn(
                name: "Automatic",
                table: "Clips");

            migrationBuilder.DropColumn(
                name: "IncidentId",
                table: "Bans");
        }
    }
}
