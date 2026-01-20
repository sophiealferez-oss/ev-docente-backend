using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateStudentEnrollmentToUseStudentShiftId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Eliminar la FK antigua primero
            migrationBuilder.DropForeignKey(
                name: "FK_student_enrollments_shifts_id_shift",
                table: "student_enrollments");

            // Crear StudentShifts que faltan basándose en las combinaciones únicas de (id_student, id_shift)
            // de los student_enrollments existentes que no tienen un StudentShift correspondiente
            migrationBuilder.Sql(@"
                INSERT INTO ""StudentShifts"" (""Id"", ""StudentId"", ""ShiftId"")
                SELECT DISTINCT gen_random_uuid(), se.""id_student"", se.""id_shift""
                FROM ""student_enrollments"" se
                WHERE se.""id_shift"" IS NOT NULL
                  AND se.""id_shift"" != '00000000-0000-0000-0000-000000000000'
                  AND NOT EXISTS (
                      SELECT 1 
                      FROM ""StudentShifts"" ss 
                      WHERE ss.""StudentId"" = se.""id_student"" 
                        AND ss.""ShiftId"" = se.""id_shift""
                  )
                  AND EXISTS (SELECT 1 FROM ""students"" s WHERE s.""id_student"" = se.""id_student"" AND s.""is_deleted"" = false)
                  AND EXISTS (SELECT 1 FROM ""shifts"" sh WHERE sh.""id_shift"" = se.""id_shift"");");

            // Agregar una columna temporal para almacenar el nuevo id_student_shift
            migrationBuilder.AddColumn<Guid>(
                name: "id_student_shift_temp",
                table: "student_enrollments",
                type: "uuid",
                nullable: true);

            // Actualizar la columna temporal con los IDs de StudentShifts correspondientes
            migrationBuilder.Sql(@"
                UPDATE ""student_enrollments"" se
                SET ""id_student_shift_temp"" = ss.""Id""
                FROM ""StudentShifts"" ss
                WHERE se.""id_student"" = ss.""StudentId""
                  AND se.""id_shift"" = ss.""ShiftId""
                  AND se.""id_shift"" IS NOT NULL
                  AND se.""id_shift"" != '00000000-0000-0000-0000-000000000000';");

            // Eliminar la columna antigua y el índice
            migrationBuilder.DropIndex(
                name: "IX_student_enrollments_id_shift",
                table: "student_enrollments");

            migrationBuilder.DropColumn(
                name: "id_shift",
                table: "student_enrollments");

            // Renombrar la columna temporal a id_student_shift
            migrationBuilder.RenameColumn(
                name: "id_student_shift_temp",
                table: "student_enrollments",
                newName: "id_student_shift");

            // Hacer la columna NOT NULL ahora que tiene valores
            migrationBuilder.AlterColumn<Guid>(
                name: "id_student_shift",
                table: "student_enrollments",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            // Crear el índice
            migrationBuilder.CreateIndex(
                name: "IX_student_enrollments_id_student_shift",
                table: "student_enrollments",
                column: "id_student_shift");

            // Agregar la nueva FK
            migrationBuilder.AddForeignKey(
                name: "FK_student_enrollments_StudentShifts_id_student_shift",
                table: "student_enrollments",
                column: "id_student_shift",
                principalTable: "StudentShifts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Eliminar la FK nueva
            migrationBuilder.DropForeignKey(
                name: "FK_student_enrollments_StudentShifts_id_student_shift",
                table: "student_enrollments");

            // Eliminar el índice
            migrationBuilder.DropIndex(
                name: "IX_student_enrollments_id_student_shift",
                table: "student_enrollments");

            // Agregar columna temporal para id_shift
            migrationBuilder.AddColumn<Guid>(
                name: "id_shift_temp",
                table: "student_enrollments",
                type: "uuid",
                nullable: true);

            // Actualizar con los ShiftId de StudentShifts
            migrationBuilder.Sql(@"
                UPDATE ""student_enrollments"" se
                SET ""id_shift_temp"" = ss.""ShiftId""
                FROM ""StudentShifts"" ss
                WHERE se.""id_student_shift"" = ss.""Id"";");

            // Eliminar columna antigua
            migrationBuilder.DropColumn(
                name: "id_student_shift",
                table: "student_enrollments");

            // Renombrar columna temporal
            migrationBuilder.RenameColumn(
                name: "id_shift_temp",
                table: "student_enrollments",
                newName: "id_shift");

            // Hacer NOT NULL
            migrationBuilder.AlterColumn<Guid>(
                name: "id_shift",
                table: "student_enrollments",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            // Crear índice
            migrationBuilder.CreateIndex(
                name: "IX_student_enrollments_id_shift",
                table: "student_enrollments",
                column: "id_shift");

            // Agregar FK antigua
            migrationBuilder.AddForeignKey(
                name: "FK_student_enrollments_shifts_id_shift",
                table: "student_enrollments",
                column: "id_shift",
                principalTable: "shifts",
                principalColumn: "id_shift",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
