using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace L4D2PlayStats.Hub.Migrations.PostgreSql.Migrations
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
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GameServerId = table.Column<int>(type: "integer", nullable: true),
                    ServerName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    VideoId = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    RecordedUntilUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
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
                });

            migrationBuilder.CreateTable(
                name: "BroadcastMarks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BroadcastId = table.Column<int>(type: "integer", nullable: false),
                    CapturedAtUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    PositionInSeconds = table.Column<double>(type: "double precision", nullable: false)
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
                });

            migrationBuilder.CreateTable(
                name: "Clips",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BroadcastId = table.Column<int>(type: "integer", nullable: false),
                    CommunityId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    MomentAtUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    SecondsBefore = table.Column<int>(type: "integer", nullable: false),
                    SecondsAfter = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    PublishedAtUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ReadyAtUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Prepared = table.Column<bool>(type: "boolean", nullable: false),
                    Map = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Campaign = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ConfigurationName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    SecondHalf = table.Column<bool>(type: "boolean", nullable: true),
                    SurvivorScore = table.Column<int>(type: "integer", nullable: true),
                    InfectedScore = table.Column<int>(type: "integer", nullable: true),
                    Feed = table.Column<string>(type: "text", nullable: true),
                    Camera = table.Column<string>(type: "text", nullable: true)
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
                });

            migrationBuilder.CreateTable(
                name: "ClipPlayers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ClipId = table.Column<int>(type: "integer", nullable: false),
                    CommunityId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Team = table.Column<int>(type: "integer", nullable: false)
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
                });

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
