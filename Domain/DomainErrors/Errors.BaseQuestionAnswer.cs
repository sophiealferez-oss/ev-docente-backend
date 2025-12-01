
namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class BaseQuestionAnswer
    {
        public static Error InvalidId => Error.Validation(
            "BaseQuestionAnswer.InvalidId",
            "The base question answer ID is invalid.");

        public static Error NotFound => Error.NotFound(
            "BaseQuestionAnswer.NotFound",
            "Base question answer not found.");

        public static Error AlreadyExists => Error.Conflict(
            "BaseQuestionAnswer.AlreadyExists",
            "The base question answer for the specified evaluation session and base question already exists.");

        public static Error InvalidScore => Error.Validation(
            "BaseQuestionAnswer.InvalidScore",
            "The score must be an integer between 1 and 5.");

        public static Error InvalidScale => Error.Validation(
            "BaseQuestionAnswer.InvalidScale",
            "The score scale is invalid.");

        public static Error AnswerCannotBeEmpty => Error.Validation(
            "BaseQuestionAnswer.AnswerCannotBeEmpty",
            "The student answer cannot be empty.");

        public static Error AnswerTooLong => Error.Validation(
            "BaseQuestionAnswer.AnswerTooLong",
            "The student answer exceeds the maximum length allowed.");

        public static Error MissingFields => Error.Validation(
            "BaseQuestionAnswer.MissingFields",
            "Either score or student answer must be provided.");
    }
}
