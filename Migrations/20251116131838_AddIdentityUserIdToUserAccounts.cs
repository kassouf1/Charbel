using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FurniApp.Migrations
{
    /// <inheritdoc />
    public partial class AddIdentityUserIdToUserAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IdentityUserId",
                table: "UserAccounts",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d46a410f-fbad-47e8-9284-ca3a81e268fc", "AQAAAAIAAYagAAAAEEXQn0EXZupPJKVX8nthDkH7xSwGBj2pOrzS4Tks5eEDsOLYUNLXUKocNPWq+gbyMw==", "47949538-503b-42dd-85ca-bdb097efe02f" });

           
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserAccounts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DropColumn(
                name: "IdentityUserId",
                table: "UserAccounts");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "91855e57-21fa-4f23-b7ee-770408ef1985", "AQAAAAIAAYagAAAAEH8DvuABRkxS9aefinVzEPMunorevfReItzQS8cPLQmaSr9OFqdDgvU16CzuU2CwKw==", "2c4dba09-8c83-44af-b102-58a7948a3052" });
        }
    }
}
