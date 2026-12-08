using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The current status of the rescore execution plan. When the value is ACTIVE, the rescore execution plan is ready for use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusRescoreExecutionPlanSummary>))]
public sealed class StatusRescoreExecutionPlanSummary : OpenStringEnum<StatusRescoreExecutionPlanSummary>
{
    private StatusRescoreExecutionPlanSummary(string value) : base(value)
    {
    }

    public static readonly StatusRescoreExecutionPlanSummary Creating = new("CREATING");

    public static readonly StatusRescoreExecutionPlanSummary Updating = new("UPDATING");

    public static readonly StatusRescoreExecutionPlanSummary Active = new("ACTIVE");

    public static readonly StatusRescoreExecutionPlanSummary Deleting = new("DELETING");

    public static readonly StatusRescoreExecutionPlanSummary Failed = new("FAILED");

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
