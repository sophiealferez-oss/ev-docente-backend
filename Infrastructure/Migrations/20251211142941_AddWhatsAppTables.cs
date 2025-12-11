using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddWhatsAppTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "whatsapp_conversations",
                columns: table => new
                {
                    id_whatsapp_conversation = table.Column<Guid>(type: "uuid", nullable: false),
                    phone_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    id_student = table.Column<Guid>(type: "uuid", nullable: true),
                    id_current_evaluation_session = table.Column<Guid>(type: "uuid", nullable: true),
                    state = table.Column<int>(type: "integer", nullable: false),
                    current_question_id = table.Column<Guid>(type: "uuid", nullable: true),
                    current_question_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    question_index = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    total_questions = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    conversation_started_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    last_message_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    meta_window_expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    evaluation_expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_whatsapp_conversations", x => x.id_whatsapp_conversation);
                    table.ForeignKey(
                        name: "FK_whatsapp_conversations_evaluation_sessions_id_current_evalu~",
                        column: x => x.id_current_evaluation_session,
                        principalTable: "evaluation_sessions",
                        principalColumn: "id_evaluation_session",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_whatsapp_conversations_students_id_student",
                        column: x => x.id_student,
                        principalTable: "students",
                        principalColumn: "id_student",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "whatsapp_messages",
                columns: table => new
                {
                    id_whatsapp_message = table.Column<Guid>(type: "uuid", nullable: false),
                    meta_message_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    phone_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    direction = table.Column<int>(type: "integer", nullable: false),
                    type = table.Column<int>(type: "integer", nullable: false),
                    content = table.Column<string>(type: "character varying(4096)", maxLength: 4096, nullable: true),
                    template_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    status = table.Column<int>(type: "integer", nullable: false),
                    error_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    error_message = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    id_student = table.Column<Guid>(type: "uuid", nullable: true),
                    id_evaluation_session = table.Column<Guid>(type: "uuid", nullable: true),
                    retry_count = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    sent_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    delivered_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    read_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_whatsapp_messages", x => x.id_whatsapp_message);
                    table.ForeignKey(
                        name: "FK_whatsapp_messages_evaluation_sessions_id_evaluation_session",
                        column: x => x.id_evaluation_session,
                        principalTable: "evaluation_sessions",
                        principalColumn: "id_evaluation_session",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_whatsapp_messages_students_id_student",
                        column: x => x.id_student,
                        principalTable: "students",
                        principalColumn: "id_student",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_whatsapp_conversations_id_current_evaluation_session",
                table: "whatsapp_conversations",
                column: "id_current_evaluation_session");

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppConversation_LastMessageAt",
                table: "whatsapp_conversations",
                column: "last_message_at");

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppConversation_PhoneNumber_Unique",
                table: "whatsapp_conversations",
                column: "phone_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppConversation_State",
                table: "whatsapp_conversations",
                column: "state");

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppConversation_State_LastMessageAt",
                table: "whatsapp_conversations",
                columns: new[] { "state", "last_message_at" });

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppConversation_StudentId",
                table: "whatsapp_conversations",
                column: "id_student");

            migrationBuilder.CreateIndex(
                name: "IX_whatsapp_messages_id_evaluation_session",
                table: "whatsapp_messages",
                column: "id_evaluation_session");

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppMessage_CreatedAt",
                table: "whatsapp_messages",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppMessage_MetaMessageId",
                table: "whatsapp_messages",
                column: "meta_message_id",
                unique: true,
                filter: "\"meta_message_id\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppMessage_PhoneNumber",
                table: "whatsapp_messages",
                column: "phone_number");

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppMessage_Status",
                table: "whatsapp_messages",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppMessage_Status_RetryCount",
                table: "whatsapp_messages",
                columns: new[] { "status", "retry_count" });

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppMessage_StudentId",
                table: "whatsapp_messages",
                column: "id_student");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "whatsapp_conversations");

            migrationBuilder.DropTable(
                name: "whatsapp_messages");
        }
    }
}
