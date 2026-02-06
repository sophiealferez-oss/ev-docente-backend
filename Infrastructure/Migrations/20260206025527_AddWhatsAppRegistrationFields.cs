using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddWhatsAppRegistrationFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "registration_document",
                table: "whatsapp_conversations",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "registration_full_name",
                table: "whatsapp_conversations",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "registration_module_subject_id",
                table: "whatsapp_conversations",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "registration_program_name",
                table: "whatsapp_conversations",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "registration_subject_name",
                table: "whatsapp_conversations",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "registration_document",
                table: "whatsapp_conversations");

            migrationBuilder.DropColumn(
                name: "registration_full_name",
                table: "whatsapp_conversations");

            migrationBuilder.DropColumn(
                name: "registration_module_subject_id",
                table: "whatsapp_conversations");

            migrationBuilder.DropColumn(
                name: "registration_program_name",
                table: "whatsapp_conversations");

            migrationBuilder.DropColumn(
                name: "registration_subject_name",
                table: "whatsapp_conversations");
        }
    }
}
