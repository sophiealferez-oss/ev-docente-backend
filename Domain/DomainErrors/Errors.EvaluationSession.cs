namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class EvaluationSession
    {
        public static Error StudentEnrollmentNotFound => Error.NotFound(
            "EvaluationSession.StudentEnrollmentNotFound",
            "The student enrollment associated with the evaluation session was not found.");

        public static Error ProfessorSubjectNotFound => Error.NotFound(
            "EvaluationSession.ProfessorSubjectNotFound",
            "The professor subject association was not found.");

        public static Error SubjectMismatch => Error.Validation(
            "EvaluationSession.SubjectMismatch",
            "The subject of the professor does not match the subject of the student enrollment.");

        public static Error InvalidStatus => Error.Validation(
            "EvaluationSession.InvalidStatus",
            "The status of the evaluation session is invalid.");

        public static Error NotScheduled => Error.Validation(
            "EvaluationSession.NotScheduled",
            "The evaluation session has not been scheduled.");

        public static Error NotYetAvailable => Error.Validation(
            "EvaluationSession.NotYetAvailable",
            "The evaluation session is not yet available.");

        public static Error SessionExpired => Error.Validation(
            "EvaluationSession.SessionExpired",
            "The evaluation session has expired.");

        public static Error AlreadyCompleted => Error.Validation(
            "EvaluationSession.AlreadyCompleted",
            "The evaluation session has already been completed.");

        public static Error InvalidStatusForAccess => Error.Validation(
            "EvaluationSession.InvalidStatusForAccess",
            "The evaluation session has an invalid status for access.");

        public static Error SummaryIsRequired => Error.Validation(
            "EvaluationSession.SummaryIsRequired",
            "The summary is required.");

        public static Error SummaryTooLong => Error.Validation(
            "EvaluationSession.SummaryTooLong",
            "The summary is too long.");

        public static Error NotFound => Error.NotFound(
            "EvaluationSession.NotFound",
            "The evaluation session was not found.");

        public static Error InvalidId => Error.Validation(
            "EvaluationSession.InvalidId",
            "The evaluation session ID is invalid.");

        public static Error FlowError => Error.Failure(
            "EvaluationSession.FlowError",
            "An error occurred in the evaluation flow.");
    }
}