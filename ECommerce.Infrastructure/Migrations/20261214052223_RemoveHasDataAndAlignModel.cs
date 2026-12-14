using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ECommerce.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveHasDataAndAlignModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("21dbb3c4-00b7-42ed-aa0a-94b50ef47a9d"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("66bc6484-ab57-42dd-bbf0-6e5a4515548c"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("d4d0143e-c68f-401d-b3a6-b3106cc618e3"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("14a6e9d0-6c83-44fa-9019-60ebf5f525ae"));

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_Email",
                table: "Users");

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { new Guid("21dbb3c4-00b7-42ed-aa0a-94b50ef47a9d"), new Guid("337bbf57-e7b7-43ea-9982-3af938953a7a"), new DateTime(2026, 5, 30, 4, 20, 55, 879, DateTimeKind.Utc).AddTicks(5679), "Laptop gaming i7", "Laptop Dell", 1200.99m, 15 },
                    { new Guid("66bc6484-ab57-42dd-bbf0-6e5a4515548c"), new Guid("d16bc36d-e5e9-4f0a-b38a-8a365c158d0c"), new DateTime(2026, 5, 30, 4, 20, 55, 879, DateTimeKind.Utc).AddTicks(5701), "Casco integral", "Casco Moto", 85.50m, 25 },
                    { new Guid("d4d0143e-c68f-401d-b3a6-b3106cc618e3"), new Guid("1b3693f0-4237-4aec-9094-51e782045574"), new DateTime(2026, 5, 30, 4, 20, 55, 879, DateTimeKind.Utc).AddTicks(5685), "Celular Apple", "Iphone 15", 899.99m, 8 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "Name", "PasswordHash", "Role" },
                values: new object[] { new Guid("14a6e9d0-6c83-44fa-9019-60ebf5f525ae"), new DateTime(2026, 5, 30, 4, 20, 55, 879, DateTimeKind.Utc).AddTicks(5925), "admin@ecommerce.com", "Admin", "$2a$11$DAM4Q7MqUKQ8eZMhcRwdTOanf8tG5c2RYD4EiFnbZMwZUr1926Qlm", "Admin" });
        }
    }
}
