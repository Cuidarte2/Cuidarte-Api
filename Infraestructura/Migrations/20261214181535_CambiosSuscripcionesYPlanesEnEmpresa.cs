using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infraestructura.Migrations
{
    /// <inheritdoc />
    public partial class CambiosSuscripcionesYPlanesEnEmpresa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Empresas_Planes_TipoPlanId",
                table: "Empresas");

            migrationBuilder.DropForeignKey(
                name: "FK_Empresas_Suscripciones_SuscripcionId",
                table: "Empresas");

            migrationBuilder.DropForeignKey(
                name: "FK_Suscripciones_Empresas_EmpresaId1",
                table: "Suscripciones");

            migrationBuilder.DropIndex(
                name: "IX_Suscripciones_EmpresaId1",
                table: "Suscripciones");

            migrationBuilder.DropIndex(
                name: "IX_Empresas_SuscripcionId",
                table: "Empresas");

            migrationBuilder.DropIndex(
                name: "IX_Empresas_TipoPlanId",
                table: "Empresas");

            migrationBuilder.DropColumn(
                name: "EmpresaId1",
                table: "Suscripciones");

            migrationBuilder.DropColumn(
                name: "TipoPlanId",
                table: "Empresas");

            migrationBuilder.AddColumn<string>(
                name: "Descripcion",
                table: "Planes",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HorasDiarias",
                table: "Planes",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Modalidad",
                table: "Planes",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RangoEdad",
                table: "Planes",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TipoAfiliacion",
                table: "Planes",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Suscripciones_EmpresaId",
                table: "Suscripciones",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "UX_Plan_Simulador_Convenio",
                table: "Planes",
                columns: new[] { "EmpresaId", "TipoAfiliacion", "RangoEdad", "HorasDiarias", "Modalidad" },
                unique: true,
                filter: "\"EmpresaId\" IS NOT NULL AND \"TipoAfiliacion\" IS NOT NULL AND NOT \"Eliminado\"");

            migrationBuilder.CreateIndex(
                name: "UX_Plan_Simulador_Generico",
                table: "Planes",
                columns: new[] { "TipoAfiliacion", "RangoEdad", "HorasDiarias", "Modalidad" },
                unique: true,
                filter: "\"EmpresaId\" IS NULL AND \"TipoAfiliacion\" IS NOT NULL AND NOT \"Eliminado\"");

            migrationBuilder.AddForeignKey(
                name: "FK_Planes_Empresas_EmpresaId",
                table: "Planes",
                column: "EmpresaId",
                principalTable: "Empresas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Suscripciones_Empresas_EmpresaId",
                table: "Suscripciones",
                column: "EmpresaId",
                principalTable: "Empresas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Planes_Empresas_EmpresaId",
                table: "Planes");

            migrationBuilder.DropForeignKey(
                name: "FK_Suscripciones_Empresas_EmpresaId",
                table: "Suscripciones");

            migrationBuilder.DropIndex(
                name: "IX_Suscripciones_EmpresaId",
                table: "Suscripciones");

            migrationBuilder.DropIndex(
                name: "UX_Plan_Simulador_Convenio",
                table: "Planes");

            migrationBuilder.DropIndex(
                name: "UX_Plan_Simulador_Generico",
                table: "Planes");

            migrationBuilder.DropColumn(
                name: "Descripcion",
                table: "Planes");

            migrationBuilder.DropColumn(
                name: "HorasDiarias",
                table: "Planes");

            migrationBuilder.DropColumn(
                name: "Modalidad",
                table: "Planes");

            migrationBuilder.DropColumn(
                name: "RangoEdad",
                table: "Planes");

            migrationBuilder.DropColumn(
                name: "TipoAfiliacion",
                table: "Planes");

            migrationBuilder.AddColumn<int>(
                name: "EmpresaId1",
                table: "Suscripciones",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TipoPlanId",
                table: "Empresas",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Suscripciones_EmpresaId1",
                table: "Suscripciones",
                column: "EmpresaId1");

            migrationBuilder.CreateIndex(
                name: "IX_Empresas_SuscripcionId",
                table: "Empresas",
                column: "SuscripcionId");

            migrationBuilder.CreateIndex(
                name: "IX_Empresas_TipoPlanId",
                table: "Empresas",
                column: "TipoPlanId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Empresas_Planes_TipoPlanId",
                table: "Empresas",
                column: "TipoPlanId",
                principalTable: "Planes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Empresas_Suscripciones_SuscripcionId",
                table: "Empresas",
                column: "SuscripcionId",
                principalTable: "Suscripciones",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Suscripciones_Empresas_EmpresaId1",
                table: "Suscripciones",
                column: "EmpresaId1",
                principalTable: "Empresas",
                principalColumn: "Id");
        }
    }
}
