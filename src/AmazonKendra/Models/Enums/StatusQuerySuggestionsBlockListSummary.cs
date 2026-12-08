using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The status of the block list.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusQuerySuggestionsBlockListSummary>))]
public sealed class StatusQuerySuggestionsBlockListSummary : OpenStringEnum<StatusQuerySuggestionsBlockListSummary>
{
    private StatusQuerySuggestionsBlockListSummary(string value) : base(value)
    {
    }

    public static readonly StatusQuerySuggestionsBlockListSummary Active = new("ACTIVE");

    public static readonly StatusQuerySuggestionsBlockListSummary Creating = new("CREATING");

    public static readonly StatusQuerySuggestionsBlockListSummary Deleting = new("DELETING");

    public static readonly StatusQuerySuggestionsBlockListSummary Updating = new("UPDATING");

    public static readonly StatusQuerySuggestionsBlockListSummary ActiveButUpdateFailed = new(
        "ACTIVE_BUT_UPDATE_FAILED");

    public static readonly StatusQuerySuggestionsBlockListSummary Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onCreating,
        Func<TResult> onDeleting,
        Func<TResult> onUpdating,
        Func<TResult> onActiveButUpdateFailed,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Creating => onCreating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Updating => onUpdating(),
            _ when this == ActiveButUpdateFailed => onActiveButUpdateFailed(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onCreating,
        Action onDeleting,
        Action onUpdating,
        Action onActiveButUpdateFailed,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Creating) onCreating();
        else if (this == Deleting) onDeleting();
        else if (this == Updating) onUpdating();
        else if (this == ActiveButUpdateFailed) onActiveButUpdateFailed();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
