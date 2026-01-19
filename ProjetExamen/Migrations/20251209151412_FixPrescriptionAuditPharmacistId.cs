using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjetExamen.Migrations
{
    /// <inheritdoc />
    public partial class FixPrescriptionAuditPharmacistId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PrescriptionAudits_Pharmacists_PharmacistId",
                table: "PrescriptionAudits");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "PrescriptionAudits");

            migrationBuilder.AlterColumn<string>(
                name: "PharmacistId",
                table: "PrescriptionAudits",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_PrescriptionAudits_AspNetUsers_PharmacistId",
                table: "PrescriptionAudits",
                column: "PharmacistId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PrescriptionAudits_AspNetUsers_PharmacistId",
                table: "PrescriptionAudits");

            migrationBuilder.AlterColumn<int>(
                name: "PharmacistId",
                table: "PrescriptionAudits",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "PrescriptionAudits",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PrescriptionAudits_Pharmacists_PharmacistId",
                table: "PrescriptionAudits",
                column: "PharmacistId",
                principalTable: "Pharmacists",
                principalColumn: "PharmacistId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
