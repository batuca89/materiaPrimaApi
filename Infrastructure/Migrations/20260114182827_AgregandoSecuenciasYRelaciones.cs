using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AgregandoSecuenciasYRelaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence<int>(
                name: "SecuenciaCodAnalisis");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fecha",
                table: "registro_analisis",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "cod_analisis",
                table: "registro_analisis",
                type: "int",
                nullable: false,
                defaultValueSql: "NEXT VALUE FOR SecuenciaCodAnalisis",
                oldClrType: typeof(int),
                oldType: "int");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropSequence(
                name: "SecuenciaCodAnalisis");

            migrationBuilder.AlterColumn<string>(
                name: "fecha",
                table: "registro_analisis",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<int>(
                name: "cod_analisis",
                table: "registro_analisis",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValueSql: "NEXT VALUE FOR SecuenciaCodAnalisis");
        }
    }
}
