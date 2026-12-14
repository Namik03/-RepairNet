using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RepairNet.API.Migrations
{
    /// <inheritdoc />
    public partial class TenantContractWorkFlow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attachment_Comment_CommentId1",
                table: "Attachment");

            migrationBuilder.DropIndex(
                name: "IX_RequestAssignemnt_RequestId",
                table: "RequestAssignemnt");

            migrationBuilder.DropColumn(
                name: "ProfilImagePath",
                table: "User");

            migrationBuilder.DropColumn(
                name: "WoekOrderId",
                table: "MaterialUsed");

            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "Attachment");

            migrationBuilder.RenameColumn(
                name: "CommentId1",
                table: "Attachment",
                newName: "UploadedById");

            migrationBuilder.RenameIndex(
                name: "IX_Attachment_CommentId1",
                table: "Attachment",
                newName: "IX_Attachment_UploadedById");

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalCost",
                table: "WorkOrder",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "WorkOrder",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "PlannedStart",
                table: "WorkOrder",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "PlannedEnd",
                table: "WorkOrder",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "WorkOrder",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "AssignmentId",
                table: "WorkOrder",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ContractorNotes",
                table: "WorkOrder",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "User",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                table: "User",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "User",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "User",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: false,
                collation: "SQL_Latin1_General_CP1_CI_AS",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "DefaultBuildingId",
                table: "User",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "ProfileImagePath",
                table: "User",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "OwnerId",
                table: "Unit",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "OccupantId",
                table: "Unit",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "RequestAssignemnt",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "RequestAssignemnt",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AlterColumn<decimal>(
                name: "UnitPrice",
                table: "MaterialUsed",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalPrice",
                table: "MaterialUsed",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "Quantity",
                table: "MaterialUsed",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "MaterialUsed",
                type: "nvarchar(160)",
                maxLength: 160,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Unit",
                table: "MaterialUsed",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<int>(
                name: "UnitId",
                table: "MaintenanceRequest",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "MaintenanceRequest",
                type: "nvarchar(160)",
                maxLength: 160,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "MaintenanceRequest",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ClosedAt",
                table: "MaintenanceRequest",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<string>(
                name: "CommonAreaLocation",
                table: "MaintenanceRequest",
                type: "nvarchar(160)",
                maxLength: 160,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "MaintenanceRequest",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "MaintenanceRequest",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<string>(
                name: "Specialization",
                table: "ContractorWorker",
                type: "nvarchar(160)",
                maxLength: 160,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "ContractorWorker",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "ContractorWorker",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Text",
                table: "Comment",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "CommentId",
                table: "Attachment",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "Attachment",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Attachment",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "OriginalName",
                table: "Attachment",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Purpose",
                table: "Attachment",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "SizeBytes",
                table: "Attachment",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "StorageName",
                table: "Attachment",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Notification",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipientId = table.Column<int>(type: "int", nullable: false),
                    RequestId = table.Column<int>(type: "int", nullable: true),
                    Type = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReadAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notification_MaintenanceRequest_RequestId",
                        column: x => x.RequestId,
                        principalTable: "MaintenanceRequest",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Notification_User_RecipientId",
                        column: x => x.RecipientId,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RepairRating",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestId = table.Column<int>(type: "int", nullable: false),
                    RatedById = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false),
                    Feedback = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RepairRating", x => x.Id);
                    table.CheckConstraint("CK_RepairRating_Score", "[Score] BETWEEN 1 AND 5");
                    table.ForeignKey(
                        name: "FK_RepairRating_MaintenanceRequest_RequestId",
                        column: x => x.RequestId,
                        principalTable: "MaintenanceRequest",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RepairRating_User_RatedById",
                        column: x => x.RatedById,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RequestStatusHistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestId = table.Column<int>(type: "int", nullable: false),
                    PreviousStatusId = table.Column<int>(type: "int", nullable: true),
                    NewStatusId = table.Column<int>(type: "int", nullable: false),
                    ChangedById = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestStatusHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RequestStatusHistory_MaintenanceRequest_RequestId",
                        column: x => x.RequestId,
                        principalTable: "MaintenanceRequest",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RequestStatusHistory_RequestStatus_NewStatusId",
                        column: x => x.NewStatusId,
                        principalTable: "RequestStatus",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RequestStatusHistory_RequestStatus_PreviousStatusId",
                        column: x => x.PreviousStatusId,
                        principalTable: "RequestStatus",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RequestStatusHistory_User_ChangedById",
                        column: x => x.ChangedById,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Role",
                columns: new[] { "RoleId", "Name" },
                values: new object[,]
                {
                    { 3, "Contractor" },
                    { 4, "Administrator" }
                });

            migrationBuilder.InsertData(
                table: "Unit",
                columns: new[] { "Id", "Area", "BuildingId", "Floor", "OccupantId", "OwnerId", "UnitNumber" },
                values: new object[] { 4, 58.0m, 1, 1, null, 1, 103 });

            migrationBuilder.UpdateData(
                table: "User",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "PhoneNumber", "ProfileImagePath" },
                values: new object[] { null, null });

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrder_AssignmentId",
                table: "WorkOrder",
                column: "AssignmentId",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_WorkOrder_ActualDates",
                table: "WorkOrder",
                sql: "[ActualEnd] IS NULL OR [ActualStart] IS NULL OR [ActualEnd] >= [ActualStart]");

            migrationBuilder.CreateIndex(
                name: "IX_User_DefaultBuildingId",
                table: "User",
                column: "DefaultBuildingId");

            migrationBuilder.CreateIndex(
                name: "IX_User_Email",
                table: "User",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RequestAssignemnt_ContractorId",
                table: "RequestAssignemnt",
                column: "ContractorId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestAssignemnt_RequestId_IsActive",
                table: "RequestAssignemnt",
                columns: new[] { "RequestId", "IsActive" },
                unique: true,
                filter: "[IsActive] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_RequestAssignemnt_WorkerId",
                table: "RequestAssignemnt",
                column: "WorkerId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_MaterialUsed_Quantity",
                table: "MaterialUsed",
                sql: "[Quantity] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_MaterialUsed_UnitPrice",
                table: "MaterialUsed",
                sql: "[UnitPrice] IS NULL OR [UnitPrice] >= 0");

            migrationBuilder.CreateIndex(
                name: "IX_ContractorWorker_UserId",
                table: "ContractorWorker",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_CommentId",
                table: "Attachment",
                column: "CommentId");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_RecipientId_IsRead_CreatedAt",
                table: "Notification",
                columns: new[] { "RecipientId", "IsRead", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Notification_RequestId",
                table: "Notification",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairRating_RatedById",
                table: "RepairRating",
                column: "RatedById");

            migrationBuilder.CreateIndex(
                name: "IX_RepairRating_RequestId",
                table: "RepairRating",
                column: "RequestId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RequestStatusHistory_ChangedById",
                table: "RequestStatusHistory",
                column: "ChangedById");

            migrationBuilder.CreateIndex(
                name: "IX_RequestStatusHistory_NewStatusId",
                table: "RequestStatusHistory",
                column: "NewStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestStatusHistory_PreviousStatusId",
                table: "RequestStatusHistory",
                column: "PreviousStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestStatusHistory_RequestId",
                table: "RequestStatusHistory",
                column: "RequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_Attachment_Comment_CommentId",
                table: "Attachment",
                column: "CommentId",
                principalTable: "Comment",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Attachment_User_UploadedById",
                table: "Attachment",
                column: "UploadedById",
                principalTable: "User",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ContractorWorker_User_UserId",
                table: "ContractorWorker",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RequestAssignemnt_ContractorWorker_WorkerId",
                table: "RequestAssignemnt",
                column: "WorkerId",
                principalTable: "ContractorWorker",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RequestAssignemnt_Contractor_ContractorId",
                table: "RequestAssignemnt",
                column: "ContractorId",
                principalTable: "Contractor",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_User_Building_DefaultBuildingId",
                table: "User",
                column: "DefaultBuildingId",
                principalTable: "Building",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrder_RequestAssignemnt_AssignmentId",
                table: "WorkOrder",
                column: "AssignmentId",
                principalTable: "RequestAssignemnt",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attachment_Comment_CommentId",
                table: "Attachment");

            migrationBuilder.DropForeignKey(
                name: "FK_Attachment_User_UploadedById",
                table: "Attachment");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractorWorker_User_UserId",
                table: "ContractorWorker");

            migrationBuilder.DropForeignKey(
                name: "FK_RequestAssignemnt_ContractorWorker_WorkerId",
                table: "RequestAssignemnt");

            migrationBuilder.DropForeignKey(
                name: "FK_RequestAssignemnt_Contractor_ContractorId",
                table: "RequestAssignemnt");

            migrationBuilder.DropForeignKey(
                name: "FK_User_Building_DefaultBuildingId",
                table: "User");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrder_RequestAssignemnt_AssignmentId",
                table: "WorkOrder");

            migrationBuilder.DropTable(
                name: "Notification");

            migrationBuilder.DropTable(
                name: "RepairRating");

            migrationBuilder.DropTable(
                name: "RequestStatusHistory");

            migrationBuilder.DropIndex(
                name: "IX_WorkOrder_AssignmentId",
                table: "WorkOrder");

            migrationBuilder.DropCheckConstraint(
                name: "CK_WorkOrder_ActualDates",
                table: "WorkOrder");

            migrationBuilder.DropIndex(
                name: "IX_User_DefaultBuildingId",
                table: "User");

            migrationBuilder.DropIndex(
                name: "IX_User_Email",
                table: "User");

            migrationBuilder.DropIndex(
                name: "IX_RequestAssignemnt_ContractorId",
                table: "RequestAssignemnt");

            migrationBuilder.DropIndex(
                name: "IX_RequestAssignemnt_RequestId_IsActive",
                table: "RequestAssignemnt");

            migrationBuilder.DropIndex(
                name: "IX_RequestAssignemnt_WorkerId",
                table: "RequestAssignemnt");

            migrationBuilder.DropCheckConstraint(
                name: "CK_MaterialUsed_Quantity",
                table: "MaterialUsed");

            migrationBuilder.DropCheckConstraint(
                name: "CK_MaterialUsed_UnitPrice",
                table: "MaterialUsed");

            migrationBuilder.DropIndex(
                name: "IX_ContractorWorker_UserId",
                table: "ContractorWorker");

            migrationBuilder.DropIndex(
                name: "IX_Attachment_CommentId",
                table: "Attachment");

            migrationBuilder.DeleteData(
                table: "Role",
                keyColumn: "RoleId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Role",
                keyColumn: "RoleId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Unit",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DropColumn(
                name: "AssignmentId",
                table: "WorkOrder");

            migrationBuilder.DropColumn(
                name: "ContractorNotes",
                table: "WorkOrder");

            migrationBuilder.DropColumn(
                name: "ProfileImagePath",
                table: "User");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "RequestAssignemnt");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "RequestAssignemnt");

            migrationBuilder.DropColumn(
                name: "Unit",
                table: "MaterialUsed");

            migrationBuilder.DropColumn(
                name: "CommonAreaLocation",
                table: "MaintenanceRequest");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "MaintenanceRequest");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "MaintenanceRequest");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "ContractorWorker");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "Attachment");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Attachment");

            migrationBuilder.DropColumn(
                name: "OriginalName",
                table: "Attachment");

            migrationBuilder.DropColumn(
                name: "Purpose",
                table: "Attachment");

            migrationBuilder.DropColumn(
                name: "SizeBytes",
                table: "Attachment");

            migrationBuilder.DropColumn(
                name: "StorageName",
                table: "Attachment");

            migrationBuilder.RenameColumn(
                name: "UploadedById",
                table: "Attachment",
                newName: "CommentId1");

            migrationBuilder.RenameIndex(
                name: "IX_Attachment_UploadedById",
                table: "Attachment",
                newName: "IX_Attachment_CommentId1");

            migrationBuilder.AlterColumn<int>(
                name: "TotalCost",
                table: "WorkOrder",
                type: "int",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "WorkOrder",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<DateTime>(
                name: "PlannedStart",
                table: "WorkOrder",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "PlannedEnd",
                table: "WorkOrder",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "WorkOrder",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "PhoneNumber",
                table: "User",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                table: "User",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(80)",
                oldMaxLength: 80);

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "User",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(80)",
                oldMaxLength: 80);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "User",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(254)",
                oldMaxLength: 254,
                oldCollation: "SQL_Latin1_General_CP1_CI_AS");

            migrationBuilder.AlterColumn<int>(
                name: "DefaultBuildingId",
                table: "User",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "ProfilImagePath",
                table: "User",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AlterColumn<int>(
                name: "OwnerId",
                table: "Unit",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "OccupantId",
                table: "Unit",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UnitPrice",
                table: "MaterialUsed",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldPrecision: 18,
                oldScale: 2,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TotalPrice",
                table: "MaterialUsed",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "MaterialUsed",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldPrecision: 18,
                oldScale: 3);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "MaterialUsed",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(160)",
                oldMaxLength: 160);

            migrationBuilder.AddColumn<int>(
                name: "WoekOrderId",
                table: "MaterialUsed",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "UnitId",
                table: "MaintenanceRequest",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "MaintenanceRequest",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(160)",
                oldMaxLength: 160);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "MaintenanceRequest",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ClosedAt",
                table: "MaintenanceRequest",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Specialization",
                table: "ContractorWorker",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(160)",
                oldMaxLength: 160);

            migrationBuilder.AlterColumn<int>(
                name: "Phone",
                table: "ContractorWorker",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Text",
                table: "Comment",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<string>(
                name: "CommentId",
                table: "Attachment",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "Attachment",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "User",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "PhoneNumber", "ProfilImagePath" },
                values: new object[] { 0, (byte)0 });

            migrationBuilder.CreateIndex(
                name: "IX_RequestAssignemnt_RequestId",
                table: "RequestAssignemnt",
                column: "RequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_Attachment_Comment_CommentId1",
                table: "Attachment",
                column: "CommentId1",
                principalTable: "Comment",
                principalColumn: "Id");
        }
    }
}
