using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The current status of the rescore execution plan. When the value is ACTIVE, the rescore execution plan is ready for use. If the Status field value is FAILED, the ErrorMessage field contains a message that explains why.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsKendraFrontendServiceRescoreExecutionPlanApi>))]
public sealed class StatusAwsKendraFrontendServiceRescoreExecutionPlanApi : OpenStringEnum<StatusAwsKendraFrontendServiceRescoreExecutionPlanApi>
{
    private StatusAwsKendraFrontendServiceRescoreExecutionPlanApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsKendraFrontendServiceRescoreExecutionPlanApi Creating = new("CREATING");

    public static readonly StatusAwsKendraFrontendServiceRescoreExecutionPlanApi Updating = new("UPDATING");

    public static readonly StatusAwsKendraFrontendServiceRescoreExecutionPlanApi Active = new("ACTIVE");

    public static readonly StatusAwsKendraFrontendServiceRescoreExecutionPlanApi Deleting = new("DELETING");

    public static readonly StatusAwsKendraFrontendServiceRescoreExecutionPlanApi Failed = new("FAILED");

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
