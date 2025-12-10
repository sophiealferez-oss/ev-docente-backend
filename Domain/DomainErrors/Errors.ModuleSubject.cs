using ErrorOr;

namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class ModuleSubject
    {
        public static Error NotFound => Error.NotFound(
            code: "ModuleSubject.NotFound",
            description: "ModuleSubject not found");

        public static Error AlreadyExists => Error.Conflict(
            code: "ModuleSubject.AlreadyExists",
            description: "A ModuleSubject with the same module and subject number already exists");

        public static Error ModuleSubjectIsDeleted => Error.Failure(
            code: "ModuleSubject.ModuleSubjectIsDeleted",
            description: "ModuleSubject is deleted");

        public static Error MaxModuleSubjectsPerModuleExceeded => Error.Validation(
            "ModuleSubject.MaxModuleSubjectsPerModuleExceeded",
            "The maximum number of unique subjects (4) for this module has been reached.");
    }
}