
namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class Cut
    {
        public static Error InvalidId => Error.Validation(
            "Cut.InvalidId",
            "The cut ID is invalid.");

        public static Error CutNumberInvalid => Error.Validation(
            "Cut.CutNumberInvalid",
            "The cut number must be between 1 and 3.");

        public static Error AlreadyExists => Error.Conflict(
            "Cut.AlreadyExists",
            "A cut with the same number already exists for this subject.");

        public static Error NotFound => Error.NotFound(
            "Cut.NotFound",
            "The cut with the specified identifier was not found.");

        public static Error NotActive => Error.Validation(
            "Cut.NotActive",
            "El corte no se encuentra activo.");
        
        public static Error MaxCutsPerSubjectExceeded => Error.Validation(
            "Cut.MaxCutsPerSubjectExceeded",
            "The maximum number of cuts (3) for this subject has been reached.");

        public static Error CutNumberCannotBeEmpty => Error.Validation(
            "Cut.CutNumberCannotBeEmpty",
            "The cut number cannot be empty.");

        public static Error CutNumberInvalidRange => Error.Validation(
            "Cut.CutNumberInvalidRange",
            "The cut number must be between 1 and 3.");
    }
}
