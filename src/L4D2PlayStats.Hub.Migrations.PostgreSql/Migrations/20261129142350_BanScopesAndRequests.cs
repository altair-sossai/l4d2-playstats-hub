using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace L4D2PlayStats.Hub.Migrations.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class BanScopesAndRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CaptainsPaused",
                table: "Championships",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ReportId",
                table: "Bans",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Scopes",
                table: "Bans",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.Sql(@"INSERT INTO ""Bans"" (""CommunityId"", ""Name"", ""Reason"", ""Scopes"", ""Source"", ""CreatedByCommunityId"", ""CreatedByName"", ""CreatedAtUtc"", ""UpdatedAtUtc"", ""Attempts"") SELECT ""CommunityId"", ""Name"", ""Reason"", 2, 0, ""CreatedByCommunityId"", ""CreatedByName"", ""CreatedAtUtc"", ""UpdatedAtUtc"", 0 FROM ""ChatBans""");

            migrationBuilder.Sql(@"INSERT INTO ""Bans"" (""CommunityId"", ""Name"", ""Scopes"", ""Source"", ""CreatedByCommunityId"", ""CreatedAtUtc"", ""Attempts"") SELECT v.""CommunityId"", p.""Name"", 4, 0, v.""BlockedBy"", v.""BlockedAtUtc"", 0 FROM ""CommunityVoterBlock"" v LEFT JOIN ""PlayerProfiles"" p ON p.""CommunityId"" = v.""CommunityId""");

            migrationBuilder.CreateTable(
                name: "BanReports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CommunityId = table.Column<long>(type: "bigint", nullable: false),
                    OpenCommunityId = table.Column<long>(type: "bigint", nullable: true),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Reason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    RequestedBy = table.Column<long>(type: "bigint", nullable: false),
                    RequestedByName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    PublishedAtUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Scopes = table.Column<int>(type: "integer", nullable: false),
                    BanMinutes = table.Column<int>(type: "integer", nullable: true),
                    BanEndsAtUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    BanReason = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    VotingStartedAtUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    VotingEndsAtUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    VotingPausedAtUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    VotingClosedAtUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    MinimumVotes = table.Column<int>(type: "integer", nullable: false),
                    MinimumPercent = table.Column<int>(type: "integer", nullable: false),
                    OpenedBy = table.Column<long>(type: "bigint", nullable: true),
                    OpenedByName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ClosedAtUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ClosedBy = table.Column<long>(type: "bigint", nullable: true),
                    ClosedByName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Decision = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BanReports", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BanReportVotes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ReportId = table.Column<int>(type: "integer", nullable: false),
                    VoterId = table.Column<long>(type: "bigint", nullable: false),
                    InFavor = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ChangedAtUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    AnnulledAtUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    AnnulledBy = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BanReportVotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BanReportVotes_BanReports_ReportId",
                        column: x => x.ReportId,
                        principalTable: "BanReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BanReports_OpenCommunityId",
                table: "BanReports",
                column: "OpenCommunityId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BanReports_RequestedBy_Status",
                table: "BanReports",
                columns: new[] { "RequestedBy", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_BanReports_Status_CreatedAtUtc",
                table: "BanReports",
                columns: new[] { "Status", "CreatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_BanReportVotes_ReportId_VoterId",
                table: "BanReportVotes",
                columns: new[] { "ReportId", "VoterId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BanReportVotes");

            migrationBuilder.DropTable(
                name: "BanReports");

            migrationBuilder.Sql(@"DELETE FROM ""Bans"" WHERE ""Scopes"" % 2 = 0");

            migrationBuilder.DropColumn(
                name: "CaptainsPaused",
                table: "Championships");

            migrationBuilder.DropColumn(
                name: "ReportId",
                table: "Bans");

            migrationBuilder.DropColumn(
                name: "Scopes",
                table: "Bans");
        }
    }
}
