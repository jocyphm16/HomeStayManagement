using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NhaTroManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddInvoiceQrAndDetailFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BankAccountHolder",
                table: "SystemSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BankAccountNumber",
                table: "SystemSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BankBin",
                table: "SystemSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OwnerAddress",
                table: "SystemSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OwnerName",
                table: "SystemSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OwnerPhone",
                table: "SystemSettings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InvoiceCode",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "InvoiceDetails",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BankAccountHolder",
                table: "SystemSettings");

            migrationBuilder.DropColumn(
                name: "BankAccountNumber",
                table: "SystemSettings");

            migrationBuilder.DropColumn(
                name: "BankBin",
                table: "SystemSettings");

            migrationBuilder.DropColumn(
                name: "OwnerAddress",
                table: "SystemSettings");

            migrationBuilder.DropColumn(
                name: "OwnerName",
                table: "SystemSettings");

            migrationBuilder.DropColumn(
                name: "OwnerPhone",
                table: "SystemSettings");

            migrationBuilder.DropColumn(
                name: "InvoiceCode",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "InvoiceDetails");
        }
    }
}
