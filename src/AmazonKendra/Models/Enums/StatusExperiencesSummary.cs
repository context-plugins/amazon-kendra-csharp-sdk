using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The processing status of your Amazon Kendra experience.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusExperiencesSummary>))]
public sealed class StatusExperiencesSummary : OpenStringEnum<StatusExperiencesSummary>
{
    private StatusExperiencesSummary(string value) : base(value)
    {
    }

    public static readonly StatusExperiencesSummary Creating = new("CREATING");

    public static readonly StatusExperiencesSummary Active = new("ACTIVE");

    public static readonly StatusExperiencesSummary Deleting = new("DELETING");

    public static readonly StatusExperiencesSummary Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onDeleting,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Deleting => onDeleting(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating, Action onActive, Action onDeleting, Action onFailed, Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Deleting) onDeleting();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
