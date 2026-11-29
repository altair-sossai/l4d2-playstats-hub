using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace L4D2PlayStats.Hub.Migrations.Sqlite.Migrations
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
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ReportId",
                table: "Bans",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Scopes",
                table: "Bans",
                type: "INTEGER",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.Sql(@"INSERT INTO ""Bans"" (""CommunityId"", ""Name"", ""Reason"", ""Scopes"", ""Source"", ""CreatedByCommunityId"", ""CreatedByName"", ""CreatedAtUtc"", ""UpdatedAtUtc"", ""Attempts"") SELECT ""CommunityId"", ""Name"", ""Reason"", 2, 0, ""CreatedByCommunityId"", ""CreatedByName"", ""CreatedAtUtc"", ""UpdatedAtUtc"", 0 FROM ""ChatBans""");

            migrationBuilder.Sql(@"INSERT INTO ""Bans"" (""CommunityId"", ""Name"", ""Scopes"", ""Source"", ""CreatedByCommunityId"", ""CreatedAtUtc"", ""Attempts"") SELECT v.""CommunityId"", p.""Name"", 4, 0, v.""BlockedBy"", v.""BlockedAtUtc"", 0 FROM ""CommunityVoterBlock"" v LEFT JOIN ""PlayerProfiles"" p ON p.""CommunityId"" = v.""CommunityId""");

            migrationBuilder.CreateTable(
                name: "BanReports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CommunityId = table.Column<long>(type: "INTEGER", nullable: false),
                    OpenCommunityId = table.Column<long>(type: "INTEGER", nullable: true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Reason = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    RequestedBy = table.Column<long>(type: "INTEGER", nullable: false),
                    RequestedByName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    PublishedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Scopes = table.Column<int>(type: "INTEGER", nullable: false),
                    BanMinutes = table.Column<int>(type: "INTEGER", nullable: true),
                    BanEndsAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    BanReason = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    VotingStartedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    VotingEndsAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    VotingPausedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    VotingClosedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    MinimumVotes = table.Column<int>(type: "INTEGER", nullable: false),
                    MinimumPercent = table.Column<int>(type: "INTEGER", nullable: false),
                    OpenedBy = table.Column<long>(type: "INTEGER", nullable: true),
                    OpenedByName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    ClosedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ClosedBy = table.Column<long>(type: "INTEGER", nullable: true),
                    ClosedByName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Decision = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BanReports", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BanReportVotes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ReportId = table.Column<int>(type: "INTEGER", nullable: false),
                    VoterId = table.Column<long>(type: "INTEGER", nullable: false),
                    InFavor = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ChangedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    AnnulledAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    AnnulledBy = table.Column<long>(type: "INTEGER", nullable: true)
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
