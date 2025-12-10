using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AllowDuplicateProfessorSubjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Eliminar el índice único para permitir duplicados (máximo 2 activos controlado por lógica de negocio)
            migrationBuilder.DropIndex(
                name: "IX_ProfSubject_Professor_ModuleSubject",
                table: "professors_subjects");

            // Crear un índice no único para mantener el rendimiento de las consultas
            migrationBuilder.CreateIndex(
                name: "IX_ProfSubject_Professor_ModuleSubject",
                table: "professors_subjects",
                columns: new[] { "id_professor", "id_module_subject" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Eliminar el índice no único
            migrationBuilder.DropIndex(
                name: "IX_ProfSubject_Professor_ModuleSubject",
                table: "professors_subjects");

            // Restaurar el índice único
            migrationBuilder.CreateIndex(
                name: "IX_ProfSubject_Professor_ModuleSubject",
                table: "professors_subjects",
                columns: new[] { "id_professor", "id_module_subject" },
                unique: true);
        }
    }
}
