using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Typhoon.Workbench.Migrations
{
    public partial class AddAlarmFunction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedDate",
                table: "ToDo",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "EnableAlarm",
                table: "ToDo",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "PlannedDate",
                table: "ToDo",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompletedDate",
                table: "ToDo");

            migrationBuilder.DropColumn(
                name: "EnableAlarm",
                table: "ToDo");

            migrationBuilder.DropColumn(
                name: "PlannedDate",
                table: "ToDo");
        }
    }
}
