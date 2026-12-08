using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateFeaturedResultsSet>))]
public sealed class XAmzTargetCreateFeaturedResultsSet : OpenStringEnum<XAmzTargetCreateFeaturedResultsSet>
{
    private XAmzTargetCreateFeaturedResultsSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateFeaturedResultsSet AwsKendraFrontendServiceCreateFeaturedResultsSet = new(
        "AWSKendraFrontendService.CreateFeaturedResultsSet");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceCreateFeaturedResultsSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceCreateFeaturedResultsSet => onAwsKendraFrontendServiceCreateFeaturedResultsSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceCreateFeaturedResultsSet, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceCreateFeaturedResultsSet) onAwsKendraFrontendServiceCreateFeaturedResultsSet();
        else otherwise(Value);
    }
}
