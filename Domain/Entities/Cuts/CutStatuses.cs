namespace Domain.Entities.Cuts;

public static class CutStatuses
{
    public const string Pending = "PENDING";
    public const string Active = "ACTIVE";
    public const string Closed = "CLOSED";

    public static bool IsValid(string status) =>
        status is Pending or Active or Closed;
}


