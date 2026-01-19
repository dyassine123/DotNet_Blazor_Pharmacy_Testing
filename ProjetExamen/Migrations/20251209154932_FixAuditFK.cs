using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjetExamen.Migrations
{
    /// <inheritdoc />
    public partial class FixAuditFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PrescriptionAudits_AspNetUsers_PharmacistId",
                table: "PrescriptionAudits");

            migrationBuilder.AlterColumn<int>(
                name: "PharmacistId",
                table: "PrescriptionAudits",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddForeignKey(
                name: "FK_PrescriptionAudits_Pharmacists_PharmacistId",
                table: "PrescriptionAudits",
                column: "PharmacistId",
                principalTable: "Pharmacists",
                principalColumn: "PharmacistId",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PrescriptionAudits_Pharmacists_PharmacistId",
                table: "PrescriptionAudits");

            migrationBuilder.AlterColumn<string>(
                name: "PharmacistId",
                table: "PrescriptionAudits",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PrescriptionAudits_AspNetUsers_PharmacistId",
                table: "PrescriptionAudits",
                column: "PharmacistId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
