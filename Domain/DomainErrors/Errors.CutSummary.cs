namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class CutSummary
    {
        public static Error InvalidId => Error.Validation(
            "CutSummary.InvalidId",
            "The cut summary ID is invalid.");

        public static Error NotFound => Error.NotFound(
            "CutSummary.NotFound",
            "Cut summary not found.");

        public static Error AlreadyExists => Error.Conflict(
            "CutSummary.AlreadyExists",
            "A cut summary for this academic cut, professor, subject, and period already exists.");

        public static Error SummaryCannotBeEmpty => Error.Validation(
            "CutSummary.SummaryCannotBeEmpty",
            "The cut summary cannot be empty.");

        public static Error SummaryTooLong => Error.Validation(
            "CutSummary.SummaryTooLong",
            "The cut summary cannot exceed 1500 characters total.");
    }
}