using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FurniApp.Migrations
{
    /// <inheritdoc />
    public partial class RestoreSnapshotFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "10367ab3-3cc0-4d9b-acb7-0ba08c9a0af2", "AQAAAAIAAYagAAAAEIlHpT01yX9oUht3FJcOs0xAY5Vuf1n+tppcTFcEkHA1hOr/rBB96PqS0N5/gtFMoQ==", "d54041c3-04ff-41d8-96e2-625d3e7326e6" });

            migrationBuilder.UpdateData(
                table: "UserAccounts",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "AQAAAAIAAYagAAAAEIlHpT01yX9oUht3FJcOs0xAY5Vuf1n+tppcTFcEkHA1hOr/rBB96PqS0N5/gtFMoQ==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d46a410f-fbad-47e8-9284-ca3a81e268fc", "AQAAAAIAAYagAAAAEEXQn0EXZupPJKVX8nthDkH7xSwGBj2pOrzS4Tks5eEDsOLYUNLXUKocNPWq+gbyMw==", "47949538-503b-42dd-85ca-bdb097efe02f" });

            migrationBuilder.UpdateData(
                table: "UserAccounts",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "AQAAAAIAAYagAAAAEEXQn0EXZupPJKVX8nthDkH7xSwGBj2pOrzS4Tks5eEDsOLYUNLXUKocNPWq+gbyMw==");
        }
    }
}
