using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameStudentEnrollmentSoftDeleteColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Renombrar la columna IsDeleted (mayúsculas) a is_deleted (minúsculas)
            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "student_enrollments",
                newName: "is_deleted");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Revertir el cambio: renombrar de vuelta a mayúsculas
            migrationBuilder.RenameColumn(
                name: "is_deleted",
                table: "student_enrollments",
                newName: "IsDeleted");
        }
    }
}
