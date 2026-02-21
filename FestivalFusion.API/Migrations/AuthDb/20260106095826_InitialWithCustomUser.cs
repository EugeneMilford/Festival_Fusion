using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FestivalFusion.API.Migrations.AuthDb
{
    /// <inheritdoc />
    public partial class InitialWithCustomUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "113",
                columns: new[] { "Address", "ConcurrencyStamp", "FirstName", "LastName", "PasswordHash", "SecurityStamp" },
                values: new object[] { "System", "aefdb8c0-e096-4f16-9147-a6743a753368", "Admin", "User", "AQAAAAIAAYagAAAAEDYcN/V4E39zP5MlI3CeGueOp6rOfJKSU5TdlHYUe/ZFinNZrvoHspVs+kImRbn6gg==", "59b8a193-c4de-49e3-a7a5-0a3d7673e934" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "113",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "0dbbb33d-64dd-4687-9c07-e62f3a5a7e8a", "AQAAAAIAAYagAAAAEAULxiaU7kTuhpKDXLDvlFtrkArzADXYei7pu1+iQg37ZP0bScnvVCzSnpos/cgtGA==", "9aa1f13a-9366-4f65-a3d6-c723fa096709" });
        }
    }
}
