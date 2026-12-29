using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace L4D2PlayStats.Hub.Migrations.MySql.Migrations
{
    /// <inheritdoc />
    public partial class Clips : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Broadcasts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    GameServerId = table.Column<int>(type: "int", nullable: true),
                    ServerName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    VideoId = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RecordedUntilUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Broadcasts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Broadcasts_GameServers_GameServerId",
                        column: x => x.GameServerId,
                        principalTable: "GameServers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "BroadcastMarks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    BroadcastId = table.Column<int>(type: "int", nullable: false),
                    CapturedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    PositionInSeconds = table.Column<double>(type: "double", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BroadcastMarks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BroadcastMarks_Broadcasts_BroadcastId",
                        column: x => x.BroadcastId,
                        principalTable: "Broadcasts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Clips",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    BroadcastId = table.Column<int>(type: "int", nullable: false),
                    CommunityId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    MomentAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    SecondsBefore = table.Column<int>(type: "int", nullable: false),
                    SecondsAfter = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true),
                    PublishedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    ReadyAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Prepared = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Map = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    Campaign = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    ConfigurationName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    SecondHalf = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    SurvivorScore = table.Column<int>(type: "int", nullable: true),
                    InfectedScore = table.Column<int>(type: "int", nullable: true),
                    Feed = table.Column<string>(type: "longtext", nullable: true),
                    Camera = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clips", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Clips_Broadcasts_BroadcastId",
                        column: x => x.BroadcastId,
                        principalTable: "Broadcasts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ClipPlayers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    ClipId = table.Column<int>(type: "int", nullable: false),
                    CommunityId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    Team = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClipPlayers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClipPlayers_Clips_ClipId",
                        column: x => x.ClipId,
                        principalTable: "Clips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_BroadcastMarks_BroadcastId_CapturedAtUtc",
                table: "BroadcastMarks",
                columns: new[] { "BroadcastId", "CapturedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Broadcasts_GameServerId_VideoId",
                table: "Broadcasts",
                columns: new[] { "GameServerId", "VideoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClipPlayers_ClipId",
                table: "ClipPlayers",
                column: "ClipId");

            migrationBuilder.CreateIndex(
                name: "IX_ClipPlayers_CommunityId",
                table: "ClipPlayers",
                column: "CommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_Clips_BroadcastId",
                table: "Clips",
                column: "BroadcastId");

            migrationBuilder.CreateIndex(
                name: "IX_Clips_CommunityId_MomentAtUtc",
                table: "Clips",
                columns: new[] { "CommunityId", "MomentAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Clips_Prepared_ReadyAtUtc",
                table: "Clips",
                columns: new[] { "Prepared", "ReadyAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Clips_PublishedAtUtc_MomentAtUtc",
                table: "Clips",
                columns: new[] { "PublishedAtUtc", "MomentAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BroadcastMarks");

            migrationBuilder.DropTable(
                name: "ClipPlayers");

            migrationBuilder.DropTable(
                name: "Clips");

            migrationBuilder.DropTable(
                name: "Broadcasts");
        }
    }
}
