using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionVeterinaria.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RelacionCitaMedicamento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MedicamentoId",
                table: "CitaVeterinarias",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CitaVeterinarias_MedicamentoId",
                table: "CitaVeterinarias",
                column: "MedicamentoId");

            migrationBuilder.AddForeignKey(
                name: "FK_CitaVeterinarias_Medicamentos_MedicamentoId",
                table: "CitaVeterinarias",
                column: "MedicamentoId",
                principalTable: "Medicamentos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CitaVeterinarias_Medicamentos_MedicamentoId",
                table: "CitaVeterinarias");

            migrationBuilder.DropIndex(
                name: "IX_CitaVeterinarias_MedicamentoId",
                table: "CitaVeterinarias");

            migrationBuilder.DropColumn(
                name: "MedicamentoId",
                table: "CitaVeterinarias");
        }
    }
}
