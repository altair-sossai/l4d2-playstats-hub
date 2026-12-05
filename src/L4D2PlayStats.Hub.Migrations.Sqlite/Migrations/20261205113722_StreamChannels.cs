using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace L4D2PlayStats.Hub.Migrations.Sqlite.Migrations
{
    /// <inheritdoc />
    public partial class StreamChannels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StreamChannels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CommunityId = table.Column<long>(type: "INTEGER", nullable: false),
                    Platform = table.Column<int>(type: "INTEGER", nullable: false),
                    Channel = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Hidden = table.Column<bool>(type: "INTEGER", nullable: false),
                    ApprovedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ApprovedBy = table.Column<long>(type: "INTEGER", nullable: true),
                    Request = table.Column<int>(type: "INTEGER", nullable: true),
                    RequestedChannel = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    RequestedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    RefusedRequest = table.Column<int>(type: "INTEGER", nullable: true),
                    RefusedChannel = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    RefusalReason = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    RefusedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    RefusedBy = table.Column<long>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StreamChannels", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StreamChannels_CommunityId_Platform",
                table: "StreamChannels",
                columns: new[] { "CommunityId", "Platform" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StreamChannels_Platform_Channel",
                table: "StreamChannels",
                columns: new[] { "Platform", "Channel" });

            migrationBuilder.CreateIndex(
                name: "IX_StreamChannels_Platform_RequestedChannel",
                table: "StreamChannels",
                columns: new[] { "Platform", "RequestedChannel" });

            migrationBuilder.CreateIndex(
                name: "IX_StreamChannels_Request_RequestedAtUtc",
                table: "StreamChannels",
                columns: new[] { "Request", "RequestedAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StreamChannels");
        }
    }
}
