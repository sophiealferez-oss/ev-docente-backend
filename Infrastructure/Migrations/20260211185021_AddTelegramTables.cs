using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTelegramTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "telegram_conversations",
                columns: table => new
                {
                    id_telegram_conversation = table.Column<Guid>(type: "uuid", nullable: false),
                    chat_id = table.Column<long>(type: "bigint", nullable: false),
                    username = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    first_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    id_student = table.Column<Guid>(type: "uuid", nullable: true),
                    id_current_evaluation_session = table.Column<Guid>(type: "uuid", nullable: true),
                    state = table.Column<int>(type: "integer", nullable: false),
                    current_question_id = table.Column<Guid>(type: "uuid", nullable: true),
                    current_question_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    question_index = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    total_questions = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    conversation_started_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    last_message_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    evaluation_expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    registration_full_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    registration_document = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    registration_module_subject_id = table.Column<Guid>(type: "uuid", nullable: true),
                    registration_subject_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    registration_program_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_telegram_conversations", x => x.id_telegram_conversation);
                    table.ForeignKey(
                        name: "FK_telegram_conversations_evaluation_sessions_id_current_evalu~",
                        column: x => x.id_current_evaluation_session,
                        principalTable: "evaluation_sessions",
                        principalColumn: "id_evaluation_session",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_telegram_conversations_students_id_student",
                        column: x => x.id_student,
                        principalTable: "students",
                        principalColumn: "id_student",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "telegram_messages",
                columns: table => new
                {
                    id_telegram_message = table.Column<Guid>(type: "uuid", nullable: false),
                    telegram_message_id = table.Column<int>(type: "integer", nullable: true),
                    chat_id = table.Column<long>(type: "bigint", nullable: false),
                    direction = table.Column<int>(type: "integer", nullable: false),
                    type = table.Column<int>(type: "integer", nullable: false),
                    content = table.Column<string>(type: "character varying(4096)", maxLength: 4096, nullable: true),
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
                    table.PrimaryKey("PK_telegram_messages", x => x.id_telegram_message);
                    table.ForeignKey(
                        name: "FK_telegram_messages_evaluation_sessions_id_evaluation_session",
                        column: x => x.id_evaluation_session,
                        principalTable: "evaluation_sessions",
                        principalColumn: "id_evaluation_session",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_telegram_messages_students_id_student",
                        column: x => x.id_student,
                        principalTable: "students",
                        principalColumn: "id_student",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_telegram_conversations_id_current_evaluation_session",
                table: "telegram_conversations",
                column: "id_current_evaluation_session");

            migrationBuilder.CreateIndex(
                name: "IX_TelegramConversation_ChatId_Unique",
                table: "telegram_conversations",
                column: "chat_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TelegramConversation_LastMessageAt",
                table: "telegram_conversations",
                column: "last_message_at");

            migrationBuilder.CreateIndex(
                name: "IX_TelegramConversation_State",
                table: "telegram_conversations",
                column: "state");

            migrationBuilder.CreateIndex(
                name: "IX_TelegramConversation_State_LastMessageAt",
                table: "telegram_conversations",
                columns: new[] { "state", "last_message_at" });

            migrationBuilder.CreateIndex(
                name: "IX_TelegramConversation_StudentId",
                table: "telegram_conversations",
                column: "id_student");

            migrationBuilder.CreateIndex(
                name: "IX_telegram_messages_id_evaluation_session",
                table: "telegram_messages",
                column: "id_evaluation_session");

            migrationBuilder.CreateIndex(
                name: "IX_TelegramMessage_ChatId",
                table: "telegram_messages",
                column: "chat_id");

            migrationBuilder.CreateIndex(
                name: "IX_TelegramMessage_CreatedAt",
                table: "telegram_messages",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "IX_TelegramMessage_Status",
                table: "telegram_messages",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_TelegramMessage_StudentId",
                table: "telegram_messages",
                column: "id_student");

            migrationBuilder.CreateIndex(
                name: "IX_TelegramMessage_TelegramMessageId",
                table: "telegram_messages",
                column: "telegram_message_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "telegram_conversations");

            migrationBuilder.DropTable(
                name: "telegram_messages");
        }
    }
}
