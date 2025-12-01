
namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class CustomQuestion
    {
        public static Error InvalidId => Error.Validation(
            "CustomQuestion.InvalidId",
            "The custom question ID is invalid.");

        public static Error StatementCannotBeEmpty => Error.Validation(
            "CustomQuestion.StatementCannotBeEmpty",
            "The custom question statement cannot be empty.");

        public static Error StatementTooLong => Error.Validation(
            "CustomQuestion.StatementTooLong",
            "The custom question statement cannot exceed 500 characters.");

public static Error NotFound => Error.NotFound(
            "CustomQuestion.NotFound",
            "Custom question not found.");
            
        public static Error AlreadyExists => Error.Conflict(
            "CustomQuestion.AlreadyExists",
            "This custom question already exists for the given base question answer.");


    }
}
