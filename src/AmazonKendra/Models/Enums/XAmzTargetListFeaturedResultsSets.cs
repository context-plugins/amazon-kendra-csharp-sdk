using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListFeaturedResultsSets>))]
public sealed class XAmzTargetListFeaturedResultsSets : OpenStringEnum<XAmzTargetListFeaturedResultsSets>
{
    private XAmzTargetListFeaturedResultsSets(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListFeaturedResultsSets AwsKendraFrontendServiceListFeaturedResultsSets = new(
        "AWSKendraFrontendService.ListFeaturedResultsSets");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceListFeaturedResultsSets,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceListFeaturedResultsSets => onAwsKendraFrontendServiceListFeaturedResultsSets(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceListFeaturedResultsSets, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceListFeaturedResultsSets) onAwsKendraFrontendServiceListFeaturedResultsSets();
        else otherwise(Value);
    }
}
