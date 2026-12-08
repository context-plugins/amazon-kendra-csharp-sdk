using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The current status of the FAQ. When the status is ACTIVE the FAQ is ready for use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusFaqSummary>))]
public sealed class StatusFaqSummary : OpenStringEnum<StatusFaqSummary>
{
    private StatusFaqSummary(string value) : base(value)
    {
    }

    public static readonly StatusFaqSummary Creating = new("CREATING");

    public static readonly StatusFaqSummary Updating = new("UPDATING");

    public static readonly StatusFaqSummary Active = new("ACTIVE");

    public static readonly StatusFaqSummary Deleting = new("DELETING");

    public static readonly StatusFaqSummary Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onUpdating,
        Func<TResult> onActive,
        Func<TResult> onDeleting,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Updating => onUpdating(),
            _ when this == Active => onActive(),
            _ when this == Deleting => onDeleting(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onUpdating,
        Action onActive,
        Action onDeleting,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Updating) onUpdating();
        else if (this == Active) onActive();
        else if (this == Deleting) onDeleting();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
