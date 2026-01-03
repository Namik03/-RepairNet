using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RepairNet.API.Migrations
{
    /// <inheritdoc />
    public partial class RequestStatusesUpdated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceRequest_RequestStatuse_StatusId",
                table: "MaintenanceRequest");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RequestStatuse",
                table: "RequestStatuse");

            migrationBuilder.RenameTable(
                name: "RequestStatuse",
                newName: "RequestStatus");

            migrationBuilder.AlterColumn<int>(
                name: "Order",
                table: "RequestStatus",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RequestStatus",
                table: "RequestStatus",
                column: "Id");

            migrationBuilder.InsertData(
                table: "RequestStatus",
                columns: new[] { "Id", "Name", "Order" },
                values: new object[,]
                {
                    { 1, "New", 1 },
                    { 2, "InProgress", 2 },
                    { 3, "Resolved", 3 },
                    { 4, "Rejected", 4 }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceRequest_RequestStatus_StatusId",
                table: "MaintenanceRequest",
                column: "StatusId",
                principalTable: "RequestStatus",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceRequest_RequestStatus_StatusId",
                table: "MaintenanceRequest");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RequestStatus",
                table: "RequestStatus");

            migrationBuilder.DeleteData(
                table: "RequestStatus",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RequestStatus",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "RequestStatus",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "RequestStatus",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.RenameTable(
                name: "RequestStatus",
                newName: "RequestStatuse");

            migrationBuilder.AlterColumn<string>(
                name: "Order",
                table: "RequestStatuse",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RequestStatuse",
                table: "RequestStatuse",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceRequest_RequestStatuse_StatusId",
                table: "MaintenanceRequest",
                column: "StatusId",
                principalTable: "RequestStatuse",
                principalColumn: "Id");
        }
    }
}
