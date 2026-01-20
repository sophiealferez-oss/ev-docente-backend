namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class StudentEnrollment
    {
        public static Error DuplicateEnrollment => Error.Conflict(
            "StudentEnrollment.DuplicateEnrollment",
            "The student is already enrolled in the same module for the specified program and period.");

        public static Error NotFound => Error.NotFound(
            "StudentEnrollment.NotFound",
            "The student enrollment was not found.");
    }
}