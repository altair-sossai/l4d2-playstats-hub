using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace L4D2PlayStats.Hub.Migrations.MySql.Migrations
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
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Punishments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MatchId",
                table: "Punishments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UpdatedByCommunityId",
                table: "Punishments",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "Punishments",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "RemovedByCommunityId",
                table: "Punishments",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RemovedAtUtc",
                table: "Punishments",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RemovalReason",
                table: "Punishments",
                type: "varchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.Sql(@"UPDATE `Punishments` p INNER JOIN `Seasons` s ON s.`Id` = p.`SeasonId` SET p.`AppliesAtUtc` = CASE WHEN p.`CreatedAtUtc` >= DATE_ADD(s.`StartsAt`, INTERVAL 1 DAY) AND p.`CreatedAtUtc` < DATE_ADD(s.`EndsAt`, INTERVAL -1 DAY) THEN p.`CreatedAtUtc` ELSE DATE_ADD(s.`StartsAt`, INTERVAL 1 DAY) END");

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
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(@"DELETE FROM `Punishments` WHERE `Status` <> 0");

            migrationBuilder.Sql(@"UPDATE `Punishments` p INNER JOIN `Seasons` s ON s.`StartsAt` <= p.`AppliesAtUtc` AND s.`EndsAt` > p.`AppliesAtUtc` SET p.`SeasonId` = s.`Id`");

            migrationBuilder.Sql(@"DELETE FROM `Punishments` WHERE `SeasonId` NOT IN (SELECT `Id` FROM `Seasons`)");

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
