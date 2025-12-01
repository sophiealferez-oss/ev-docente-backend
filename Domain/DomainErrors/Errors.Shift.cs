namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class Shift
    {
        public static Error InvalidName => Error.Validation(
            "Shift.InvalidName",
            "The shift name is invalid. It only can be 'Diurna', 'Nocturna' or 'Fines de semana'.");

        public static Error NotFound => Error.NotFound(
            "Shift.NotFound",
            "The shift with the specified identifier was not found.");

        public static Error AlreadyExists => Error.Conflict(
            "Shift.AlreadyExists",
            "A shift with the same name already exists.");


    }
}