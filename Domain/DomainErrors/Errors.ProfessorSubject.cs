
namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class ProfessorSubject
    {
        public static Error InvalidId => Error.Validation(
            "ProfessorSubject.InvalidId",
            "The professor-subject ID is invalid.");

        public static Error AlreadyExists => Error.Conflict(
            "ProfessorSubject.AlreadyExists",
            "This professor is already assigned to this subject.");

        public static Error NotFound => Error.NotFound(
            "ProfessorSubject.NotFound",
            "The professor-subject relationship with the specified identifier was not found.");
    }
}
