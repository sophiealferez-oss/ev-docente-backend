namespace Domain.Entities.EvaluationSessions;

public static class EvaluationSessionStatus
{
    public const string Scheduled = "SCHEDULED";
    public const string InProgress = "IN_PROGRESS";
    public const string Completed = "COMPLETED";
    public const string Canceled = "CANCELED";

    public static bool IsValid(string status)
    {
        return status == Scheduled || status == InProgress || 
               status == Completed || status == Canceled;
    }

    public static bool CanAccess(string status)
    {
        return status == InProgress;
    }
}

