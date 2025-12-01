
namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class ProgramType
    {
        public static Error InvalidId => Error.Validation(
            "ProgramType.InvalidId",
            "The program type ID is invalid.");

        public static Error CodeCannotBeEmpty => Error.Validation(
            "ProgramType.CodeCannotBeEmpty",
            "The program type code cannot be empty.");

        public static Error CodeTooLong => Error.Validation(
            "ProgramType.CodeTooLong",
            "The program type code cannot exceed 100 characters.");

        public static Error NameTooLong => Error.Validation(
            "ProgramType.NameTooLong",
            "The program type name cannot exceed 500 characters.");

        public static Error AlreadyExists => Error.Conflict(
            "ProgramType.AlreadyExists",
            "A program type with the same code already exists.");

        public static Error NotFound => Error.NotFound(
            "ProgramType.NotFound",
            "The program type with the specified identifier was not found.");
        public static Error InvalidCode => Error.Validation(
            "ProgramType.InvalidCode",
            "The program type code must be 'profesional', 'posgrado' or 'tecnico'.");


    }
}
