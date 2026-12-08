using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The time interval or time window to get search metrics data. The time interval uses the time zone of your index. You can view data in the following time windows: THIS_WEEK: The current week, starting on the Sunday and ending on the day before the current date. ONE_WEEK_AGO: The previous week, starting on the Sunday and ending on the following Saturday. TWO_WEEKS_AGO: The week before the previous week, starting on the Sunday and ending on the following Saturday. THIS_MONTH: The current month, starting on the first day of the month and ending on the day before the current date. ONE_MONTH_AGO: Th
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Interval>))]
public sealed class Interval : OpenStringEnum<Interval>
{
    private Interval(string value) : base(value)
    {
    }

    public static readonly Interval ThisMonth = new("THIS_MONTH");

    public static readonly Interval ThisWeek = new("THIS_WEEK");

    public static readonly Interval OneWeekAgo = new("ONE_WEEK_AGO");

    public static readonly Interval TwoWeeksAgo = new("TWO_WEEKS_AGO");

    public static readonly Interval OneMonthAgo = new("ONE_MONTH_AGO");

    public static readonly Interval TwoMonthsAgo = new("TWO_MONTHS_AGO");

    public TResult Match<TResult>(Func<TResult> onThisMonth,
        Func<TResult> onThisWeek,
        Func<TResult> onOneWeekAgo,
        Func<TResult> onTwoWeeksAgo,
        Func<TResult> onOneMonthAgo,
        Func<TResult> onTwoMonthsAgo,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ThisMonth => onThisMonth(),
            _ when this == ThisWeek => onThisWeek(),
            _ when this == OneWeekAgo => onOneWeekAgo(),
            _ when this == TwoWeeksAgo => onTwoWeeksAgo(),
            _ when this == OneMonthAgo => onOneMonthAgo(),
            _ when this == TwoMonthsAgo => onTwoMonthsAgo(),
            _ => otherwise(Value)
        };

    public void Match(Action onThisMonth,
        Action onThisWeek,
        Action onOneWeekAgo,
        Action onTwoWeeksAgo,
        Action onOneMonthAgo,
        Action onTwoMonthsAgo,
        Action<string> otherwise)
    {
        if (this == ThisMonth) onThisMonth();
        else if (this == ThisWeek) onThisWeek();
        else if (this == OneWeekAgo) onOneWeekAgo();
        else if (this == TwoWeeksAgo) onTwoWeeksAgo();
        else if (this == OneMonthAgo) onOneMonthAgo();
        else if (this == TwoMonthsAgo) onTwoMonthsAgo();
        else otherwise(Value);
    }
}
