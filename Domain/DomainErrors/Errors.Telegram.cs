namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class Telegram
    {
        public static Error MessageNotFound => Error.NotFound(
            "Telegram.MessageNotFound",
            "El mensaje de Telegram no fue encontrado.");

        public static Error DuplicateMessage => Error.Conflict(
            "Telegram.DuplicateMessage",
            "El mensaje ya fue procesado anteriormente.");

        public static Error SendFailed => Error.Failure(
            "Telegram.SendFailed",
            "Error al enviar el mensaje de Telegram.");

        public static Func<string, Error> SendFailedWithDetails => (details) => Error.Failure(
            "Telegram.SendFailed",
            $"Error al enviar el mensaje de Telegram: {details}");

        public static Error ConversationNotFound => Error.NotFound(
            "Telegram.ConversationNotFound",
            "La conversación de Telegram no fue encontrada.");

        public static Error ConversationExpired => Error.Validation(
            "Telegram.ConversationExpired",
            "La conversación ha expirado. Por favor, inicie una nueva evaluación.");

        public static Error InvalidConversationState => Error.Validation(
            "Telegram.InvalidConversationState",
            "El estado de la conversación no permite esta operación.");

        public static Error StudentNotFound => Error.NotFound(
            "Telegram.StudentNotFound",
            "No se encontró un estudiante asociado a este chat.");

        public static Error NoActiveEvaluations => Error.NotFound(
            "Telegram.NoActiveEvaluations",
            "No tiene evaluaciones pendientes en este momento.");

        public static Error EvaluationNotActive => Error.Validation(
            "Telegram.EvaluationNotActive",
            "La evaluación no está activa.");

        public static Error EvaluationAlreadyCompleted => Error.Validation(
            "Telegram.EvaluationAlreadyCompleted",
            "Esta evaluación ya fue completada.");

        public static Error BotNotConfigured => Error.Failure(
            "Telegram.BotNotConfigured",
            "El bot de Telegram no está configurado correctamente.");

        public static Func<string, string, Error> ApiErrorWithCode => (code, message) => Error.Failure(
            $"Telegram.Api.{code}",
            $"Error de Telegram API: {message}");
    }
}
