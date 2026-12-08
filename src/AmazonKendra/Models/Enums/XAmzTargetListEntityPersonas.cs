using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListEntityPersonas>))]
public sealed class XAmzTargetListEntityPersonas : OpenStringEnum<XAmzTargetListEntityPersonas>
{
    private XAmzTargetListEntityPersonas(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListEntityPersonas AwsKendraFrontendServiceListEntityPersonas = new(
        "AWSKendraFrontendService.ListEntityPersonas");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceListEntityPersonas,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceListEntityPersonas => onAwsKendraFrontendServiceListEntityPersonas(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceListEntityPersonas, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceListEntityPersonas) onAwsKendraFrontendServiceListEntityPersonas();
        else otherwise(Value);
    }
}
