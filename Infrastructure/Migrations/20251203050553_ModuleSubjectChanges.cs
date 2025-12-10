using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ModuleSubjectChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_cut_summaries_subjects_id_subject",
                table: "cut_summaries");

            migrationBuilder.DropForeignKey(
                name: "FK_cuts_subjects_id_subject",
                table: "cuts");

            migrationBuilder.DropForeignKey(
                name: "FK_evaluation_sessions_subjects_id_subject",
                table: "evaluation_sessions");

            migrationBuilder.DropForeignKey(
                name: "FK_professors_subjects_subjects_id_subject",
                table: "professors_subjects");

            migrationBuilder.DropForeignKey(
                name: "FK_student_enrollments_subjects_id_subject",
                table: "student_enrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_subject_summaries_subjects_id_subject",
                table: "subject_summaries");

            migrationBuilder.DropIndex(
                name: "IX_ProfSubject_Professor_Subject",
                table: "professors_subjects");

            migrationBuilder.DropIndex(
                name: "IX_cuts_id_subject_cut_number",
                table: "cuts");

            migrationBuilder.RenameColumn(
                name: "id_subject",
                table: "subject_summaries",
                newName: "id_module_subject");

            migrationBuilder.RenameIndex(
                name: "IX_SubjectSummary_Subject_Professor_Module_Program_Period",
                table: "subject_summaries",
                newName: "IX_SubjectSummary_ModuleSubject_Professor_Module_Program_Period");

            migrationBuilder.RenameColumn(
                name: "id_subject",
                table: "student_enrollments",
                newName: "id_module_subject");

            migrationBuilder.RenameIndex(
                name: "IX_student_enrollments_id_subject",
                table: "student_enrollments",
                newName: "IX_student_enrollments_id_module_subject");

            migrationBuilder.RenameColumn(
                name: "id_subject",
                table: "professors_subjects",
                newName: "SubjectId");

            migrationBuilder.RenameIndex(
                name: "IX_professors_subjects_id_subject",
                table: "professors_subjects",
                newName: "IX_professors_subjects_SubjectId");

            migrationBuilder.RenameColumn(
                name: "id_subject",
                table: "evaluation_sessions",
                newName: "id_module_subject");

            migrationBuilder.RenameIndex(
                name: "IX_evaluation_sessions_id_subject",
                table: "evaluation_sessions",
                newName: "IX_evaluation_sessions_id_module_subject");

            migrationBuilder.RenameIndex(
                name: "IX_EvalSession_Student_Subject_Cut_Prof",
                table: "evaluation_sessions",
                newName: "IX_EvalSession_Student_ModuleSubject_Cut_Prof");

            migrationBuilder.RenameColumn(
                name: "id_subject",
                table: "cuts",
                newName: "SubjectId");

            migrationBuilder.RenameColumn(
                name: "id_subject",
                table: "cut_summaries",
                newName: "id_module_subject");

            migrationBuilder.RenameIndex(
                name: "IX_CutSummary_Cut_Professor_Subject_Module_Program_Period",
                table: "cut_summaries",
                newName: "IX_CutSummary_Cut_Professor_ModuleSubject_Module_Program_Period");

            migrationBuilder.RenameIndex(
                name: "IX_cut_summaries_id_subject",
                table: "cut_summaries",
                newName: "IX_cut_summaries_id_module_subject");

            migrationBuilder.AlterColumn<Guid>(
                name: "SubjectId",
                table: "professors_subjects",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<Guid>(
                name: "id_module_subject",
                table: "professors_subjects",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<Guid>(
                name: "SubjectId",
                table: "cuts",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<Guid>(
                name: "id_module_subject",
                table: "cuts",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "module_subjects",
                columns: table => new
                {
                    id_module_subject = table.Column<Guid>(type: "uuid", nullable: false),
                    id_subject = table.Column<Guid>(type: "uuid", nullable: false),
                    id_module = table.Column<Guid>(type: "uuid", nullable: false),
                    subject_number = table.Column<int>(type: "integer", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_module_subjects", x => x.id_module_subject);
                    table.ForeignKey(
                        name: "FK_module_subjects_modules_id_module",
                        column: x => x.id_module,
                        principalTable: "modules",
                        principalColumn: "id_module",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_module_subjects_subjects_id_subject",
                        column: x => x.id_subject,
                        principalTable: "subjects",
                        principalColumn: "id_subject",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_professors_subjects_id_module_subject",
                table: "professors_subjects",
                column: "id_module_subject");

            migrationBuilder.CreateIndex(
                name: "IX_ProfSubject_Professor_ModuleSubject",
                table: "professors_subjects",
                columns: new[] { "id_professor", "id_module_subject" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cuts_id_module_subject_cut_number",
                table: "cuts",
                columns: new[] { "id_module_subject", "cut_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cuts_SubjectId",
                table: "cuts",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_module_subjects_id_module_subject_number",
                table: "module_subjects",
                columns: new[] { "id_module", "subject_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_module_subjects_id_subject",
                table: "module_subjects",
                column: "id_subject");

            migrationBuilder.AddForeignKey(
                name: "FK_cut_summaries_module_subjects_id_module_subject",
                table: "cut_summaries",
                column: "id_module_subject",
                principalTable: "module_subjects",
                principalColumn: "id_module_subject",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_cuts_module_subjects_id_module_subject",
                table: "cuts",
                column: "id_module_subject",
                principalTable: "module_subjects",
                principalColumn: "id_module_subject",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_cuts_subjects_SubjectId",
                table: "cuts",
                column: "SubjectId",
                principalTable: "subjects",
                principalColumn: "id_subject");

            migrationBuilder.AddForeignKey(
                name: "FK_evaluation_sessions_module_subjects_id_module_subject",
                table: "evaluation_sessions",
                column: "id_module_subject",
                principalTable: "module_subjects",
                principalColumn: "id_module_subject",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_professors_subjects_module_subjects_id_module_subject",
                table: "professors_subjects",
                column: "id_module_subject",
                principalTable: "module_subjects",
                principalColumn: "id_module_subject",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_professors_subjects_subjects_SubjectId",
                table: "professors_subjects",
                column: "SubjectId",
                principalTable: "subjects",
                principalColumn: "id_subject");

            migrationBuilder.AddForeignKey(
                name: "FK_student_enrollments_module_subjects_id_module_subject",
                table: "student_enrollments",
                column: "id_module_subject",
                principalTable: "module_subjects",
                principalColumn: "id_module_subject",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_subject_summaries_module_subjects_id_module_subject",
                table: "subject_summaries",
                column: "id_module_subject",
                principalTable: "module_subjects",
                principalColumn: "id_module_subject",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_cut_summaries_module_subjects_id_module_subject",
                table: "cut_summaries");

            migrationBuilder.DropForeignKey(
                name: "FK_cuts_module_subjects_id_module_subject",
                table: "cuts");

            migrationBuilder.DropForeignKey(
                name: "FK_cuts_subjects_SubjectId",
                table: "cuts");

            migrationBuilder.DropForeignKey(
                name: "FK_evaluation_sessions_module_subjects_id_module_subject",
                table: "evaluation_sessions");

            migrationBuilder.DropForeignKey(
                name: "FK_professors_subjects_module_subjects_id_module_subject",
                table: "professors_subjects");

            migrationBuilder.DropForeignKey(
                name: "FK_professors_subjects_subjects_SubjectId",
                table: "professors_subjects");

            migrationBuilder.DropForeignKey(
                name: "FK_student_enrollments_module_subjects_id_module_subject",
                table: "student_enrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_subject_summaries_module_subjects_id_module_subject",
                table: "subject_summaries");

            migrationBuilder.DropTable(
                name: "module_subjects");

            migrationBuilder.DropIndex(
                name: "IX_professors_subjects_id_module_subject",
                table: "professors_subjects");

            migrationBuilder.DropIndex(
                name: "IX_ProfSubject_Professor_ModuleSubject",
                table: "professors_subjects");

            migrationBuilder.DropIndex(
                name: "IX_cuts_id_module_subject_cut_number",
                table: "cuts");

            migrationBuilder.DropIndex(
                name: "IX_cuts_SubjectId",
                table: "cuts");

            migrationBuilder.DropColumn(
                name: "id_module_subject",
                table: "professors_subjects");

            migrationBuilder.DropColumn(
                name: "id_module_subject",
                table: "cuts");

            migrationBuilder.RenameColumn(
                name: "id_module_subject",
                table: "subject_summaries",
                newName: "id_subject");

            migrationBuilder.RenameIndex(
                name: "IX_SubjectSummary_ModuleSubject_Professor_Module_Program_Period",
                table: "subject_summaries",
                newName: "IX_SubjectSummary_Subject_Professor_Module_Program_Period");

            migrationBuilder.RenameColumn(
                name: "id_module_subject",
                table: "student_enrollments",
                newName: "id_subject");

            migrationBuilder.RenameIndex(
                name: "IX_student_enrollments_id_module_subject",
                table: "student_enrollments",
                newName: "IX_student_enrollments_id_subject");

            migrationBuilder.RenameColumn(
                name: "SubjectId",
                table: "professors_subjects",
                newName: "id_subject");

            migrationBuilder.RenameIndex(
                name: "IX_professors_subjects_SubjectId",
                table: "professors_subjects",
                newName: "IX_professors_subjects_id_subject");

            migrationBuilder.RenameColumn(
                name: "id_module_subject",
                table: "evaluation_sessions",
                newName: "id_subject");

            migrationBuilder.RenameIndex(
                name: "IX_evaluation_sessions_id_module_subject",
                table: "evaluation_sessions",
                newName: "IX_evaluation_sessions_id_subject");

            migrationBuilder.RenameIndex(
                name: "IX_EvalSession_Student_ModuleSubject_Cut_Prof",
                table: "evaluation_sessions",
                newName: "IX_EvalSession_Student_Subject_Cut_Prof");

            migrationBuilder.RenameColumn(
                name: "SubjectId",
                table: "cuts",
                newName: "id_subject");

            migrationBuilder.RenameColumn(
                name: "id_module_subject",
                table: "cut_summaries",
                newName: "id_subject");

            migrationBuilder.RenameIndex(
                name: "IX_CutSummary_Cut_Professor_ModuleSubject_Module_Program_Period",
                table: "cut_summaries",
                newName: "IX_CutSummary_Cut_Professor_Subject_Module_Program_Period");

            migrationBuilder.RenameIndex(
                name: "IX_cut_summaries_id_module_subject",
                table: "cut_summaries",
                newName: "IX_cut_summaries_id_subject");

            migrationBuilder.AlterColumn<Guid>(
                name: "id_subject",
                table: "professors_subjects",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "id_subject",
                table: "cuts",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProfSubject_Professor_Subject",
                table: "professors_subjects",
                columns: new[] { "id_professor", "id_subject" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cuts_id_subject_cut_number",
                table: "cuts",
                columns: new[] { "id_subject", "cut_number" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_cut_summaries_subjects_id_subject",
                table: "cut_summaries",
                column: "id_subject",
                principalTable: "subjects",
                principalColumn: "id_subject",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_cuts_subjects_id_subject",
                table: "cuts",
                column: "id_subject",
                principalTable: "subjects",
                principalColumn: "id_subject",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_evaluation_sessions_subjects_id_subject",
                table: "evaluation_sessions",
                column: "id_subject",
                principalTable: "subjects",
                principalColumn: "id_subject",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_professors_subjects_subjects_id_subject",
                table: "professors_subjects",
                column: "id_subject",
                principalTable: "subjects",
                principalColumn: "id_subject",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_student_enrollments_subjects_id_subject",
                table: "student_enrollments",
                column: "id_subject",
                principalTable: "subjects",
                principalColumn: "id_subject",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_subject_summaries_subjects_id_subject",
                table: "subject_summaries",
                column: "id_subject",
                principalTable: "subjects",
                principalColumn: "id_subject",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
