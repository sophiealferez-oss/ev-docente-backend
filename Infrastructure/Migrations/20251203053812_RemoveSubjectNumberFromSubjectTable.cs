using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSubjectNumberFromSubjectTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_subjects_id_module_subject_number",
                table: "subjects");

            migrationBuilder.DropColumn(
                name: "subject_number",
                table: "subjects");

            migrationBuilder.CreateIndex(
                name: "IX_subjects_id_module",
                table: "subjects",
                column: "id_module");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_subjects_id_module",
                table: "subjects");

            migrationBuilder.AddColumn<int>(
                name: "subject_number",
                table: "subjects",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_subjects_id_module_subject_number",
                table: "subjects",
                columns: new[] { "id_module", "subject_number" },
                unique: true);
        }
    }
}
