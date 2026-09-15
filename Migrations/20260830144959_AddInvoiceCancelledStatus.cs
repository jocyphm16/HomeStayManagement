using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NhaTroManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddInvoiceCancelledStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Invoices_ContractId_Period",
                table: "Invoices");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_ContractId_Period",
                table: "Invoices",
                columns: new[] { "ContractId", "Period" },
                unique: true,
                filter: "[Status] <> 3");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Invoices_ContractId_Period",
                table: "Invoices");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_ContractId_Period",
                table: "Invoices",
                columns: new[] { "ContractId", "Period" },
                unique: true);
        }
    }
}
