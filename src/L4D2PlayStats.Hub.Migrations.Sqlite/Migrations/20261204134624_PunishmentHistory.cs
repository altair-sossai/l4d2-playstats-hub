using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace L4D2PlayStats.Hub.Migrations.Sqlite.Migrations
{
    /// <inheritdoc />
    public partial class PunishmentHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Punishments_Seasons_SeasonId",
                table: "Punishments");

            migrationBuilder.DropIndex(
                name: "IX_Punishments_SeasonId_CommunityId",
                table: "Punishments");

            migrationBuilder.AddColumn<DateTime>(
                name: "AppliesAtUtc",
                table: "Punishments",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Punishments",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MatchId",
                table: "Punishments",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UpdatedByCommunityId",
                table: "Punishments",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "Punishments",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "RemovedByCommunityId",
                table: "Punishments",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RemovedAtUtc",
                table: "Punishments",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RemovalReason",
                table: "Punishments",
                type: "TEXT",
                maxLength: 300,
                nullable: true);

            migrationBuilder.Sql(@"UPDATE ""Punishments"" SET ""AppliesAtUtc"" = COALESCE((SELECT CASE WHEN ""Punishments"".""CreatedAtUtc"" >= datetime(s.""StartsAt"", '+1 day') AND ""Punishments"".""CreatedAtUtc"" < datetime(s.""EndsAt"", '-1 day') THEN ""Punishments"".""CreatedAtUtc"" ELSE datetime(s.""StartsAt"", '+1 day') END FROM ""Seasons"" s WHERE s.""Id"" = ""Punishments"".""SeasonId""), ""Punishments"".""CreatedAtUtc"")");

            migrationBuilder.DropColumn(
                name: "SeasonId",
                table: "Punishments");

            migrationBuilder.CreateIndex(
                name: "IX_Punishments_CommunityId_AppliesAtUtc",
                table: "Punishments",
                columns: new[] { "CommunityId", "AppliesAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Punishments_MatchId",
                table: "Punishments",
                column: "MatchId");

            migrationBuilder.CreateIndex(
                name: "IX_Punishments_Status_AppliesAtUtc",
                table: "Punishments",
                columns: new[] { "Status", "AppliesAtUtc" });

            migrationBuilder.AddForeignKey(
                name: "FK_Punishments_Matches_MatchId",
                table: "Punishments",
                column: "MatchId",
                principalTable: "Matches",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Punishments_Matches_MatchId",
                table: "Punishments");

            migrationBuilder.DropIndex(
                name: "IX_Punishments_CommunityId_AppliesAtUtc",
                table: "Punishments");

            migrationBuilder.DropIndex(
                name: "IX_Punishments_MatchId",
                table: "Punishments");

            migrationBuilder.DropIndex(
                name: "IX_Punishments_Status_AppliesAtUtc",
                table: "Punishments");

            migrationBuilder.AddColumn<int>(
                name: "SeasonId",
                table: "Punishments",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(@"DELETE FROM ""Punishments"" WHERE ""Status"" <> 0");

            migrationBuilder.Sql(@"UPDATE ""Punishments"" SET ""SeasonId"" = COALESCE((SELECT s.""Id"" FROM ""Seasons"" s WHERE s.""StartsAt"" <= ""Punishments"".""AppliesAtUtc"" AND s.""EndsAt"" > ""Punishments"".""AppliesAtUtc""), 0)");

            migrationBuilder.Sql(@"DELETE FROM ""Punishments"" WHERE ""SeasonId"" NOT IN (SELECT ""Id"" FROM ""Seasons"")");

            migrationBuilder.DropColumn(
                name: "AppliesAtUtc",
                table: "Punishments");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Punishments");

            migrationBuilder.DropColumn(
                name: "MatchId",
                table: "Punishments");

            migrationBuilder.DropColumn(
                name: "UpdatedByCommunityId",
                table: "Punishments");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "Punishments");

            migrationBuilder.DropColumn(
                name: "RemovedByCommunityId",
                table: "Punishments");

            migrationBuilder.DropColumn(
                name: "RemovedAtUtc",
                table: "Punishments");

            migrationBuilder.DropColumn(
                name: "RemovalReason",
                table: "Punishments");

            migrationBuilder.CreateIndex(
                name: "IX_Punishments_SeasonId_CommunityId",
                table: "Punishments",
                columns: new[] { "SeasonId", "CommunityId" });

            migrationBuilder.AddForeignKey(
                name: "FK_Punishments_Seasons_SeasonId",
                table: "Punishments",
                column: "SeasonId",
                principalTable: "Seasons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
