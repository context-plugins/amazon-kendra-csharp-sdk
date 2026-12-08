using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The current status of the thesaurus. When the value is ACTIVE, queries are able to use the thesaurus. If the Status field value is FAILED, the ErrorMessage field provides more information. If the status is ACTIVE_BUT_UPDATE_FAILED, it means that Amazon Kendra could not ingest the new thesaurus file. The old thesaurus file is still active.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsKendraFrontendServiceThesaurusApi>))]
public sealed class StatusAwsKendraFrontendServiceThesaurusApi : OpenStringEnum<StatusAwsKendraFrontendServiceThesaurusApi>
{
    private StatusAwsKendraFrontendServiceThesaurusApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsKendraFrontendServiceThesaurusApi Creating = new("CREATING");

    public static readonly StatusAwsKendraFrontendServiceThesaurusApi Active = new("ACTIVE");

    public static readonly StatusAwsKendraFrontendServiceThesaurusApi Deleting = new("DELETING");

    public static readonly StatusAwsKendraFrontendServiceThesaurusApi Updating = new("UPDATING");

    public static readonly StatusAwsKendraFrontendServiceThesaurusApi ActiveButUpdateFailed = new(
        "ACTIVE_BUT_UPDATE_FAILED");

    public static readonly StatusAwsKendraFrontendServiceThesaurusApi Failed = new("FAILED");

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
