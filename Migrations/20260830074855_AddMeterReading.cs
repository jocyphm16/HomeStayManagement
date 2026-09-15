using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NhaTroManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddMeterReading : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MeterReadings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContractId = table.Column<int>(type: "int", nullable: false),
                    Period = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ElectricityOld = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ElectricityNew = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WaterOld = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WaterNew = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RecordedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeterReadings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeterReadings_Contracts_ContractId",
                        column: x => x.ContractId,
                        principalTable: "Contracts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MeterReadings_ContractId_Period",
                table: "MeterReadings",
                columns: new[] { "ContractId", "Period" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MeterReadings");
        }
    }
}
