
namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class EvaluationSession
    {
        public static Error InvalidId => Error.Validation(
            "EvaluationSession.InvalidId",
            "The evaluation session ID is invalid.");

        public static Error AlreadyExists => Error.Conflict(
            "EvaluationSession.AlreadyExists",
            "An evaluation session for this student, subject, cut, and professor already exists.");

        public static Error NotFound => Error.NotFound(
            "EvaluationSession.NotFound",
            "Evaluation session not found.");

        public static Error FlowError => Error.Failure(
            "Evaluation.FlowError",
            "Could not determine the next step in the evaluation flow.");

        public static Error InvalidStatus => Error.Validation(
            "EvaluationSession.InvalidStatus",
            "The status is invalid. Allowed values are 'SCHEDULED', 'IN_PROGRESS', 'COMPLETED', or 'CANCELED'.");

        public static Error SummaryTooLong => Error.Validation(
            "EvaluationSession.SummaryTooLong",
            "The summary cannot exceed 800 characters total.");

        public static Error SummaryIsRequired => Error.Validation(
            "EvaluationSession.SummaryIsRequired",
            "The summary is required and cannot be empty.");

        public static Error NotScheduled => Error.Validation(
            "EvaluationSession.NotScheduled",
            "The evaluation session has not been scheduled yet.");

        public static Error NotYetAvailable => Error.Validation(
            "EvaluationSession.NotYetAvailable",
            "Aún no es la fecha de responder.");

        public static Error AlreadyCompleted => Error.Validation(
            "EvaluationSession.AlreadyCompleted",
            "La evaluación ya ha sido completada.");

        public static Error InvalidStatusForAccess => Error.Validation(
            "EvaluationSession.InvalidStatusForAccess",
            "No se puede acceder a la evaluación con el estado actual.");

        public static Error SessionExpired => Error.Validation(
            "EvaluationSession.SessionExpired",
            "La sesión ya expiró.");

        public static Error StudentEnrollmentNotFound => Error.NotFound(
            "EvaluationSession.StudentEnrollmentNotFound",
            "The student enrollment with the specified identifier was not found or is invalid.");

        public static Error ProfessorSubjectNotFound => Error.NotFound(
            "EvaluationSession.ProfessorSubjectNotFound",
            "The professor-subject assignment with the specified identifier was not found or is invalid.");

        public static Error SubjectMismatch => Error.Validation(
            "EvaluationSession.SubjectMismatch",
            "The subject in the student enrollment does not match the subject in the professor assignment.");
    }
}
