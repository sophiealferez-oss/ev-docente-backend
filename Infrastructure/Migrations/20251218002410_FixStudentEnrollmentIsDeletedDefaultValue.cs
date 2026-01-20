using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixStudentEnrollmentIsDeletedDefaultValue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Establecer valor por defecto para la columna is_deleted en la tabla student_enrollments
            migrationBuilder.AlterColumn<bool>(
                name: "is_deleted",
                table: "student_enrollments",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Revertir el cambio de valor por defecto
            migrationBuilder.AlterColumn<bool>(
                name: "is_deleted",
                table: "student_enrollments",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: false);
        }
    }
}
