
namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class Module
    {
        public static Error InvalidId => Error.Validation(
            "Module.InvalidId",
            "The module ID is invalid.");

        public static Error ModuleNumberInvalid => Error.Validation(
            "Module.ModuleNumberInvalid",
            "The module number must be between 1 and 3.");

        public static Error AlreadyExists => Error.Conflict(
            "Module.AlreadyExists",
            "A module with the same number already exists for this period.");

        public static Error NotFound => Error.NotFound(
            "Module.NotFound",
            "The module with the specified identifier was not found.");

        public static Error MaxModulesPerPeriodExceeded => Error.Validation(
            "Module.MaxModulesPerPeriodExceeded",
            "The maximum number of modules (3) for this period has been reached.");
    }
}
