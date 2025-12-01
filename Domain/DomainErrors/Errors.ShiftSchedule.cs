namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class ShiftSchedule
    {
        public static Error NotFound => Error.NotFound(
            "ShiftSchedule.NotFound",
            "The shift schedule with the specified identifier was not found.");

        public static Error AlreadyExists => Error.Conflict(
            "ShiftSchedule.AlreadyExists",
            "Ya existe un horario para esta jornada y orden de materia.");

        public static Error OverlappingSchedule => Error.Conflict(
            "ShiftSchedule.OverlappingSchedule",
            "Ya existe un horario que se solapa con el horario especificado para esta jornada.");

        public static Error DuplicateTimeSchedule => Error.Conflict(
            "ShiftSchedule.DuplicateTimeSchedule",
            "Ya existe un horario idéntico (mismo tiempo de inicio y fin) para esta jornada, incluso con diferente orden de materia.");

        public static Error InvalidTimeRange => Error.Validation(
            "ShiftSchedule.InvalidTimeRange",
            "El tiempo de inicio debe ser anterior al tiempo de fin.");

        public static Error AlreadyClosed => Error.Conflict(
            "ShiftSchedule.AlreadyClosed",
            "El horario ya se encuentra cerrado.");

        public static Error NotFinished => Error.Validation(
            "ShiftSchedule.NotFinished",
            "El horario aún no ha concluido. Solo se puede cerrar cuando la ventana configurada ya finalizó.");
    }
}





