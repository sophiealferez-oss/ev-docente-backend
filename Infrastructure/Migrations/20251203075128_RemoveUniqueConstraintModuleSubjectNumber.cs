using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUniqueConstraintModuleSubjectNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Eliminar la restricción de unicidad IX_module_subjects_id_module_subject_number
            migrationBuilder.DropIndex(
                name: "IX_module_subjects_id_module_subject_number",
                table: "module_subjects");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Recrear la restricción de unicidad IX_module_subjects_id_module_subject_number
            migrationBuilder.CreateIndex(
                name: "IX_module_subjects_id_module_subject_number",
                table: "module_subjects",
                columns: new[] { "id_module", "subject_number" },
                unique: true);
        }
    }
}
