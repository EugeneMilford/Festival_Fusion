using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FestivalFusion.API.Migrations.AuthDb
{
    /// <inheritdoc />
    public partial class AddSubscriptionToApplicationUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AvailableTickets",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "SubscriptionEndDate",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SubscriptionStartDate",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "SubscriptionType",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "113",
                columns: new[] { "AvailableTickets", "ConcurrencyStamp", "PasswordHash", "SecurityStamp", "SubscriptionEndDate", "SubscriptionStartDate", "SubscriptionType" },
                values: new object[] { 5, "46197c0c-b3a0-4050-a20c-5a1423b957e1", "AQAAAAIAAYagAAAAEFzcx37Y4ImEl0VjKBD03/WNk8mxcgKU+C0mun/5nNJ3uGw/6zwkhazmNMrTkaWzbw==", "74686d60-d68a-4aec-b40e-a90f60be715e", null, new DateTime(2026, 2, 7, 8, 41, 40, 219, DateTimeKind.Utc).AddTicks(4049), 0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AvailableTickets",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "SubscriptionEndDate",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "SubscriptionStartDate",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "SubscriptionType",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "113",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "aefdb8c0-e096-4f16-9147-a6743a753368", "AQAAAAIAAYagAAAAEDYcN/V4E39zP5MlI3CeGueOp6rOfJKSU5TdlHYUe/ZFinNZrvoHspVs+kImRbn6gg==", "59b8a193-c4de-49e3-a7a5-0a3d7673e934" });
        }
    }
}
