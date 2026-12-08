using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The status of the FAQ. It is ready to use when the status is ACTIVE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsKendraFrontendServiceFaqsApi>))]
public sealed class StatusAwsKendraFrontendServiceFaqsApi : OpenStringEnum<StatusAwsKendraFrontendServiceFaqsApi>
{
    private StatusAwsKendraFrontendServiceFaqsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsKendraFrontendServiceFaqsApi Creating = new("CREATING");

    public static readonly StatusAwsKendraFrontendServiceFaqsApi Updating = new("UPDATING");

    public static readonly StatusAwsKendraFrontendServiceFaqsApi Active = new("ACTIVE");

    public static readonly StatusAwsKendraFrontendServiceFaqsApi Deleting = new("DELETING");

    public static readonly StatusAwsKendraFrontendServiceFaqsApi Failed = new("FAILED");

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
