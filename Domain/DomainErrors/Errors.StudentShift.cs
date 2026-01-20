namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class StudentShift
    {
        public static Error AlreadyExists => Error.Conflict(
            "StudentShift.AlreadyExists",
            "The student is already assigned to the specified shift.");

        public static Error NotFound => Error.NotFound(
            "StudentShift.NotFound",
            "The student shift relationship was not found.");
    }
}