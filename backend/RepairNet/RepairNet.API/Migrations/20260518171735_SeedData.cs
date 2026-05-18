using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RepairNet.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "UnitNumber",
                table: "Unit",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.InsertData(
                table: "IssueType",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Water, pipes and leaks", "Plumbing" },
                    { 2, "Wiring, outlets and lighting", "Electrical" },
                    { 3, "Heating and cooling", "HVAC" },
                    { 4, "General maintenance", "General" }
                });

            migrationBuilder.InsertData(
                table: "Priority",
                columns: new[] { "Id", "Color", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, "#6c757d", "Low", 1 },
                    { 2, "#ffc107", "Medium", 2 },
                    { 3, "#dc3545", "High", 3 }
                });

            migrationBuilder.InsertData(
                table: "Role",
                columns: new[] { "RoleId", "Name" },
                values: new object[,]
                {
                    { 1, "Manager" },
                    { 2, "Tenant" }
                });

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "Id", "CreatedAt", "DefaultBuildingId", "Email", "FirstName", "LastName", "PasswordHash", "PhoneNumber", "ProfilImagePath", "RoleId", "Status" },
                values: new object[] { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "manager@repairnet.local", "Default", "Manager", "SEED_PLACEHOLDER_HASH", 0, (byte)0, 1, true });

            migrationBuilder.InsertData(
                table: "Building",
                columns: new[] { "Id", "Address", "City", "CreatedAt", "ManagerId", "Name", "YearBuilt", "ZipCode" },
                values: new object[,]
                {
                    { 1, "123 Main St", "Springfield", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Sunset Apartments", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 10001 },
                    { 2, "45 Oak Ave", "Springfield", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Maple Court", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 10002 }
                });

            migrationBuilder.InsertData(
                table: "Unit",
                columns: new[] { "Id", "Area", "BuildingId", "Floor", "OccupantId", "OwnerId", "UnitNumber" },
                values: new object[,]
                {
                    { 1, 55.5m, 1, 1, 1, 1, 101 },
                    { 2, 60.0m, 1, 1, 1, 1, 102 },
                    { 3, 75.0m, 2, 2, 1, 1, 201 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "IssueType",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "IssueType",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "IssueType",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "IssueType",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Priority",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Priority",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Priority",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Role",
                keyColumn: "RoleId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Unit",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Unit",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Unit",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Building",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Building",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "User",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Role",
                keyColumn: "RoleId",
                keyValue: 1);

            migrationBuilder.AlterColumn<int>(
                name: "UnitNumber",
                table: "Unit",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
