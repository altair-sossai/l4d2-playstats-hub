using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace L4D2PlayStats.Hub.Migrations.MySql.Migrations
{
    /// <inheritdoc />
    public partial class ChampionshipServerRules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "PlayFinale",
                table: "ChampionshipSeries",
                type: "tinyint(1)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ServerDetected",
                table: "ChampionshipSeries",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ServerId",
                table: "ChampionshipSeries",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CloseSiteChat",
                table: "Championships",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "PlayFinale",
                table: "Championships",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "RestrictServerAccess",
                table: "Championships",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ServerHoursAfter",
                table: "Championships",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<int>(
                name: "ServerId",
                table: "Championships",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ServerMinutesBefore",
                table: "Championships",
                type: "int",
                nullable: false,
                defaultValue: 30);

            migrationBuilder.CreateTable(
                name: "ChampionshipAntiCheatExemptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    ChampionshipId = table.Column<int>(type: "int", nullable: false),
                    CommunityId = table.Column<long>(type: "bigint", nullable: false),
                    AddedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChampionshipAntiCheatExemptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChampionshipAntiCheatExemptions_Championships_ChampionshipId",
                        column: x => x.ChampionshipId,
                        principalTable: "Championships",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ChampionshipStaff",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    ChampionshipId = table.Column<int>(type: "int", nullable: false),
                    CommunityId = table.Column<long>(type: "bigint", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    AddedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChampionshipStaff", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChampionshipStaff_Championships_ChampionshipId",
                        column: x => x.ChampionshipId,
                        principalTable: "Championships",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_ChampionshipSeries_ServerId",
                table: "ChampionshipSeries",
                column: "ServerId");

            migrationBuilder.CreateIndex(
                name: "IX_Championships_ServerId",
                table: "Championships",
                column: "ServerId");

            migrationBuilder.CreateIndex(
                name: "IX_ChampionshipAntiCheatExemptions_ChampionshipId_CommunityId",
                table: "ChampionshipAntiCheatExemptions",
                columns: new[] { "ChampionshipId", "CommunityId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChampionshipStaff_ChampionshipId_CommunityId",
                table: "ChampionshipStaff",
                columns: new[] { "ChampionshipId", "CommunityId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChampionshipStaff_CommunityId",
                table: "ChampionshipStaff",
                column: "CommunityId");

            migrationBuilder.AddForeignKey(
                name: "FK_ChampionshipSeries_GameServers_ServerId",
                table: "ChampionshipSeries",
                column: "ServerId",
                principalTable: "GameServers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChampionshipSeries_GameServers_ServerId",
                table: "ChampionshipSeries");

            migrationBuilder.DropTable(
                name: "ChampionshipAntiCheatExemptions");

            migrationBuilder.DropTable(
                name: "ChampionshipStaff");

            migrationBuilder.DropIndex(
                name: "IX_ChampionshipSeries_ServerId",
                table: "ChampionshipSeries");

            migrationBuilder.DropIndex(
                name: "IX_Championships_ServerId",
                table: "Championships");

            migrationBuilder.DropColumn(
                name: "PlayFinale",
                table: "ChampionshipSeries");

            migrationBuilder.DropColumn(
                name: "ServerDetected",
                table: "ChampionshipSeries");

            migrationBuilder.DropColumn(
                name: "ServerId",
                table: "ChampionshipSeries");

            migrationBuilder.DropColumn(
                name: "CloseSiteChat",
                table: "Championships");

            migrationBuilder.DropColumn(
                name: "PlayFinale",
                table: "Championships");

            migrationBuilder.DropColumn(
                name: "RestrictServerAccess",
                table: "Championships");

            migrationBuilder.DropColumn(
                name: "ServerHoursAfter",
                table: "Championships");

            migrationBuilder.DropColumn(
                name: "ServerId",
                table: "Championships");

            migrationBuilder.DropColumn(
                name: "ServerMinutesBefore",
                table: "Championships");
        }
    }
}
