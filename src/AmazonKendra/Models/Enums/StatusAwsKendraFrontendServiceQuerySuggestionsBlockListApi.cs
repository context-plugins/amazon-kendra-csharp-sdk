using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The current status of the block list. When the value is ACTIVE, the block list is ready for use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsKendraFrontendServiceQuerySuggestionsBlockListApi>))]
public sealed class StatusAwsKendraFrontendServiceQuerySuggestionsBlockListApi : OpenStringEnum<StatusAwsKendraFrontendServiceQuerySuggestionsBlockListApi>
{
    private StatusAwsKendraFrontendServiceQuerySuggestionsBlockListApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsKendraFrontendServiceQuerySuggestionsBlockListApi Active = new("ACTIVE");

    public static readonly StatusAwsKendraFrontendServiceQuerySuggestionsBlockListApi Creating = new("CREATING");

    public static readonly StatusAwsKendraFrontendServiceQuerySuggestionsBlockListApi Deleting = new("DELETING");

    public static readonly StatusAwsKendraFrontendServiceQuerySuggestionsBlockListApi Updating = new("UPDATING");

    public static readonly StatusAwsKendraFrontendServiceQuerySuggestionsBlockListApi ActiveButUpdateFailed = new(
        "ACTIVE_BUT_UPDATE_FAILED");

    public static readonly StatusAwsKendraFrontendServiceQuerySuggestionsBlockListApi Failed = new("FAILED");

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
