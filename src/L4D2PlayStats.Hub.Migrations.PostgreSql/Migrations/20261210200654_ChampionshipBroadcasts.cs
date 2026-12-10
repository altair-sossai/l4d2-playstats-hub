using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace L4D2PlayStats.Hub.Migrations.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class ChampionshipBroadcasts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BroadcastMinutesBefore",
                table: "Championships",
                type: "integer",
                nullable: false,
                defaultValue: 30);

            migrationBuilder.CreateTable(
                name: "ChampionshipBroadcasts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ChampionshipId = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Url = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChampionshipBroadcasts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChampionshipBroadcasts_Championships_ChampionshipId",
                        column: x => x.ChampionshipId,
                        principalTable: "Championships",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChampionshipBroadcasts_ChampionshipId_Order",
                table: "ChampionshipBroadcasts",
                columns: new[] { "ChampionshipId", "Order" });

            migrationBuilder.Sql(@"INSERT INTO ""ChampionshipBroadcasts"" (""ChampionshipId"", ""Title"", ""Url"", ""Order"") SELECT ""Id"", CASE WHEN LOWER(""StreamUrl"") LIKE '%twitch.tv%' THEN 'Twitch' WHEN LOWER(""StreamUrl"") LIKE '%youtube.com%' OR LOWER(""StreamUrl"") LIKE '%youtu.be%' THEN 'YouTube' WHEN LOWER(""StreamUrl"") LIKE '%kick.com%' THEN 'Kick' WHEN LOWER(""StreamUrl"") LIKE '%tiktok.com%' THEN 'TikTok' ELSE 'Live stream' END, ""StreamUrl"", 1 FROM ""Championships"" WHERE ""StreamUrl"" IS NOT NULL AND ""StreamUrl"" <> ''");

            migrationBuilder.DropColumn(
                name: "StreamUrl",
                table: "Championships");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BroadcastMinutesBefore",
                table: "Championships");

            migrationBuilder.AddColumn<string>(
                name: "StreamUrl",
                table: "Championships",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.Sql(@"UPDATE ""Championships"" SET ""StreamUrl"" = (SELECT b.""Url"" FROM ""ChampionshipBroadcasts"" b WHERE b.""ChampionshipId"" = ""Championships"".""Id"" ORDER BY b.""Order"", b.""Id"" LIMIT 1)");

            migrationBuilder.DropTable(
                name: "ChampionshipBroadcasts");
        }
    }
}
