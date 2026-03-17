namespace Reyden.Shared;

public enum DateTimeFormat
{
    FullDateTime = 0,        // "yyyy-MM-dd HH:mm:ss"
    DateOnly = 1,            // "yyyy-MM-dd"
    TimeOnly = 2,            // "HH:mm:ss"
    MonthDayYear = 3,        // "MM/dd/yyyy"
    DayMonthYear = 4,        // "dd/MM/yyyy"
    YearMonthDay = 5,        // "yyyy/MM/dd"
    ShortDate = 6,           // "M/d/yy"
    LongDate = 7,            // "dddd, MMMM d, yyyy"
    RFC1123 = 8,             // "R" or "r"
    SortableDateTime = 9,    // "s" (ISO 8601)
    UniversalSortableDateTime = 10 // "u" (ISO 8601 UTC)
}

public enum TimeZoneId
{
    UTC,
    UzbekistanStandardTime,
}
