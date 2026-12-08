using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The status of the thesaurus.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusThesaurusSummary>))]
public sealed class StatusThesaurusSummary : OpenStringEnum<StatusThesaurusSummary>
{
    private StatusThesaurusSummary(string value) : base(value)
    {
    }

    public static readonly StatusThesaurusSummary Creating = new("CREATING");

    public static readonly StatusThesaurusSummary Active = new("ACTIVE");

    public static readonly StatusThesaurusSummary Deleting = new("DELETING");

    public static readonly StatusThesaurusSummary Updating = new("UPDATING");

    public static readonly StatusThesaurusSummary ActiveButUpdateFailed = new("ACTIVE_BUT_UPDATE_FAILED");

    public static readonly StatusThesaurusSummary Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onDeleting,
        Func<TResult> onUpdating,
        Func<TResult> onActiveButUpdateFailed,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Deleting => onDeleting(),
            _ when this == Updating => onUpdating(),
            _ when this == ActiveButUpdateFailed => onActiveButUpdateFailed(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onDeleting,
        Action onUpdating,
        Action onActiveButUpdateFailed,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Deleting) onDeleting();
        else if (this == Updating) onUpdating();
        else if (this == ActiveButUpdateFailed) onActiveButUpdateFailed();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
