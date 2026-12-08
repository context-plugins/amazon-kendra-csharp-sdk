using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetQuery>))]
public sealed class XAmzTargetQuery : OpenStringEnum<XAmzTargetQuery>
{
    private XAmzTargetQuery(string value) : base(value)
    {
    }

    public static readonly XAmzTargetQuery AwsKendraFrontendServiceQuery = new("AWSKendraFrontendService.Query");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceQuery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceQuery => onAwsKendraFrontendServiceQuery(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceQuery, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceQuery) onAwsKendraFrontendServiceQuery();
        else otherwise(Value);
    }
}
