using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The current status of the data source connector. When the status is ACTIVE the data source is ready to use. When the status is FAILED, the ErrorMessage field contains the reason that the data source failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDescribeDataSourceResponse>))]
public sealed class StatusDescribeDataSourceResponse : OpenStringEnum<StatusDescribeDataSourceResponse>
{
    private StatusDescribeDataSourceResponse(string value) : base(value)
    {
    }

    public static readonly StatusDescribeDataSourceResponse Creating = new("CREATING");

    public static readonly StatusDescribeDataSourceResponse Deleting = new("DELETING");

    public static readonly StatusDescribeDataSourceResponse Failed = new("FAILED");

    public static readonly StatusDescribeDataSourceResponse Updating = new("UPDATING");

    public static readonly StatusDescribeDataSourceResponse Active = new("ACTIVE");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onDeleting,
        Func<TResult> onFailed,
        Func<TResult> onUpdating,
        Func<TResult> onActive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Failed => onFailed(),
            _ when this == Updating => onUpdating(),
            _ when this == Active => onActive(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onDeleting,
        Action onFailed,
        Action onUpdating,
        Action onActive,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Deleting) onDeleting();
        else if (this == Failed) onFailed();
        else if (this == Updating) onUpdating();
        else if (this == Active) onActive();
        else otherwise(Value);
    }
}
