using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NhaTroManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddContractRenewalStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RenewalStatus",
                table: "Contracts",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RenewalStatus",
                table: "Contracts");
        }
    }
}
