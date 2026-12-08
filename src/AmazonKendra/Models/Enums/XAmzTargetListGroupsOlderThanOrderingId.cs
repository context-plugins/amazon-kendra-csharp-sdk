using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListGroupsOlderThanOrderingId>))]
public sealed class XAmzTargetListGroupsOlderThanOrderingId : OpenStringEnum<XAmzTargetListGroupsOlderThanOrderingId>
{
    private XAmzTargetListGroupsOlderThanOrderingId(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListGroupsOlderThanOrderingId AwsKendraFrontendServiceListGroupsOlderThanOrderingId = new(
        "AWSKendraFrontendService.ListGroupsOlderThanOrderingId");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceListGroupsOlderThanOrderingId,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceListGroupsOlderThanOrderingId => onAwsKendraFrontendServiceListGroupsOlderThanOrderingId(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceListGroupsOlderThanOrderingId, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceListGroupsOlderThanOrderingId) onAwsKendraFrontendServiceListGroupsOlderThanOrderingId();
        else otherwise(Value);
    }
}
