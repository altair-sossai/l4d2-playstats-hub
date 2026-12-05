using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace L4D2PlayStats.Hub.Migrations.MySql.Migrations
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
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CommunityId = table.Column<long>(type: "bigint", nullable: false),
                    Platform = table.Column<int>(type: "int", nullable: false),
                    Channel = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    Hidden = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    ApprovedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    ApprovedBy = table.Column<long>(type: "bigint", nullable: true),
                    Request = table.Column<int>(type: "int", nullable: true),
                    RequestedChannel = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    RequestedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    RefusedRequest = table.Column<int>(type: "int", nullable: true),
                    RefusedChannel = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    RefusalReason = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true),
                    RefusedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    RefusedBy = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StreamChannels", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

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
