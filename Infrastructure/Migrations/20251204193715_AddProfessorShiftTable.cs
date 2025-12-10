using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProfessorShiftTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_professors_shifts_id_shift",
                table: "professors");

            migrationBuilder.RenameColumn(
                name: "id_shift",
                table: "professors",
                newName: "ShiftId");

            migrationBuilder.RenameIndex(
                name: "IX_professors_id_shift",
                table: "professors",
                newName: "IX_professors_ShiftId");

            migrationBuilder.CreateTable(
                name: "professor_shifts",
                columns: table => new
                {
                    id_professor_shift = table.Column<Guid>(type: "uuid", nullable: false),
                    id_professor = table.Column<Guid>(type: "uuid", nullable: false),
                    id_shift = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_professor_shifts", x => x.id_professor_shift);
                    table.ForeignKey(
                        name: "FK_professor_shifts_professors_id_professor",
                        column: x => x.id_professor,
                        principalTable: "professors",
                        principalColumn: "id_professor",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_professor_shifts_shifts_id_shift",
                        column: x => x.id_shift,
                        principalTable: "shifts",
                        principalColumn: "id_shift",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_professor_shifts_id_professor",
                table: "professor_shifts",
                column: "id_professor");

            migrationBuilder.CreateIndex(
                name: "IX_professor_shifts_id_shift",
                table: "professor_shifts",
                column: "id_shift");

            migrationBuilder.AddForeignKey(
                name: "FK_professors_shifts_ShiftId",
                table: "professors",
                column: "ShiftId",
                principalTable: "shifts",
                principalColumn: "id_shift");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_professors_shifts_ShiftId",
                table: "professors");

            migrationBuilder.DropTable(
                name: "professor_shifts");

            migrationBuilder.RenameColumn(
                name: "ShiftId",
                table: "professors",
                newName: "id_shift");

            migrationBuilder.RenameIndex(
                name: "IX_professors_ShiftId",
                table: "professors",
                newName: "IX_professors_id_shift");

            migrationBuilder.AddForeignKey(
                name: "FK_professors_shifts_id_shift",
                table: "professors",
                column: "id_shift",
                principalTable: "shifts",
                principalColumn: "id_shift",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
