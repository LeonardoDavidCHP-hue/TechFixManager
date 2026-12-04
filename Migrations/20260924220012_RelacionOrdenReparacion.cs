using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechFixManager.Migrations
{
    /// <inheritdoc />
    public partial class RelacionOrdenReparacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdOrdenServicio",
                table: "Reparaciones",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reparaciones_IdOrdenServicio",
                table: "Reparaciones",
                column: "IdOrdenServicio");

            migrationBuilder.AddForeignKey(
                name: "FK_Reparaciones_OrdenesServicio_IdOrdenServicio",
                table: "Reparaciones",
                column: "IdOrdenServicio",
                principalTable: "OrdenesServicio",
                principalColumn: "IdOrdenServicio");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reparaciones_OrdenesServicio_IdOrdenServicio",
                table: "Reparaciones");

            migrationBuilder.DropIndex(
                name: "IX_Reparaciones_IdOrdenServicio",
                table: "Reparaciones");

            migrationBuilder.DropColumn(
                name: "IdOrdenServicio",
                table: "Reparaciones");
        }
    }
}
