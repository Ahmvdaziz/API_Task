using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Day_02.Migrations
{
    /// <inheritdoc />
    public partial class AddRegisterChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "admin-id",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "b1e86463-6fd5-413b-aa7e-67296df09b06", "AQAAAAIAAYagAAAAEMqK7x0Ox2MvRHSOVfcp0kI/Zaz0kBf3q2aQsWm7RaOf/iFq4HtFevPmCWrTC7cQZQ==", "6c43595d-6d2d-48c5-ad43-d1054b46e814" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "admin-id",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "5613793c-2a93-4694-89ff-78566f61f0df", "AQAAAAIAAYagAAAAEONHqU+dfDBmdF/KRYV0MN8QPIKvW0EPpqELw4nToWHG4KZPNf3XLlRAhRuPYSaFJQ==", "58cec93e-ca86-4bf4-ace1-70bac5c086f5" });
        }
    }
}
