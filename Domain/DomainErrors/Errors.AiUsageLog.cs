using ErrorOr;

namespace Domain.DomainErrors;

public static partial class Errors
{
    public static class AiUsageLog
    {
        public static Error NotFound => Error.NotFound("AiUsageLog.NotFound", "AI usage log not found.");
        public static Error AlreadyExists => Error.Conflict("AiUsageLog.AlreadyExists", "AI usage log with the given ID already exists.");
    }
}
