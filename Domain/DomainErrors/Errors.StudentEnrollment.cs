
namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class StudentEnrollment
    {
        public static Error InvalidId => Error.Validation(
            "StudentEnrollment.InvalidId",
            "The student enrollment ID is invalid.");

        public static Error AlreadyActive => Error.Conflict(
            "StudentEnrollment.AlreadyActive",
            "The student already has an active enrollment.");

        public static Error DuplicateEnrollment => Error.Conflict(
            "StudentEnrollment.Duplicate",
            "The student already has an enrollment with the same program, period, module, and subject.");

        public static Error NotFound => Error.NotFound(
            "StudentEnrollment.NotFound",
            "The student enrollment with the specified identifier was not found.");
    }
}
