using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The current status of the index. When the value is ACTIVE, the index is ready for use. If the Status field value is FAILED, the ErrorMessage field contains a message that explains why.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsKendraFrontendServiceIndexesApi>))]
public sealed class StatusAwsKendraFrontendServiceIndexesApi : OpenStringEnum<StatusAwsKendraFrontendServiceIndexesApi>
{
    private StatusAwsKendraFrontendServiceIndexesApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsKendraFrontendServiceIndexesApi Creating = new("CREATING");

    public static readonly StatusAwsKendraFrontendServiceIndexesApi Active = new("ACTIVE");

    public static readonly StatusAwsKendraFrontendServiceIndexesApi Deleting = new("DELETING");

    public static readonly StatusAwsKendraFrontendServiceIndexesApi Failed = new("FAILED");

    public static readonly StatusAwsKendraFrontendServiceIndexesApi Updating = new("UPDATING");

    public static readonly StatusAwsKendraFrontendServiceIndexesApi SystemUpdating = new("SYSTEM_UPDATING");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onDeleting,
        Func<TResult> onFailed,
        Func<TResult> onUpdating,
        Func<TResult> onSystemUpdating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Deleting => onDeleting(),
            _ when this == Failed => onFailed(),
            _ when this == Updating => onUpdating(),
            _ when this == SystemUpdating => onSystemUpdating(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onDeleting,
        Action onFailed,
        Action onUpdating,
        Action onSystemUpdating,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Deleting) onDeleting();
        else if (this == Failed) onFailed();
        else if (this == Updating) onUpdating();
        else if (this == SystemUpdating) onSystemUpdating();
        else otherwise(Value);
    }
}
