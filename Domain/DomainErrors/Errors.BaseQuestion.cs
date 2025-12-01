
namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class BaseQuestion
    {
        public static Error InvalidId => Error.Validation(
            "BaseQuestion.InvalidId",
            "The base question ID is invalid.");

        public static Error StatementCannotBeEmpty => Error.Validation(
            "BaseQuestion.StatementCannotBeEmpty",
            "The base question statement cannot be empty.");

        public static Error StatementTooLong => Error.Validation(
            "BaseQuestion.StatementTooLong",
            "The base question statement cannot exceed 500 characters.");

        public static Error AlreadyExists => Error.Conflict(
            "BaseQuestion.AlreadyExists",
            "A base question with the same statement already exists.");

        public static Error NotFound => Error.NotFound(
            "BaseQuestion.NotFound",
            "The base question with the specified identifier was not found.");
    }
}
