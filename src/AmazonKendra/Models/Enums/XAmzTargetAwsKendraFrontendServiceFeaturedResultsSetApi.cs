using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsKendraFrontendServiceFeaturedResultsSetApi>))]
public sealed class XAmzTargetAwsKendraFrontendServiceFeaturedResultsSetApi : OpenStringEnum<XAmzTargetAwsKendraFrontendServiceFeaturedResultsSetApi>
{
    private XAmzTargetAwsKendraFrontendServiceFeaturedResultsSetApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsKendraFrontendServiceFeaturedResultsSetApi AwsKendraFrontendServiceBatchDeleteFeaturedResultsSet = new(
        "AWSKendraFrontendService.BatchDeleteFeaturedResultsSet");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceBatchDeleteFeaturedResultsSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceBatchDeleteFeaturedResultsSet => onAwsKendraFrontendServiceBatchDeleteFeaturedResultsSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceBatchDeleteFeaturedResultsSet, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceBatchDeleteFeaturedResultsSet) onAwsKendraFrontendServiceBatchDeleteFeaturedResultsSet();
        else otherwise(Value);
    }
}
