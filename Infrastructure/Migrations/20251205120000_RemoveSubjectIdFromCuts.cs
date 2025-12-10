using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSubjectIdFromCuts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Eliminar la foreign key FK_cuts_subjects_SubjectId
            migrationBuilder.DropForeignKey(
                name: "FK_cuts_subjects_SubjectId",
                table: "cuts");

            // Eliminar el índice IX_cuts_SubjectId
            migrationBuilder.DropIndex(
                name: "IX_cuts_SubjectId",
                table: "cuts");

            // Eliminar la columna SubjectId
            migrationBuilder.DropColumn(
                name: "SubjectId",
                table: "cuts");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Restaurar la columna SubjectId (nullable)
            migrationBuilder.AddColumn<Guid>(
                name: "SubjectId",
                table: "cuts",
                type: "uuid",
                nullable: true);

            // Restaurar el índice
            migrationBuilder.CreateIndex(
                name: "IX_cuts_SubjectId",
                table: "cuts",
                column: "SubjectId");

            // Restaurar la foreign key
            migrationBuilder.AddForeignKey(
                name: "FK_cuts_subjects_SubjectId",
                table: "cuts",
                column: "SubjectId",
                principalTable: "subjects",
                principalColumn: "id_subject");
        }
    }
}

