namespace Reyden.Shared;
public static class TimeZoneAdjuster
{
    public static DateTime AdjustToTimeZone(this DateTime dateTime, TimeZoneId timeZoneId)
    {
        if (timeZoneId == TimeZoneId.UTC)
        {
            return dateTime.ToUniversalTime();
        }

        if (timeZoneId == TimeZoneId.UzbekistanStandardTime)
        {
            dateTime = dateTime.ToUniversalTime().AddHours(5);
            timeZoneId = TimeZoneId.UTC;
            return dateTime;
        }

        return dateTime;
    }

   public static string AdjustDateTimeFormat(this DateTime dateTime, TimeZoneId timeZoneId, DateTimeFormat format)
    {
        var adjustedDateTime = dateTime.AdjustToTimeZone(timeZoneId);

        return format switch
        {
            DateTimeFormat.FullDateTime => adjustedDateTime.ToString("yyyy-MM-dd HH:mm:ss"),
            DateTimeFormat.DateOnly => adjustedDateTime.ToString("yyyy-MM-dd"),
            DateTimeFormat.TimeOnly => adjustedDateTime.ToString("HH:mm:ss"),
            DateTimeFormat.MonthDayYear => adjustedDateTime.ToString("MM/dd/yyyy"),
            DateTimeFormat.DayMonthYear => adjustedDateTime.ToString("dd/MM/yyyy"),
            DateTimeFormat.YearMonthDay => adjustedDateTime.ToString("yyyy/MM/dd"),
            DateTimeFormat.ShortDate => adjustedDateTime.ToString("M/d/yy"),
            DateTimeFormat.LongDate => adjustedDateTime.ToString("dddd, MMMM d, yyyy"),
            DateTimeFormat.RFC1123 => adjustedDateTime.ToString("R"),
            DateTimeFormat.SortableDateTime => adjustedDateTime.ToString("s"),
            DateTimeFormat.UniversalSortableDateTime => adjustedDateTime.ToString("u"),
            _ => adjustedDateTime.ToString("yyyy-MM-dd HH:mm:ss"),
        };
    }
}