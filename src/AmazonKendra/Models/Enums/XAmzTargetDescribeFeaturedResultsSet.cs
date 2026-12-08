using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeFeaturedResultsSet>))]
public sealed class XAmzTargetDescribeFeaturedResultsSet : OpenStringEnum<XAmzTargetDescribeFeaturedResultsSet>
{
    private XAmzTargetDescribeFeaturedResultsSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeFeaturedResultsSet AwsKendraFrontendServiceDescribeFeaturedResultsSet = new(
        "AWSKendraFrontendService.DescribeFeaturedResultsSet");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceDescribeFeaturedResultsSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceDescribeFeaturedResultsSet => onAwsKendraFrontendServiceDescribeFeaturedResultsSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceDescribeFeaturedResultsSet, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceDescribeFeaturedResultsSet) onAwsKendraFrontendServiceDescribeFeaturedResultsSet();
        else otherwise(Value);
    }
}
