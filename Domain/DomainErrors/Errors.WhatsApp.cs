namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class WhatsApp
    {
        // Errores de mensaje
        public static Error MessageNotFound => Error.NotFound(
            "WhatsApp.MessageNotFound",
            "El mensaje de WhatsApp no fue encontrado.");

        public static Error DuplicateMessage => Error.Conflict(
            "WhatsApp.DuplicateMessage",
            "El mensaje ya fue procesado anteriormente.");

        public static Error SendFailed => Error.Failure(
            "WhatsApp.SendFailed",
            "Error al enviar el mensaje de WhatsApp.");

        public static Func<string, Error> SendFailedWithDetails => (details) => Error.Failure(
            "WhatsApp.SendFailed",
            $"Error al enviar el mensaje de WhatsApp: {details}");

        // Errores de conversación
        public static Error ConversationNotFound => Error.NotFound(
            "WhatsApp.ConversationNotFound",
            "La conversación de WhatsApp no fue encontrada.");

        public static Error ConversationExpired => Error.Validation(
            "WhatsApp.ConversationExpired",
            "La conversación ha expirado. Por favor, inicie una nueva evaluación.");

        public static Error InvalidConversationState => Error.Validation(
            "WhatsApp.InvalidConversationState",
            "El estado de la conversación no permite esta operación.");

        // Errores de número de teléfono
        public static Error InvalidPhoneNumber => Error.Validation(
            "WhatsApp.InvalidPhoneNumber",
            "El número de teléfono no es válido.");

        public static Func<string, Error> InvalidPhoneNumberFormat => (phoneNumber) => Error.Validation(
            "WhatsApp.InvalidPhoneNumberFormat",
            $"El formato del número de teléfono '{phoneNumber}' no es válido. Use formato internacional (ej: 573001234567).");

        public static Error PhoneNumberRequired => Error.Validation(
            "WhatsApp.PhoneNumberRequired",
            "El número de teléfono es requerido.");

        // Errores de template
        public static Error TemplateNotFound => Error.NotFound(
            "WhatsApp.TemplateNotFound",
            "La plantilla de mensaje no fue encontrada.");

        public static Func<string, Error> TemplateNotApproved => (templateName) => Error.Validation(
            "WhatsApp.TemplateNotApproved",
            $"La plantilla '{templateName}' no está aprobada por Meta.");

        // Errores de respuesta del usuario
        public static Error InvalidResponse => Error.Validation(
            "WhatsApp.InvalidResponse",
            "La respuesta no es válida. Por favor, responda con un valor válido.");

        public static Error InvalidRatingResponse => Error.Validation(
            "WhatsApp.InvalidRatingResponse",
            "La calificación debe ser un número del 1 al 5.");

        public static Error TextResponseTooShort => Error.Validation(
            "WhatsApp.TextResponseTooShort",
            "La respuesta es muy corta. Por favor, proporcione más detalles (mínimo 10 caracteres).");

        public static Error TextResponseTooLong => Error.Validation(
            "WhatsApp.TextResponseTooLong",
            "La respuesta es muy larga. Por favor, sea más conciso (máximo 1000 caracteres).");

        // Errores de rate limit
        public static Error RateLimitExceeded => Error.Failure(
            "WhatsApp.RateLimitExceeded",
            "Se ha excedido el límite de mensajes. Por favor, intente más tarde.");

        // Errores de Meta API
        public static Error MetaApiError => Error.Failure(
            "WhatsApp.MetaApiError",
            "Error en la comunicación con la API de Meta.");

        public static Func<string, string, Error> MetaApiErrorWithCode => (code, message) => Error.Failure(
            $"WhatsApp.MetaApi.{code}",
            $"Error de Meta API: {message}");

        public static Error WebhookVerificationFailed => Error.Validation(
            "WhatsApp.WebhookVerificationFailed",
            "La verificación del webhook falló.");

        // Errores de estudiante
        public static Error StudentNotFound => Error.NotFound(
            "WhatsApp.StudentNotFound",
            "No se encontró un estudiante asociado a este número de teléfono.");

        public static Error NoActiveEvaluations => Error.NotFound(
            "WhatsApp.NoActiveEvaluations",
            "No tiene evaluaciones pendientes en este momento.");

        // Errores de evaluación
        public static Error EvaluationNotActive => Error.Validation(
            "WhatsApp.EvaluationNotActive",
            "La evaluación no está activa. El período de evaluación puede haber terminado.");

        public static Error EvaluationAlreadyCompleted => Error.Validation(
            "WhatsApp.EvaluationAlreadyCompleted",
            "Esta evaluación ya fue completada.");

        // Errores de ventana de tiempo
        public static Error MetaWindowExpired => Error.Validation(
            "WhatsApp.MetaWindowExpired",
            "La ventana de 24 horas ha expirado. Solo podemos enviarle mensajes de plantilla.");
    }
}
