using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The current status of the set of featured results. When the value is ACTIVE, featured results are ready for use. You can still configure your settings before setting the status to ACTIVE. You can set the status to ACTIVE or INACTIVE using the UpdateFeaturedResultsSet API. The queries you specify for featured results must be unique per featured results set for each index, whether the status is ACTIVE or INACTIVE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsKendraFrontendServiceFeaturedResultsSetApi>))]
public sealed class StatusAwsKendraFrontendServiceFeaturedResultsSetApi : OpenStringEnum<StatusAwsKendraFrontendServiceFeaturedResultsSetApi>
{
    private StatusAwsKendraFrontendServiceFeaturedResultsSetApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsKendraFrontendServiceFeaturedResultsSetApi Active = new("ACTIVE");

    public static readonly StatusAwsKendraFrontendServiceFeaturedResultsSetApi Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onInactive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
