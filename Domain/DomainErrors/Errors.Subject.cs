
namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class Subject
    {
        public static Error InvalidId => Error.Validation(
            "Subject.InvalidId",
            "The subject ID is invalid.");

        public static Error SubjectNumberInvalid => Error.Validation(
            "Subject.SubjectNumberInvalid",
            "The subject number must be between 1 and 2.");

        public static Error NameTooLong => Error.Validation(
            "Subject.NameTooLong",
            "The subject name cannot exceed 100 characters.");

        public static Error AlreadyExists => Error.Conflict(
            "Subject.AlreadyExists",
            "A subject with the same number already exists for this module.");

        public static Error NameAlreadyExists => Error.Conflict(
            "Subject.NameAlreadyExists",
            "A subject with the same name already exists for this module.");

        public static Error NotFound => Error.NotFound(
            "Subject.NotFound",
            "The subject with the specified identifier was not found.");

        public static Error MaxSubjectsPerModuleExceeded => Error.Validation(
            "Subject.MaxSubjectsPerModuleExceeded",
            "The maximum number of subjects (4) for this module has been reached.");

        public static Error NameCannotBeEmpty => Error.Validation(
            "Subject.NameCannotBeEmpty",
            "The subject name cannot be empty.");

        public static Error SubjectIsDeleted => Error.Failure(
            "Subject.SubjectIsDeleted",
            "Subject is deleted");
    }
}
