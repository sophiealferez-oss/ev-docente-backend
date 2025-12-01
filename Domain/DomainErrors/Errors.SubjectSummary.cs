namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class SubjectSummary
    {
        public static Error InvalidId => Error.Validation(
            "SubjectSummary.InvalidId",
            "The subject summary ID is invalid.");

        public static Error NotFound => Error.NotFound(
            "SubjectSummary.NotFound",
            "Subject summary not found.");

        public static Error AlreadyExists => Error.Conflict(
            "SubjectSummary.AlreadyExists",
            "A subject summary for this subject, professor, and period already exists.");

        public static Error SummaryCannotBeEmpty => Error.Validation(
            "SubjectSummary.SummaryCannotBeEmpty",
            "The subject summary cannot be empty.");

        public static Error SummaryTooLong => Error.Validation(
            "SubjectSummary.SummaryTooLong",
            "The subject summary cannot exceed 1500 characters total.");
    }
}