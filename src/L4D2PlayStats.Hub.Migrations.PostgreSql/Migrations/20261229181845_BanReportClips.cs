using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace L4D2PlayStats.Hub.Migrations.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class BanReportClips : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ClipId",
                table: "BanReports",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BanReports_ClipId",
                table: "BanReports",
                column: "ClipId");

            migrationBuilder.AddForeignKey(
                name: "FK_BanReports_Clips_ClipId",
                table: "BanReports",
                column: "ClipId",
                principalTable: "Clips",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BanReports_Clips_ClipId",
                table: "BanReports");

            migrationBuilder.DropIndex(
                name: "IX_BanReports_ClipId",
                table: "BanReports");

            migrationBuilder.DropColumn(
                name: "ClipId",
                table: "BanReports");
        }
    }
}
