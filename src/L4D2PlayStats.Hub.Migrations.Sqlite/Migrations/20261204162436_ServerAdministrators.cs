using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace L4D2PlayStats.Hub.Migrations.Sqlite.Migrations
{
    /// <inheritdoc />
    public partial class ServerAdministrators : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ServerFlags",
                table: "Administrators",
                type: "TEXT",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ServerImmunity",
                table: "Administrators",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "SiteAccess",
                table: "Administrators",
                type: "INTEGER",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "Administrators",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UpdatedByCommunityId",
                table: "Administrators",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedByName",
                table: "Administrators",
                type: "TEXT",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ServerFlags",
                table: "Administrators");

            migrationBuilder.DropColumn(
                name: "ServerImmunity",
                table: "Administrators");

            migrationBuilder.DropColumn(
                name: "SiteAccess",
                table: "Administrators");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "Administrators");

            migrationBuilder.DropColumn(
                name: "UpdatedByCommunityId",
                table: "Administrators");

            migrationBuilder.DropColumn(
                name: "UpdatedByName",
                table: "Administrators");
        }
    }
}
