using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserHub.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddUserStatusAndTimestamps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "LastActivityAt",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql("""
                UPDATE [AspNetUsers]
                SET
                    [Status] = CASE
                        WHEN [IsBlocked] = 1 THEN 2
                        WHEN [EmailConfirmed] = 1 THEN 1
                        ELSE 0
                    END,
                    [CreatedAt] = CASE
                        WHEN [CreatedAt] = '0001-01-01T00:00:00.0000000' THEN SYSUTCDATETIME()
                        ELSE [CreatedAt]
                    END;
                """);

            migrationBuilder.DropColumn(
                name: "IsBlocked",
                table: "AspNetUsers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastActivityAt",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<bool>(
                name: "IsBlocked",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
