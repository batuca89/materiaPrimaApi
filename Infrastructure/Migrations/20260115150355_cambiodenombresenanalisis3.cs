using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class cambiodenombresenanalisis3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "j_cantidad_limones",
                table: "registro_analisis",
                newName: "g_peso_muestra");

            migrationBuilder.AddColumn<decimal>(
                name: "g_cantidad_limones",
                table: "registro_analisis",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "g_cantidad_limones",
                table: "registro_analisis");

            migrationBuilder.RenameColumn(
                name: "g_peso_muestra",
                table: "registro_analisis",
                newName: "j_cantidad_limones");
        }
    }
}
