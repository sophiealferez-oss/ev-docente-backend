using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "base_questions",
                columns: table => new
                {
                    id_base_question = table.Column<Guid>(type: "uuid", nullable: false),
                    statement = table.Column<string>(type: "text", nullable: false),
                    order = table.Column<int>(type: "integer", nullable: false),
                    question_type = table.Column<int>(type: "integer", nullable: false),
                    cut_number = table.Column<int>(type: "integer", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_base_questions", x => x.id_base_question);
                });

            migrationBuilder.CreateTable(
                name: "program_types",
                columns: table => new
                {
                    id_program_type = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_program_types", x => x.id_program_type);
                });

            migrationBuilder.CreateTable(
                name: "shifts",
                columns: table => new
                {
                    id_shift = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_shifts", x => x.id_shift);
                });

            migrationBuilder.CreateTable(
                name: "programs",
                columns: table => new
                {
                    id_program = table.Column<Guid>(type: "uuid", nullable: false),
                    id_program_type = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    total_periods = table.Column<int>(type: "integer", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_programs", x => x.id_program);
                    table.ForeignKey(
                        name: "FK_programs_program_types_id_program_type",
                        column: x => x.id_program_type,
                        principalTable: "program_types",
                        principalColumn: "id_program_type",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "professors",
                columns: table => new
                {
                    id_professor = table.Column<Guid>(type: "uuid", nullable: false),
                    id_shift = table.Column<Guid>(type: "uuid", nullable: true),
                    full_name = table.Column<string>(type: "text", nullable: true),
                    document = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_professors", x => x.id_professor);
                    table.ForeignKey(
                        name: "FK_professors_shifts_id_shift",
                        column: x => x.id_shift,
                        principalTable: "shifts",
                        principalColumn: "id_shift",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "students",
                columns: table => new
                {
                    id_student = table.Column<Guid>(type: "uuid", nullable: false),
                    id_shift = table.Column<Guid>(type: "uuid", nullable: false),
                    document = table.Column<string>(type: "text", nullable: false),
                    phone_number = table.Column<string>(type: "text", nullable: false),
                    full_name = table.Column<string>(type: "text", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_students", x => x.id_student);
                    table.ForeignKey(
                        name: "FK_students_shifts_id_shift",
                        column: x => x.id_shift,
                        principalTable: "shifts",
                        principalColumn: "id_shift",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "periods",
                columns: table => new
                {
                    id_period = table.Column<Guid>(type: "uuid", nullable: false),
                    id_program = table.Column<Guid>(type: "uuid", nullable: false),
                    period_number = table.Column<int>(type: "integer", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_periods", x => x.id_period);
                    table.ForeignKey(
                        name: "FK_periods_programs_id_program",
                        column: x => x.id_program,
                        principalTable: "programs",
                        principalColumn: "id_program",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "modules",
                columns: table => new
                {
                    id_module = table.Column<Guid>(type: "uuid", nullable: false),
                    id_period = table.Column<Guid>(type: "uuid", nullable: false),
                    module_number = table.Column<int>(type: "integer", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_modules", x => x.id_module);
                    table.ForeignKey(
                        name: "FK_modules_periods_id_period",
                        column: x => x.id_period,
                        principalTable: "periods",
                        principalColumn: "id_period",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "subjects",
                columns: table => new
                {
                    id_subject = table.Column<Guid>(type: "uuid", nullable: false),
                    id_module = table.Column<Guid>(type: "uuid", nullable: false),
                    subject_number = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "text", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_subjects", x => x.id_subject);
                    table.ForeignKey(
                        name: "FK_subjects_modules_id_module",
                        column: x => x.id_module,
                        principalTable: "modules",
                        principalColumn: "id_module",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "cuts",
                columns: table => new
                {
                    id_cut = table.Column<Guid>(type: "uuid", nullable: false),
                    id_subject = table.Column<Guid>(type: "uuid", nullable: false),
                    cut_number = table.Column<int>(type: "integer", nullable: false),
                    duration_in_days = table.Column<int>(type: "integer", nullable: false, defaultValue: 7),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    ActiveFrom = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ActiveUntil = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ActivatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FinalizedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cuts", x => x.id_cut);
                    table.ForeignKey(
                        name: "FK_cuts_subjects_id_subject",
                        column: x => x.id_subject,
                        principalTable: "subjects",
                        principalColumn: "id_subject",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "professors_subjects",
                columns: table => new
                {
                    id_professor_subject = table.Column<Guid>(type: "uuid", nullable: false),
                    id_professor = table.Column<Guid>(type: "uuid", nullable: false),
                    id_subject = table.Column<Guid>(type: "uuid", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_professors_subjects", x => x.id_professor_subject);
                    table.ForeignKey(
                        name: "FK_professors_subjects_professors_id_professor",
                        column: x => x.id_professor,
                        principalTable: "professors",
                        principalColumn: "id_professor",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_professors_subjects_subjects_id_subject",
                        column: x => x.id_subject,
                        principalTable: "subjects",
                        principalColumn: "id_subject",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "student_enrollments",
                columns: table => new
                {
                    id_enrollment = table.Column<Guid>(type: "uuid", nullable: false),
                    id_student = table.Column<Guid>(type: "uuid", nullable: false),
                    id_program = table.Column<Guid>(type: "uuid", nullable: false),
                    id_period = table.Column<Guid>(type: "uuid", nullable: false),
                    id_module = table.Column<Guid>(type: "uuid", nullable: false),
                    id_subject = table.Column<Guid>(type: "uuid", nullable: true),
                    enrolled_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_student_enrollments", x => x.id_enrollment);
                    table.ForeignKey(
                        name: "FK_student_enrollments_modules_id_module",
                        column: x => x.id_module,
                        principalTable: "modules",
                        principalColumn: "id_module",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_student_enrollments_periods_id_period",
                        column: x => x.id_period,
                        principalTable: "periods",
                        principalColumn: "id_period",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_student_enrollments_programs_id_program",
                        column: x => x.id_program,
                        principalTable: "programs",
                        principalColumn: "id_program",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_student_enrollments_students_id_student",
                        column: x => x.id_student,
                        principalTable: "students",
                        principalColumn: "id_student",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_student_enrollments_subjects_id_subject",
                        column: x => x.id_subject,
                        principalTable: "subjects",
                        principalColumn: "id_subject",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "cut_summaries",
                columns: table => new
                {
                    id_cut_summary = table.Column<Guid>(type: "uuid", nullable: false),
                    id_cut = table.Column<Guid>(type: "uuid", nullable: false),
                    id_professor = table.Column<Guid>(type: "uuid", nullable: false),
                    id_subject = table.Column<Guid>(type: "uuid", nullable: false),
                    id_module = table.Column<Guid>(type: "uuid", nullable: false),
                    id_program = table.Column<Guid>(type: "uuid", nullable: false),
                    id_period = table.Column<Guid>(type: "uuid", nullable: false),
                    summary = table.Column<string>(type: "character varying(1500)", maxLength: 1500, nullable: false),
                    total_tokens = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AverageScore = table.Column<decimal>(type: "numeric", nullable: false),
                    TotalEvaluations = table.Column<int>(type: "integer", nullable: false),
                    AverageScoresByCategoryJson = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cut_summaries", x => x.id_cut_summary);
                    table.ForeignKey(
                        name: "FK_cut_summaries_cuts_id_cut",
                        column: x => x.id_cut,
                        principalTable: "cuts",
                        principalColumn: "id_cut",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cut_summaries_modules_id_module",
                        column: x => x.id_module,
                        principalTable: "modules",
                        principalColumn: "id_module",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cut_summaries_periods_id_period",
                        column: x => x.id_period,
                        principalTable: "periods",
                        principalColumn: "id_period",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cut_summaries_professors_id_professor",
                        column: x => x.id_professor,
                        principalTable: "professors",
                        principalColumn: "id_professor",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cut_summaries_programs_id_program",
                        column: x => x.id_program,
                        principalTable: "programs",
                        principalColumn: "id_program",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cut_summaries_subjects_id_subject",
                        column: x => x.id_subject,
                        principalTable: "subjects",
                        principalColumn: "id_subject",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "shift_schedules",
                columns: table => new
                {
                    id_shift_schedule = table.Column<Guid>(type: "uuid", nullable: false),
                    id_shift = table.Column<Guid>(type: "uuid", nullable: false),
                    id_cut = table.Column<Guid>(type: "uuid", nullable: false),
                    subject_order = table.Column<int>(type: "integer", nullable: false),
                    scheduled_date = table.Column<DateTime>(type: "date", nullable: false),
                    class_start_time = table.Column<TimeSpan>(type: "interval", nullable: false),
                    class_end_time = table.Column<TimeSpan>(type: "interval", nullable: false),
                    evaluation_send_minutes_before = table.Column<int>(type: "integer", nullable: false, defaultValue: 10),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    is_closed = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    closed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_shift_schedules", x => x.id_shift_schedule);
                    table.ForeignKey(
                        name: "FK_shift_schedules_cuts_id_cut",
                        column: x => x.id_cut,
                        principalTable: "cuts",
                        principalColumn: "id_cut",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_shift_schedules_shifts_id_shift",
                        column: x => x.id_shift,
                        principalTable: "shifts",
                        principalColumn: "id_shift",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "evaluation_sessions",
                columns: table => new
                {
                    id_evaluation_session = table.Column<Guid>(type: "uuid", nullable: false),
                    id_student_enrollment = table.Column<Guid>(type: "uuid", nullable: false),
                    id_professor_subject = table.Column<Guid>(type: "uuid", nullable: false),
                    id_student = table.Column<Guid>(type: "uuid", nullable: false),
                    id_program = table.Column<Guid>(type: "uuid", nullable: false),
                    id_period = table.Column<Guid>(type: "uuid", nullable: false),
                    id_module = table.Column<Guid>(type: "uuid", nullable: false),
                    id_subject = table.Column<Guid>(type: "uuid", nullable: false),
                    id_cut = table.Column<Guid>(type: "uuid", nullable: false),
                    id_professor = table.Column<Guid>(type: "uuid", nullable: false),
                    registered_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    scheduled_date_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    schedule_expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "SCHEDULED"),
                    summary = table.Column<string>(type: "character varying(800)", maxLength: 800, nullable: true),
                    total_tokens = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_evaluation_sessions", x => x.id_evaluation_session);
                    table.ForeignKey(
                        name: "FK_evaluation_sessions_cuts_id_cut",
                        column: x => x.id_cut,
                        principalTable: "cuts",
                        principalColumn: "id_cut",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_evaluation_sessions_modules_id_module",
                        column: x => x.id_module,
                        principalTable: "modules",
                        principalColumn: "id_module",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_evaluation_sessions_periods_id_period",
                        column: x => x.id_period,
                        principalTable: "periods",
                        principalColumn: "id_period",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_evaluation_sessions_professors_id_professor",
                        column: x => x.id_professor,
                        principalTable: "professors",
                        principalColumn: "id_professor",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_evaluation_sessions_professors_subjects_id_professor_subject",
                        column: x => x.id_professor_subject,
                        principalTable: "professors_subjects",
                        principalColumn: "id_professor_subject",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_evaluation_sessions_programs_id_program",
                        column: x => x.id_program,
                        principalTable: "programs",
                        principalColumn: "id_program",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_evaluation_sessions_student_enrollments_id_student_enrollme~",
                        column: x => x.id_student_enrollment,
                        principalTable: "student_enrollments",
                        principalColumn: "id_enrollment",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_evaluation_sessions_students_id_student",
                        column: x => x.id_student,
                        principalTable: "students",
                        principalColumn: "id_student",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_evaluation_sessions_subjects_id_subject",
                        column: x => x.id_subject,
                        principalTable: "subjects",
                        principalColumn: "id_subject",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "subject_summaries",
                columns: table => new
                {
                    id_subject_summary = table.Column<Guid>(type: "uuid", nullable: false),
                    id_subject = table.Column<Guid>(type: "uuid", nullable: false),
                    id_professor = table.Column<Guid>(type: "uuid", nullable: false),
                    id_module = table.Column<Guid>(type: "uuid", nullable: false),
                    id_program = table.Column<Guid>(type: "uuid", nullable: false),
                    id_period = table.Column<Guid>(type: "uuid", nullable: false),
                    id_cut_summary_1 = table.Column<Guid>(type: "uuid", nullable: true),
                    id_cut_summary_2 = table.Column<Guid>(type: "uuid", nullable: true),
                    id_cut_summary_3 = table.Column<Guid>(type: "uuid", nullable: true),
                    final_summary = table.Column<string>(type: "character varying(1500)", maxLength: 1500, nullable: false),
                    total_tokens = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_subject_summaries", x => x.id_subject_summary);
                    table.ForeignKey(
                        name: "FK_subject_summaries_cut_summaries_id_cut_summary_1",
                        column: x => x.id_cut_summary_1,
                        principalTable: "cut_summaries",
                        principalColumn: "id_cut_summary",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_subject_summaries_cut_summaries_id_cut_summary_2",
                        column: x => x.id_cut_summary_2,
                        principalTable: "cut_summaries",
                        principalColumn: "id_cut_summary",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_subject_summaries_cut_summaries_id_cut_summary_3",
                        column: x => x.id_cut_summary_3,
                        principalTable: "cut_summaries",
                        principalColumn: "id_cut_summary",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_subject_summaries_modules_id_module",
                        column: x => x.id_module,
                        principalTable: "modules",
                        principalColumn: "id_module",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_subject_summaries_periods_id_period",
                        column: x => x.id_period,
                        principalTable: "periods",
                        principalColumn: "id_period",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_subject_summaries_professors_id_professor",
                        column: x => x.id_professor,
                        principalTable: "professors",
                        principalColumn: "id_professor",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_subject_summaries_programs_id_program",
                        column: x => x.id_program,
                        principalTable: "programs",
                        principalColumn: "id_program",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_subject_summaries_subjects_id_subject",
                        column: x => x.id_subject,
                        principalTable: "subjects",
                        principalColumn: "id_subject",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "base_question_answers",
                columns: table => new
                {
                    id_answer_base = table.Column<Guid>(type: "uuid", nullable: false),
                    id_evaluation_session = table.Column<Guid>(type: "uuid", nullable: false),
                    id_base_question = table.Column<Guid>(type: "uuid", nullable: false),
                    score = table.Column<int>(type: "integer", nullable: true),
                    student_answer = table.Column<string>(type: "text", nullable: false),
                    answered_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_base_question_answers", x => x.id_answer_base);
                    table.ForeignKey(
                        name: "FK_base_question_answers_base_questions_id_base_question",
                        column: x => x.id_base_question,
                        principalTable: "base_questions",
                        principalColumn: "id_base_question",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_base_question_answers_evaluation_sessions_id_evaluation_ses~",
                        column: x => x.id_evaluation_session,
                        principalTable: "evaluation_sessions",
                        principalColumn: "id_evaluation_session",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cut_summary_evaluation_sessions",
                columns: table => new
                {
                    id_cut_summary = table.Column<Guid>(type: "uuid", nullable: false),
                    id_evaluation_session = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cut_summary_evaluation_sessions", x => new { x.id_cut_summary, x.id_evaluation_session });
                    table.ForeignKey(
                        name: "FK_cut_summary_evaluation_sessions_cut_summaries_id_cut_summary",
                        column: x => x.id_cut_summary,
                        principalTable: "cut_summaries",
                        principalColumn: "id_cut_summary",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cut_summary_evaluation_sessions_evaluation_sessions_id_eval~",
                        column: x => x.id_evaluation_session,
                        principalTable: "evaluation_sessions",
                        principalColumn: "id_evaluation_session",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "custom_questions",
                columns: table => new
                {
                    id_custom_question = table.Column<Guid>(type: "uuid", nullable: false),
                    id_answer_base = table.Column<Guid>(type: "uuid", nullable: false),
                    id_evaluation_session = table.Column<Guid>(type: "uuid", nullable: false),
                    id_professor = table.Column<Guid>(type: "uuid", nullable: true),
                    statement_custom = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_custom_questions", x => x.id_custom_question);
                    table.ForeignKey(
                        name: "FK_custom_questions_base_question_answers_id_answer_base",
                        column: x => x.id_answer_base,
                        principalTable: "base_question_answers",
                        principalColumn: "id_answer_base",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_custom_questions_evaluation_sessions_id_evaluation_session",
                        column: x => x.id_evaluation_session,
                        principalTable: "evaluation_sessions",
                        principalColumn: "id_evaluation_session",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_custom_questions_professors_id_professor",
                        column: x => x.id_professor,
                        principalTable: "professors",
                        principalColumn: "id_professor",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AiUsageLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EvaluationSessionId = table.Column<Guid>(type: "uuid", nullable: true),
                    CustomQuestionId = table.Column<Guid>(type: "uuid", nullable: true),
                    Timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TaskType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ModelUsed = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    InputTokens = table.Column<int>(type: "integer", nullable: false),
                    OutputTokens = table.Column<int>(type: "integer", nullable: false),
                    CacheReadTokens = table.Column<int>(type: "integer", nullable: false),
                    CacheWriteTokens = table.Column<int>(type: "integer", nullable: false),
                    TotalTokens = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AiUsageLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AiUsageLogs_custom_questions_CustomQuestionId",
                        column: x => x.CustomQuestionId,
                        principalTable: "custom_questions",
                        principalColumn: "id_custom_question",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_AiUsageLogs_evaluation_sessions_EvaluationSessionId",
                        column: x => x.EvaluationSessionId,
                        principalTable: "evaluation_sessions",
                        principalColumn: "id_evaluation_session",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "custom_question_answers",
                columns: table => new
                {
                    id_answer_custom = table.Column<Guid>(type: "uuid", nullable: false),
                    id_evaluation_session = table.Column<Guid>(type: "uuid", nullable: false),
                    id_custom_question = table.Column<Guid>(type: "uuid", nullable: false),
                    student_answer = table.Column<string>(type: "text", nullable: false),
                    answered_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_custom_question_answers", x => x.id_answer_custom);
                    table.ForeignKey(
                        name: "FK_custom_question_answers_custom_questions_id_custom_question",
                        column: x => x.id_custom_question,
                        principalTable: "custom_questions",
                        principalColumn: "id_custom_question",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_custom_question_answers_evaluation_sessions_id_evaluation_s~",
                        column: x => x.id_evaluation_session,
                        principalTable: "evaluation_sessions",
                        principalColumn: "id_evaluation_session",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AiUsageLogs_CustomQuestionId",
                table: "AiUsageLogs",
                column: "CustomQuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_AiUsageLogs_EvaluationSessionId",
                table: "AiUsageLogs",
                column: "EvaluationSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_base_question_answers_id_base_question",
                table: "base_question_answers",
                column: "id_base_question");

            migrationBuilder.CreateIndex(
                name: "IX_BQA_EvalSession_BaseQuestion",
                table: "base_question_answers",
                columns: new[] { "id_evaluation_session", "id_base_question" });

            migrationBuilder.CreateIndex(
                name: "IX_CQA_EvalSession_CustomQuestion",
                table: "custom_question_answers",
                columns: new[] { "id_evaluation_session", "id_custom_question" });

            migrationBuilder.CreateIndex(
                name: "IX_custom_question_answers_id_custom_question",
                table: "custom_question_answers",
                column: "id_custom_question");

            migrationBuilder.CreateIndex(
                name: "IX_custom_questions_id_answer_base",
                table: "custom_questions",
                column: "id_answer_base");

            migrationBuilder.CreateIndex(
                name: "IX_custom_questions_id_evaluation_session",
                table: "custom_questions",
                column: "id_evaluation_session");

            migrationBuilder.CreateIndex(
                name: "IX_custom_questions_id_professor",
                table: "custom_questions",
                column: "id_professor");

            migrationBuilder.CreateIndex(
                name: "IX_cut_summaries_id_module",
                table: "cut_summaries",
                column: "id_module");

            migrationBuilder.CreateIndex(
                name: "IX_cut_summaries_id_period",
                table: "cut_summaries",
                column: "id_period");

            migrationBuilder.CreateIndex(
                name: "IX_cut_summaries_id_professor",
                table: "cut_summaries",
                column: "id_professor");

            migrationBuilder.CreateIndex(
                name: "IX_cut_summaries_id_program",
                table: "cut_summaries",
                column: "id_program");

            migrationBuilder.CreateIndex(
                name: "IX_cut_summaries_id_subject",
                table: "cut_summaries",
                column: "id_subject");

            migrationBuilder.CreateIndex(
                name: "IX_CutSummary_Cut_Professor_Subject_Module_Program_Period",
                table: "cut_summaries",
                columns: new[] { "id_cut", "id_professor", "id_subject", "id_module", "id_program", "id_period" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cut_summary_evaluation_sessions_id_evaluation_session",
                table: "cut_summary_evaluation_sessions",
                column: "id_evaluation_session");

            migrationBuilder.CreateIndex(
                name: "IX_cuts_id_subject_cut_number",
                table: "cuts",
                columns: new[] { "id_subject", "cut_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EvalSession_Student_Subject_Cut_Prof",
                table: "evaluation_sessions",
                columns: new[] { "id_student", "id_subject", "id_cut", "id_professor" });

            migrationBuilder.CreateIndex(
                name: "IX_EvalSession_StudentId",
                table: "evaluation_sessions",
                column: "id_student");

            migrationBuilder.CreateIndex(
                name: "IX_evaluation_sessions_id_cut",
                table: "evaluation_sessions",
                column: "id_cut");

            migrationBuilder.CreateIndex(
                name: "IX_evaluation_sessions_id_module",
                table: "evaluation_sessions",
                column: "id_module");

            migrationBuilder.CreateIndex(
                name: "IX_evaluation_sessions_id_period",
                table: "evaluation_sessions",
                column: "id_period");

            migrationBuilder.CreateIndex(
                name: "IX_evaluation_sessions_id_professor",
                table: "evaluation_sessions",
                column: "id_professor");

            migrationBuilder.CreateIndex(
                name: "IX_evaluation_sessions_id_professor_subject",
                table: "evaluation_sessions",
                column: "id_professor_subject");

            migrationBuilder.CreateIndex(
                name: "IX_evaluation_sessions_id_program",
                table: "evaluation_sessions",
                column: "id_program");

            migrationBuilder.CreateIndex(
                name: "IX_evaluation_sessions_id_student_enrollment",
                table: "evaluation_sessions",
                column: "id_student_enrollment");

            migrationBuilder.CreateIndex(
                name: "IX_evaluation_sessions_id_subject",
                table: "evaluation_sessions",
                column: "id_subject");

            migrationBuilder.CreateIndex(
                name: "IX_modules_id_period_module_number",
                table: "modules",
                columns: new[] { "id_period", "module_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_periods_id_program_period_number",
                table: "periods",
                columns: new[] { "id_program", "period_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_professors_document",
                table: "professors",
                column: "document",
                unique: true,
                filter: "\"is_deleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_professors_id_shift",
                table: "professors",
                column: "id_shift");

            migrationBuilder.CreateIndex(
                name: "IX_professors_subjects_id_subject",
                table: "professors_subjects",
                column: "id_subject");

            migrationBuilder.CreateIndex(
                name: "IX_ProfSubject_Professor_Subject",
                table: "professors_subjects",
                columns: new[] { "id_professor", "id_subject" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_program_types_code",
                table: "program_types",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_programs_id_program_type",
                table: "programs",
                column: "id_program_type");

            migrationBuilder.CreateIndex(
                name: "IX_shift_schedules_id_cut",
                table: "shift_schedules",
                column: "id_cut");

            migrationBuilder.CreateIndex(
                name: "IX_shift_schedules_id_shift_subject_order_scheduled_date",
                table: "shift_schedules",
                columns: new[] { "id_shift", "subject_order", "scheduled_date" },
                unique: true,
                filter: "\"is_deleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_student_enrollments_id_module",
                table: "student_enrollments",
                column: "id_module");

            migrationBuilder.CreateIndex(
                name: "IX_student_enrollments_id_period",
                table: "student_enrollments",
                column: "id_period");

            migrationBuilder.CreateIndex(
                name: "IX_student_enrollments_id_program",
                table: "student_enrollments",
                column: "id_program");

            migrationBuilder.CreateIndex(
                name: "IX_student_enrollments_id_subject",
                table: "student_enrollments",
                column: "id_subject");

            migrationBuilder.CreateIndex(
                name: "IX_StudentEnroll_Student_Program_Period",
                table: "student_enrollments",
                columns: new[] { "id_student", "id_program", "id_period" });

            migrationBuilder.CreateIndex(
                name: "IX_students_document",
                table: "students",
                column: "document",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_students_id_shift",
                table: "students",
                column: "id_shift");

            migrationBuilder.CreateIndex(
                name: "IX_students_phone_number",
                table: "students",
                column: "phone_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_subject_summaries_id_cut_summary_1",
                table: "subject_summaries",
                column: "id_cut_summary_1");

            migrationBuilder.CreateIndex(
                name: "IX_subject_summaries_id_cut_summary_2",
                table: "subject_summaries",
                column: "id_cut_summary_2");

            migrationBuilder.CreateIndex(
                name: "IX_subject_summaries_id_cut_summary_3",
                table: "subject_summaries",
                column: "id_cut_summary_3");

            migrationBuilder.CreateIndex(
                name: "IX_subject_summaries_id_module",
                table: "subject_summaries",
                column: "id_module");

            migrationBuilder.CreateIndex(
                name: "IX_subject_summaries_id_period",
                table: "subject_summaries",
                column: "id_period");

            migrationBuilder.CreateIndex(
                name: "IX_subject_summaries_id_professor",
                table: "subject_summaries",
                column: "id_professor");

            migrationBuilder.CreateIndex(
                name: "IX_subject_summaries_id_program",
                table: "subject_summaries",
                column: "id_program");

            migrationBuilder.CreateIndex(
                name: "IX_SubjectSummary_Subject_Professor_Module_Program_Period",
                table: "subject_summaries",
                columns: new[] { "id_subject", "id_professor", "id_module", "id_program", "id_period" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_subjects_id_module_subject_number",
                table: "subjects",
                columns: new[] { "id_module", "subject_number" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AiUsageLogs");

            migrationBuilder.DropTable(
                name: "custom_question_answers");

            migrationBuilder.DropTable(
                name: "cut_summary_evaluation_sessions");

            migrationBuilder.DropTable(
                name: "shift_schedules");

            migrationBuilder.DropTable(
                name: "subject_summaries");

            migrationBuilder.DropTable(
                name: "custom_questions");

            migrationBuilder.DropTable(
                name: "cut_summaries");

            migrationBuilder.DropTable(
                name: "base_question_answers");

            migrationBuilder.DropTable(
                name: "base_questions");

            migrationBuilder.DropTable(
                name: "evaluation_sessions");

            migrationBuilder.DropTable(
                name: "cuts");

            migrationBuilder.DropTable(
                name: "professors_subjects");

            migrationBuilder.DropTable(
                name: "student_enrollments");

            migrationBuilder.DropTable(
                name: "professors");

            migrationBuilder.DropTable(
                name: "students");

            migrationBuilder.DropTable(
                name: "subjects");

            migrationBuilder.DropTable(
                name: "shifts");

            migrationBuilder.DropTable(
                name: "modules");

            migrationBuilder.DropTable(
                name: "periods");

            migrationBuilder.DropTable(
                name: "programs");

            migrationBuilder.DropTable(
                name: "program_types");
        }
    }
}
