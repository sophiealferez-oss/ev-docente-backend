using System.Runtime.InteropServices;

namespace Domain.Common.Time;

public static class BogotaTimeZoneHelper
{
    private static readonly TimeZoneInfo BogotaTimeZone = CreateBogotaTimeZone();

    private static TimeZoneInfo CreateBogotaTimeZone()
    {
        var timeZoneId = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
            ? "SA Pacific Standard Time"
            : "America/Bogota";

        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.CreateCustomTimeZone("America/Bogota", TimeSpan.FromHours(-5), "America/Bogota", "America/Bogota");
        }
        catch (InvalidTimeZoneException)
        {
            return TimeZoneInfo.CreateCustomTimeZone("America/Bogota", TimeSpan.FromHours(-5), "America/Bogota", "America/Bogota");
        }
    }

    public static DateTime ConvertLocalToUtc(DateTime localDateTime)
    {
        if (localDateTime.Kind == DateTimeKind.Utc)
        {
            return localDateTime;
        }

        var unspecified = DateTime.SpecifyKind(localDateTime, DateTimeKind.Unspecified);
        var utcDateTime = TimeZoneInfo.ConvertTimeToUtc(unspecified, BogotaTimeZone);
        return DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc);
    }

    public static DateTime ConvertUtcToLocal(DateTime utcDateTime)
    {
        var ensuredUtc = EnsureUtc(utcDateTime);
        return TimeZoneInfo.ConvertTimeFromUtc(ensuredUtc, BogotaTimeZone);
    }

    public static TimeOnly ConvertLocalToUtc(TimeOnly localTime)
    {
        var referenceDate = new DateTime(2000, 1, 1, localTime.Hour, localTime.Minute, localTime.Second, localTime.Millisecond, DateTimeKind.Unspecified);
        var utcDateTime = TimeZoneInfo.ConvertTimeToUtc(referenceDate, BogotaTimeZone);
        return TimeOnly.FromDateTime(utcDateTime);
    }

    public static TimeOnly ConvertUtcToLocal(TimeOnly utcTime)
    {
        var referenceDate = new DateTime(2000, 1, 1, utcTime.Hour, utcTime.Minute, utcTime.Second, utcTime.Millisecond, DateTimeKind.Utc);
        var localDateTime = TimeZoneInfo.ConvertTimeFromUtc(referenceDate, BogotaTimeZone);
        return TimeOnly.FromDateTime(localDateTime);
    }

    public static DateTime EnsureUtc(DateTime dateTime)
    {
        return dateTime.Kind switch
        {
            DateTimeKind.Utc => dateTime,
            DateTimeKind.Local => dateTime.ToUniversalTime(),
            _ => DateTime.SpecifyKind(dateTime, DateTimeKind.Utc)
        };
    }
}

