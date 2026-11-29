using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClinicaVida.Web.Migrations
{
    /// <inheritdoc />
    public partial class MedicosIniciais : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Medicos",
                columns: new[] { "Id", "Crm", "EspecialidadeId", "Nome" },
                values: new object[,]
                {
                    { 1, "SP-100234", 1, "Dra. Helena Braga" },
                    { 2, "SP-118907", 2, "Dr. Paulo Nakano" },
                    { 3, "SP-127450", 3, "Dra. Renata Vasques" },
                    { 4, "SP-133098", 4, "Dr. Caio Bertoldi" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Medicos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Medicos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Medicos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Medicos",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
