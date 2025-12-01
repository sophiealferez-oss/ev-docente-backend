
namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class Period
    {
        public static Error InvalidId => Error.Validation(
            "Period.InvalidId",
            "The period ID is invalid.");

        public static Error PeriodNumberInvalid => Error.Validation(
            "Period.PeriodNumberInvalid",
            "The period number must be greater than 0.");

        public static Error AlreadyExists => Error.Conflict(
            "Period.AlreadyExists",
            "A period with the same number already exists for this career.");

        public static Error NotFound => Error.NotFound(
            "Period.NotFound",
            "The period with the specified identifier was not found.");

        public static Func<int, Error> PeriodNumberExceedsTotalPeriods => (totalPeriods) => Error.Validation(
            "Period.PeriodNumberExceedsTotalPeriods",
            $"The period number exceeds the total periods for this program. The limit is {totalPeriods}.");
    }
}
