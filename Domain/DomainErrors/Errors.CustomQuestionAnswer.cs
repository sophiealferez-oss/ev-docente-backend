
namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class CustomQuestionAnswer
    {
        public static Error InvalidId => Error.Validation(
            "CustomQuestionAnswer.InvalidId",
            "The custom question answer ID is invalid.");

        public static Error NotFound => Error.NotFound(
            "CustomQuestionAnswer.NotFound",
            "The custom question answer with the specified identifier was not found.");
        
        public static Error AlreadyExists => Error.Conflict(
            "CustomQuestionAnswer.AlreadyExists",
            "The custom question answer for this session and question already exists.");
        
        public static Error InvalidAnswer => Error.Validation(
            "CustomQuestionAnswer.InvalidAnswer",
            "No entendí bien tu mensaje, ¿podrías explicarlo mejor?");

        public static Error StudentAnswerCannotBeEmpty => Error.Validation(
            "CustomQuestionAnswer.StudentAnswerCannotBeEmpty",
            "The student answer to the custom question cannot be empty.");

        public static Error AnswerTooLong => Error.Validation(
            "CustomQuestionAnswer.AnswerTooLong",
            "The answer exceeds the maximum length allowed.");
    }
}
