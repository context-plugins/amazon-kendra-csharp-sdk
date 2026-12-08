using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The current processing status of your Amazon Kendra experience. When the status is ACTIVE, your Amazon Kendra experience is ready to use. When the status is FAILED, the ErrorMessage field contains the reason that this failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsKendraFrontendServiceExperienceApi>))]
public sealed class StatusAwsKendraFrontendServiceExperienceApi : OpenStringEnum<StatusAwsKendraFrontendServiceExperienceApi>
{
    private StatusAwsKendraFrontendServiceExperienceApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsKendraFrontendServiceExperienceApi Creating = new("CREATING");

    public static readonly StatusAwsKendraFrontendServiceExperienceApi Active = new("ACTIVE");

    public static readonly StatusAwsKendraFrontendServiceExperienceApi Deleting = new("DELETING");

    public static readonly StatusAwsKendraFrontendServiceExperienceApi Failed = new("FAILED");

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
