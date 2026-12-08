using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The status of the data source. When the status is ACTIVE the data source is ready to use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsKendraFrontendServiceDataSourcesApi>))]
public sealed class StatusAwsKendraFrontendServiceDataSourcesApi : OpenStringEnum<StatusAwsKendraFrontendServiceDataSourcesApi>
{
    private StatusAwsKendraFrontendServiceDataSourcesApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsKendraFrontendServiceDataSourcesApi Creating = new("CREATING");

    public static readonly StatusAwsKendraFrontendServiceDataSourcesApi Deleting = new("DELETING");

    public static readonly StatusAwsKendraFrontendServiceDataSourcesApi Failed = new("FAILED");

    public static readonly StatusAwsKendraFrontendServiceDataSourcesApi Updating = new("UPDATING");

    public static readonly StatusAwsKendraFrontendServiceDataSourcesApi Active = new("ACTIVE");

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
