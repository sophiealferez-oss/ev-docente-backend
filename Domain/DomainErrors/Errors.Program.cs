
namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class Program
    {
        public static Error InvalidId => Error.Validation(
            "Program.InvalidId",
            "The program ID is invalid.");

        public static Error NameCannotBeEmpty => Error.Validation(
            "Program.NameCannotBeEmpty",
            "The program name cannot be empty.");

        public static Error NameTooLong => Error.Validation(
            "Program.NameTooLong",
            "The program name cannot exceed 100 characters.");

        public static Error TotalPeriodsInvalid => Error.Validation(
            "Program.TotalPeriodsInvalid",
            "The total periods must be greater than 0.");

        public static Error AlreadyExists => Error.Conflict(
            "Program.AlreadyExists",
            "A program with the same name already exists.");

        public static Error NotFound => Error.NotFound(
            "Program.NotFound",
            "The program with the specified identifier was not found.");


    }
}
