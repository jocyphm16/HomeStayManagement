using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace NhaTroManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddPropertyAndAccountSecurity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Bảng cấu hình chung trở thành bảng cơ sở: giữ nguyên đơn giá, tài khoản nhận tiền đang có
            migrationBuilder.DropPrimaryKey(name: "PK_SystemSettings", table: "SystemSettings");
            migrationBuilder.RenameTable(name: "SystemSettings", newName: "Properties");
            migrationBuilder.RenameColumn(name: "OwnerAddress", table: "Properties", newName: "Address");
            migrationBuilder.AddPrimaryKey(name: "PK_Properties", table: "Properties", column: "Id");
            migrationBuilder.AddColumn<string>(name: "Name", table: "Properties", type: "text", nullable: false, defaultValue: "Nhà trọ của tôi");
            migrationBuilder.Sql("ALTER TABLE \"Properties\" ALTER COLUMN \"Name\" DROP DEFAULT;");

            migrationBuilder.DropIndex(
                name: "IX_Rooms_RoomCode",
                table: "Rooms");

            migrationBuilder.DropIndex(
                name: "IX_Contracts_RoomId",
                table: "Contracts");

            migrationBuilder.AddColumn<int>(
                name: "FailedLoginCount",
                table: "Users",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "LockedUntil",
                table: "Users",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "MustChangePassword",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "RecoveryCodeHash",
                table: "Users",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecurityStamp",
                table: "Users",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "PropertyId",
                table: "Rooms",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(@"
                -- Mọi phòng đang có thuộc cơ sở đầu tiên
                UPDATE ""Rooms"" SET ""PropertyId"" = (SELECT min(""Id"") FROM ""Properties"");
                ALTER TABLE ""Rooms"" ALTER COLUMN ""PropertyId"" DROP DEFAULT;

                -- Trạng thái phòng từng bị sửa tay (lỗi L8): tính lại theo hợp đồng đang hiệu lực
                UPDATE ""Rooms"" r SET ""Status"" = 1
                WHERE EXISTS (SELECT 1 FROM ""Contracts"" c WHERE c.""RoomId"" = r.""Id"" AND c.""Status"" = 0);
                UPDATE ""Rooms"" r SET ""Status"" = 0
                WHERE r.""Status"" = 1 AND NOT EXISTS (SELECT 1 FROM ""Contracts"" c WHERE c.""RoomId"" = r.""Id"" AND c.""Status"" = 0);

                -- Tài khoản đang có: đổi mật khẩu một lần để nhận mã khôi phục
                UPDATE ""Users"" SET ""MustChangePassword"" = TRUE, ""SecurityStamp"" = md5(random()::text || ""Id"");
                ALTER TABLE ""Users"" ALTER COLUMN ""SecurityStamp"" DROP DEFAULT;
            ");

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_PropertyId_RoomCode",
                table: "Rooms",
                columns: new[] { "PropertyId", "RoomCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_RoomId_Active",
                table: "Contracts",
                column: "RoomId",
                unique: true,
                filter: "\"Status\" = 0");

            migrationBuilder.AddForeignKey(
                name: "FK_Rooms_Properties_PropertyId",
                table: "Rooms",
                column: "PropertyId",
                principalTable: "Properties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rooms_Properties_PropertyId",
                table: "Rooms");

            migrationBuilder.DropIndex(
                name: "IX_Rooms_PropertyId_RoomCode",
                table: "Rooms");

            migrationBuilder.DropIndex(
                name: "IX_Contracts_RoomId_Active",
                table: "Contracts");

            migrationBuilder.DropColumn(
                name: "FailedLoginCount",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "LockedUntil",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "MustChangePassword",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "RecoveryCodeHash",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "SecurityStamp",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PropertyId",
                table: "Rooms");

            migrationBuilder.DropColumn(name: "Name", table: "Properties");
            migrationBuilder.DropPrimaryKey(name: "PK_Properties", table: "Properties");
            migrationBuilder.RenameColumn(name: "Address", table: "Properties", newName: "OwnerAddress");
            migrationBuilder.RenameTable(name: "Properties", newName: "SystemSettings");
            migrationBuilder.AddPrimaryKey(name: "PK_SystemSettings", table: "SystemSettings", column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_RoomCode",
                table: "Rooms",
                column: "RoomCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_RoomId",
                table: "Contracts",
                column: "RoomId");
        }
    }
}
