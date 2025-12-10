using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveShiftIdFromProfessorTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Remove the ShiftId foreign key constraint first
            migrationBuilder.DropForeignKey(
                name: "FK_professors_shifts_ShiftId",
                table: "professors");

            // Remove the ShiftId index
            migrationBuilder.DropIndex(
                name: "IX_professors_ShiftId",
                table: "professors");

            // Remove the ShiftId column from the professors table
            migrationBuilder.DropColumn(
                name: "ShiftId",
                table: "professors");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Add back the ShiftId column
            migrationBuilder.AddColumn<Guid>(
                name: "ShiftId",
                table: "professors",
                type: "uuid",
                nullable: true);

            // Recreate the index
            migrationBuilder.CreateIndex(
                name: "IX_professors_ShiftId",
                table: "professors",
                column: "ShiftId");

            // Recreate the foreign key constraint
            migrationBuilder.AddForeignKey(
                name: "FK_professors_shifts_ShiftId",
                table: "professors",
                column: "ShiftId",
                principalTable: "shifts",
                principalColumn: "id_shift");
        }
    }
}
