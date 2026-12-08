using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The current processing status of actions for mapping users to their groups. The status can be either PROCESSING, SUCCEEDED, DELETING, DELETED, or FAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsKendraFrontendServicePrincipalMappingApi>))]
public sealed class StatusAwsKendraFrontendServicePrincipalMappingApi : OpenStringEnum<StatusAwsKendraFrontendServicePrincipalMappingApi>
{
    private StatusAwsKendraFrontendServicePrincipalMappingApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsKendraFrontendServicePrincipalMappingApi Failed = new("FAILED");

    public static readonly StatusAwsKendraFrontendServicePrincipalMappingApi Succeeded = new("SUCCEEDED");

    public static readonly StatusAwsKendraFrontendServicePrincipalMappingApi Processing = new("PROCESSING");

    public static readonly StatusAwsKendraFrontendServicePrincipalMappingApi Deleting = new("DELETING");

    public static readonly StatusAwsKendraFrontendServicePrincipalMappingApi Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onFailed,
        Func<TResult> onSucceeded,
        Func<TResult> onProcessing,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Failed => onFailed(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Processing => onProcessing(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailed,
        Action onSucceeded,
        Action onProcessing,
        Action onDeleting,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Failed) onFailed();
        else if (this == Succeeded) onSucceeded();
        else if (this == Processing) onProcessing();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
