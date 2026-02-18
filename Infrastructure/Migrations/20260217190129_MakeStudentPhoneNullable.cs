using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MakeStudentPhoneNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_students_phone_number",
                table: "students");

            migrationBuilder.AlterColumn<string>(
                name: "phone_number",
                table: "students",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateIndex(
                name: "IX_Student_PhoneNumber_Unique",
                table: "students",
                column: "phone_number",
                unique: true,
                filter: "\"is_deleted\" = false AND \"phone_number\" IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Student_PhoneNumber_Unique",
                table: "students");

            migrationBuilder.AlterColumn<string>(
                name: "phone_number",
                table: "students",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Student_PhoneNumber_Unique",
                table: "students",
                column: "phone_number",
                unique: true,
                filter: "\"is_deleted\" = false");
        }
    }
}
