using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetBatchPutDocument>))]
public sealed class XAmzTargetBatchPutDocument : OpenStringEnum<XAmzTargetBatchPutDocument>
{
    private XAmzTargetBatchPutDocument(string value) : base(value)
    {
    }

    public static readonly XAmzTargetBatchPutDocument AwsKendraFrontendServiceBatchPutDocument = new(
        "AWSKendraFrontendService.BatchPutDocument");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceBatchPutDocument,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceBatchPutDocument => onAwsKendraFrontendServiceBatchPutDocument(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceBatchPutDocument, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceBatchPutDocument) onAwsKendraFrontendServiceBatchPutDocument();
        else otherwise(Value);
    }
}
