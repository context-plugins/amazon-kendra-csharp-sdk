using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// A relative ranking for how relevant the response is to the query.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScoreConfidence>))]
public sealed class ScoreConfidence : OpenStringEnum<ScoreConfidence>
{
    private ScoreConfidence(string value) : base(value)
    {
    }

    public static readonly ScoreConfidence VeryHigh = new("VERY_HIGH");

    public static readonly ScoreConfidence High = new("HIGH");

    public static readonly ScoreConfidence Medium = new("MEDIUM");

    public static readonly ScoreConfidence Low = new("LOW");

    public static readonly ScoreConfidence NotAvailable = new("NOT_AVAILABLE");

    public TResult Match<TResult>(Func<TResult> onVeryHigh,
        Func<TResult> onHigh,
        Func<TResult> onMedium,
        Func<TResult> onLow,
        Func<TResult> onNotAvailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VeryHigh => onVeryHigh(),
            _ when this == High => onHigh(),
            _ when this == Medium => onMedium(),
            _ when this == Low => onLow(),
            _ when this == NotAvailable => onNotAvailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onVeryHigh,
        Action onHigh,
        Action onMedium,
        Action onLow,
        Action onNotAvailable,
        Action<string> otherwise)
    {
        if (this == VeryHigh) onVeryHigh();
        else if (this == High) onHigh();
        else if (this == Medium) onMedium();
        else if (this == Low) onLow();
        else if (this == NotAvailable) onNotAvailable();
        else otherwise(Value);
    }
}
