using ErrorOr;

namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class ProfessorShift
    {
        public static Error AlreadyExists => Error.Conflict(
            code: "ProfessorShift.AlreadyExists",
            description: "The professor is already associated with the specified shift.");

        public static Error NotFound => Error.NotFound(
            code: "ProfessorShift.NotFound",
            description: "The professor-shift association was not found.");
    }
}