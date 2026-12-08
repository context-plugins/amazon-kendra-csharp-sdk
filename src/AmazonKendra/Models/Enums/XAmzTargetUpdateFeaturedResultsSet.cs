using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateFeaturedResultsSet>))]
public sealed class XAmzTargetUpdateFeaturedResultsSet : OpenStringEnum<XAmzTargetUpdateFeaturedResultsSet>
{
    private XAmzTargetUpdateFeaturedResultsSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateFeaturedResultsSet AwsKendraFrontendServiceUpdateFeaturedResultsSet = new(
        "AWSKendraFrontendService.UpdateFeaturedResultsSet");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceUpdateFeaturedResultsSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceUpdateFeaturedResultsSet => onAwsKendraFrontendServiceUpdateFeaturedResultsSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceUpdateFeaturedResultsSet, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceUpdateFeaturedResultsSet) onAwsKendraFrontendServiceUpdateFeaturedResultsSet();
        else otherwise(Value);
    }
}
