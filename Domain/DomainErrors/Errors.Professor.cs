
namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class Professor
    {
        public static Error InvalidId => Error.Validation(
            "Professor.InvalidId",
            "The professor ID is invalid.");

        public static Error FullNameCannotBeEmpty => Error.Validation(
            "Professor.FullNameCannotBeEmpty",
            "The professor full name cannot be empty.");

        public static Error FullNameTooLong => Error.Validation(
            "Professor.FullNameTooLong",
            "The professor full name cannot exceed 100 characters.");

        public static Error DuplicateDocument => Error.Conflict(
            "Professor.DuplicateDocument",
            "A professor with the same document number already exists.");

        public static Error DocumentCannotBeEmpty => Error.Validation(
            "Professor.DocumentCannotBeEmpty",
            "The professor document cannot be empty.");

        public static Error DocumentTooLong => Error.Validation(
            "Professor.DocumentTooLong",
            "The professor document cannot exceed 20 characters.");

        public static Error NotFound => Error.NotFound(
            "Professor.NotFound",
            "The professor with the specified identifier was not found.");

        public static Error DocumentMustContainOnlyNumbers => Error.Validation(
            "Professor.DocumentMustContainOnlyNumbers",
            "The document must contain only numbers.");

        public static Error DocumentTooShort => Error.Validation(
            "Professor.DocumentTooShort",
            "The document must contain at least 6 characters.");

        public static Error ProfessorIsDeleted => Error.Validation(
            "Professor.ProfessorIsDeleted",
            "The professor is deleted and cannot be assigned.");


    }
}
