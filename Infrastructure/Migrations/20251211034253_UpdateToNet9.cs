using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateToNet9 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AiUsageLogs_custom_questions_CustomQuestionId",
                table: "AiUsageLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_AiUsageLogs_evaluation_sessions_EvaluationSessionId",
                table: "AiUsageLogs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AiUsageLogs",
                table: "AiUsageLogs");

            migrationBuilder.RenameTable(
                name: "AiUsageLogs",
                newName: "ai_usage_logs");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "student_enrollments",
                newName: "deleted_at");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "professors_subjects",
                newName: "deleted_at");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "evaluation_sessions",
                newName: "deleted_at");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "cuts",
                newName: "status");

            migrationBuilder.RenameColumn(
                name: "FinalizedAt",
                table: "cuts",
                newName: "finalized_at");

            migrationBuilder.RenameColumn(
                name: "ActiveUntil",
                table: "cuts",
                newName: "active_until");

            migrationBuilder.RenameColumn(
                name: "ActiveFrom",
                table: "cuts",
                newName: "active_from");

            migrationBuilder.RenameColumn(
                name: "ActivatedAt",
                table: "cuts",
                newName: "activated_at");

            migrationBuilder.RenameColumn(
                name: "TotalEvaluations",
                table: "cut_summaries",
                newName: "total_evaluations");

            migrationBuilder.RenameColumn(
                name: "AverageScoresByCategoryJson",
                table: "cut_summaries",
                newName: "average_scores_by_category_json");

            migrationBuilder.RenameColumn(
                name: "AverageScore",
                table: "cut_summaries",
                newName: "average_score");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "custom_questions",
                newName: "deleted_at");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "custom_question_answers",
                newName: "deleted_at");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "base_question_answers",
                newName: "deleted_at");

            migrationBuilder.RenameColumn(
                name: "Timestamp",
                table: "ai_usage_logs",
                newName: "timestamp");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "ai_usage_logs",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "TotalTokens",
                table: "ai_usage_logs",
                newName: "total_tokens");

            migrationBuilder.RenameColumn(
                name: "TaskType",
                table: "ai_usage_logs",
                newName: "task_type");

            migrationBuilder.RenameColumn(
                name: "OutputTokens",
                table: "ai_usage_logs",
                newName: "output_tokens");

            migrationBuilder.RenameColumn(
                name: "ModelUsed",
                table: "ai_usage_logs",
                newName: "model_used");

            migrationBuilder.RenameColumn(
                name: "InputTokens",
                table: "ai_usage_logs",
                newName: "input_tokens");

            migrationBuilder.RenameColumn(
                name: "EvaluationSessionId",
                table: "ai_usage_logs",
                newName: "id_evaluation_session");

            migrationBuilder.RenameColumn(
                name: "CustomQuestionId",
                table: "ai_usage_logs",
                newName: "id_custom_question");

            migrationBuilder.RenameColumn(
                name: "CacheWriteTokens",
                table: "ai_usage_logs",
                newName: "cache_write_tokens");

            migrationBuilder.RenameColumn(
                name: "CacheReadTokens",
                table: "ai_usage_logs",
                newName: "cache_read_tokens");

            migrationBuilder.RenameIndex(
                name: "IX_AiUsageLogs_EvaluationSessionId",
                table: "ai_usage_logs",
                newName: "IX_ai_usage_logs_id_evaluation_session");

            migrationBuilder.RenameIndex(
                name: "IX_AiUsageLogs_CustomQuestionId",
                table: "ai_usage_logs",
                newName: "IX_ai_usage_logs_id_custom_question");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ai_usage_logs",
                table: "ai_usage_logs",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_ai_usage_logs_custom_questions_id_custom_question",
                table: "ai_usage_logs",
                column: "id_custom_question",
                principalTable: "custom_questions",
                principalColumn: "id_custom_question",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_ai_usage_logs_evaluation_sessions_id_evaluation_session",
                table: "ai_usage_logs",
                column: "id_evaluation_session",
                principalTable: "evaluation_sessions",
                principalColumn: "id_evaluation_session",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ai_usage_logs_custom_questions_id_custom_question",
                table: "ai_usage_logs");

            migrationBuilder.DropForeignKey(
                name: "FK_ai_usage_logs_evaluation_sessions_id_evaluation_session",
                table: "ai_usage_logs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ai_usage_logs",
                table: "ai_usage_logs");

            migrationBuilder.RenameTable(
                name: "ai_usage_logs",
                newName: "AiUsageLogs");

            migrationBuilder.RenameColumn(
                name: "deleted_at",
                table: "student_enrollments",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "deleted_at",
                table: "professors_subjects",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "deleted_at",
                table: "evaluation_sessions",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "status",
                table: "cuts",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "finalized_at",
                table: "cuts",
                newName: "FinalizedAt");

            migrationBuilder.RenameColumn(
                name: "active_until",
                table: "cuts",
                newName: "ActiveUntil");

            migrationBuilder.RenameColumn(
                name: "active_from",
                table: "cuts",
                newName: "ActiveFrom");

            migrationBuilder.RenameColumn(
                name: "activated_at",
                table: "cuts",
                newName: "ActivatedAt");

            migrationBuilder.RenameColumn(
                name: "total_evaluations",
                table: "cut_summaries",
                newName: "TotalEvaluations");

            migrationBuilder.RenameColumn(
                name: "average_scores_by_category_json",
                table: "cut_summaries",
                newName: "AverageScoresByCategoryJson");

            migrationBuilder.RenameColumn(
                name: "average_score",
                table: "cut_summaries",
                newName: "AverageScore");

            migrationBuilder.RenameColumn(
                name: "deleted_at",
                table: "custom_questions",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "deleted_at",
                table: "custom_question_answers",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "deleted_at",
                table: "base_question_answers",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "timestamp",
                table: "AiUsageLogs",
                newName: "Timestamp");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "AiUsageLogs",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "total_tokens",
                table: "AiUsageLogs",
                newName: "TotalTokens");

            migrationBuilder.RenameColumn(
                name: "task_type",
                table: "AiUsageLogs",
                newName: "TaskType");

            migrationBuilder.RenameColumn(
                name: "output_tokens",
                table: "AiUsageLogs",
                newName: "OutputTokens");

            migrationBuilder.RenameColumn(
                name: "model_used",
                table: "AiUsageLogs",
                newName: "ModelUsed");

            migrationBuilder.RenameColumn(
                name: "input_tokens",
                table: "AiUsageLogs",
                newName: "InputTokens");

            migrationBuilder.RenameColumn(
                name: "id_evaluation_session",
                table: "AiUsageLogs",
                newName: "EvaluationSessionId");

            migrationBuilder.RenameColumn(
                name: "id_custom_question",
                table: "AiUsageLogs",
                newName: "CustomQuestionId");

            migrationBuilder.RenameColumn(
                name: "cache_write_tokens",
                table: "AiUsageLogs",
                newName: "CacheWriteTokens");

            migrationBuilder.RenameColumn(
                name: "cache_read_tokens",
                table: "AiUsageLogs",
                newName: "CacheReadTokens");

            migrationBuilder.RenameIndex(
                name: "IX_ai_usage_logs_id_evaluation_session",
                table: "AiUsageLogs",
                newName: "IX_AiUsageLogs_EvaluationSessionId");

            migrationBuilder.RenameIndex(
                name: "IX_ai_usage_logs_id_custom_question",
                table: "AiUsageLogs",
                newName: "IX_AiUsageLogs_CustomQuestionId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AiUsageLogs",
                table: "AiUsageLogs",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AiUsageLogs_custom_questions_CustomQuestionId",
                table: "AiUsageLogs",
                column: "CustomQuestionId",
                principalTable: "custom_questions",
                principalColumn: "id_custom_question",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_AiUsageLogs_evaluation_sessions_EvaluationSessionId",
                table: "AiUsageLogs",
                column: "EvaluationSessionId",
                principalTable: "evaluation_sessions",
                principalColumn: "id_evaluation_session",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
