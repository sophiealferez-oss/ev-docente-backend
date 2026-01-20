using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SupportMultipleShiftsPerStudent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Añadir las nuevas columnas con valores predeterminados para evitar problemas de FK
            migrationBuilder.AddColumn<Guid>(
                name: "id_shift",
                table: "student_enrollments",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "id_shift",
                table: "evaluation_sessions",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            // Crear la tabla StudentShifts
            migrationBuilder.CreateTable(
                name: "StudentShifts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StudentId = table.Column<Guid>(type: "uuid", nullable: false),
                    ShiftId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentShifts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentShifts_shifts_ShiftId",
                        column: x => x.ShiftId,
                        principalTable: "shifts",
                        principalColumn: "id_shift",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentShifts_students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "students",
                        principalColumn: "id_student",
                        onDelete: ReferentialAction.Cascade);
                });

            // Mover los datos de shift desde la tabla students a student_enrollments
            // Primero, insertamos las relaciones estudiante-turno en la nueva tabla
            migrationBuilder.Sql(@"
                INSERT INTO ""StudentShifts"" (""Id"", ""StudentId"", ""ShiftId"")
                SELECT gen_random_uuid(), ""id_student"", ""id_shift""
                FROM ""students""
                WHERE ""id_shift"" IS NOT NULL
                  AND ""id_shift"" != '00000000-0000-0000-0000-000000000000'
                  AND ""is_deleted"" = false;");

            // Luego, actualizamos las inscripciones estudiantiles con el turno correspondiente
            migrationBuilder.Sql(@"
                UPDATE ""student_enrollments""
                SET ""id_shift"" = s.""id_shift""
                FROM ""students"" s
                WHERE ""student_enrollments"".""id_student"" = s.""id_student""
                  AND s.""id_shift"" IS NOT NULL
                  AND s.""id_shift"" != '00000000-0000-0000-0000-000000000000';");

            // Finalmente, actualizamos las sesiones de evaluación con el turno de la inscripción
            migrationBuilder.Sql(@"
                UPDATE ""evaluation_sessions""
                SET ""id_shift"" = se.""id_shift""
                FROM ""student_enrollments"" se
                WHERE ""evaluation_sessions"".""id_student_enrollment"" = se.""id_enrollment""
                  AND se.""id_shift"" IS NOT NULL
                  AND se.""id_shift"" != '00000000-0000-0000-0000-000000000000';");

            // Crear índices
            migrationBuilder.CreateIndex(
                name: "IX_student_enrollments_id_shift",
                table: "student_enrollments",
                column: "id_shift");

            migrationBuilder.CreateIndex(
                name: "IX_evaluation_sessions_id_shift",
                table: "evaluation_sessions",
                column: "id_shift");

            migrationBuilder.CreateIndex(
                name: "IX_StudentShifts_ShiftId",
                table: "StudentShifts",
                column: "ShiftId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentShifts_StudentId_ShiftId",
                table: "StudentShifts",
                columns: new[] { "StudentId", "ShiftId" },
                unique: true);

            // Eliminar la columna de shift de la tabla students
            migrationBuilder.DropForeignKey(
                name: "FK_students_shifts_id_shift",
                table: "students");

            migrationBuilder.DropIndex(
                name: "IX_students_id_shift",
                table: "students");

            migrationBuilder.DropColumn(
                name: "id_shift",
                table: "students");

            // Agregar las claves foráneas definitivas ahora que los datos están migrados
            migrationBuilder.AddForeignKey(
                name: "FK_evaluation_sessions_shifts_id_shift",
                table: "evaluation_sessions",
                column: "id_shift",
                principalTable: "shifts",
                principalColumn: "id_shift",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_student_enrollments_shifts_id_shift",
                table: "student_enrollments",
                column: "id_shift",
                principalTable: "shifts",
                principalColumn: "id_shift",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_evaluation_sessions_shifts_id_shift",
                table: "evaluation_sessions");

            migrationBuilder.DropForeignKey(
                name: "FK_student_enrollments_shifts_id_shift",
                table: "student_enrollments");

            migrationBuilder.DropTable(
                name: "StudentShifts");

            migrationBuilder.DropIndex(
                name: "IX_student_enrollments_id_shift",
                table: "student_enrollments");

            migrationBuilder.DropIndex(
                name: "IX_evaluation_sessions_id_shift",
                table: "evaluation_sessions");

            migrationBuilder.DropColumn(
                name: "id_shift",
                table: "student_enrollments");

            migrationBuilder.DropColumn(
                name: "id_shift",
                table: "evaluation_sessions");

            migrationBuilder.AddColumn<Guid>(
                name: "id_shift",
                table: "students",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_students_id_shift",
                table: "students",
                column: "id_shift");

            migrationBuilder.AddForeignKey(
                name: "FK_students_shifts_id_shift",
                table: "students",
                column: "id_shift",
                principalTable: "shifts",
                principalColumn: "id_shift",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
