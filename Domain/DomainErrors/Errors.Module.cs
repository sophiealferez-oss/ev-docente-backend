using ErrorOr;

namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class Module
    {
        public static Error NotFound => Error.NotFound(
            code: "Module.NotFound",
            description: "Module not found");

        public static Error ModuleIsDeleted => Error.Failure(
            code: "Module.ModuleIsDeleted",
            description: "Module is deleted");

        public static Error ModuleNumberInvalid => Error.Validation(
            code: "Module.ModuleNumberInvalid",
            description: "Module number is invalid");

        public static Error AlreadyExists => Error.Conflict(
            code: "Module.AlreadyExists",
            description: "Module already exists");

        public static Error MaxModulesPerPeriodExceeded => Error.Validation(
            code: "Module.MaxModulesPerPeriodExceeded",
            description: "Maximum number of modules per period exceeded");
    }
}