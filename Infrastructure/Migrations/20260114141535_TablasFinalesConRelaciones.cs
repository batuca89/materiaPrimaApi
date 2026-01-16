using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class TablasFinalesConRelaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence<int>(
                name: "SecuenciaCodPuntoMuestro");

            migrationBuilder.CreateTable(
                name: "punto_muestro",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    cod_punto_muestreo = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR SecuenciaCodPuntoMuestro"),
                    nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    activo = table.Column<bool>(type: "bit", nullable: true),
                    fecha_carga = table.Column<DateTime>(type: "datetime2", nullable: true),
                    usuario_carga = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_punto_muestro", x => x.id);
                    table.UniqueConstraint("AK_punto_muestro_cod_punto_muestreo", x => x.cod_punto_muestreo);
                });

            migrationBuilder.CreateTable(
                name: "registro_analisis",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    cod_analisis = table.Column<int>(type: "int", nullable: false),
                    fecha = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    cod_proveedor = table.Column<int>(type: "int", nullable: false),
                    cod_finca = table.Column<int>(type: "int", nullable: false),
                    cod_variedad = table.Column<int>(type: "int", nullable: false),
                    usuario = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    clasificacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    hora_muestro = table.Column<TimeOnly>(type: "time", nullable: false),
                    cod_punto_muestreo = table.Column<int>(type: "int", nullable: false),
                    dt_toneledas = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    dt_ticket = table.Column<int>(type: "int", nullable: false),
                    s_peso_muestra = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    s_normalidad_br = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    s_ml_gastados = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    j_cantidad_limones = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    j_normalidad_naoh = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    j_bx = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    j_peso_muestra = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    j_vol_gastado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    rj_peso_fruta = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    rj_peso_jugo_pulpa = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    rj_peso_jugo_filtrado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    t_cantidad_limones_total = table.Column<int>(type: "int", nullable: false),
                    t_cantidad_limones_chico = table.Column<int>(type: "int", nullable: false),
                    t_cantidad_limones_mediano = table.Column<int>(type: "int", nullable: false),
                    t_cantidad_limones_grande = table.Column<int>(type: "int", nullable: false),
                    c_cantidad_limones_manchado = table.Column<int>(type: "int", nullable: false),
                    c_cantidad_limones_blando = table.Column<int>(type: "int", nullable: false),
                    c_cantidad_limones_podrido = table.Column<int>(type: "int", nullable: false),
                    c_cantidad_limones_anomalo = table.Column<int>(type: "int", nullable: false),
                    c_cantidad_limones_ok = table.Column<int>(type: "int", nullable: false),
                    c_promedio_espesor_cascara = table.Column<int>(type: "int", nullable: false),
                    c_color = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    c_silo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    is_molida_dia = table.Column<bool>(type: "bit", nullable: false),
                    c_observaciones = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    activo = table.Column<bool>(type: "bit", nullable: true),
                    fecha_carga = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_registro_analisis", x => x.id);
                    table.ForeignKey(
                        name: "FK_registro_analisis_punto_muestro_cod_punto_muestreo",
                        column: x => x.cod_punto_muestreo,
                        principalTable: "punto_muestro",
                        principalColumn: "cod_punto_muestreo",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_registro_analisis_cod_analisis",
                table: "registro_analisis",
                column: "cod_analisis",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_registro_analisis_cod_punto_muestreo",
                table: "registro_analisis",
                column: "cod_punto_muestreo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "registro_analisis");

            migrationBuilder.DropTable(
                name: "punto_muestro");

            migrationBuilder.DropSequence(
                name: "SecuenciaCodPuntoMuestro");
        }
    }
}
