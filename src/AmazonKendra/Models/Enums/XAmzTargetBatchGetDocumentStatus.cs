using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetBatchGetDocumentStatus>))]
public sealed class XAmzTargetBatchGetDocumentStatus : OpenStringEnum<XAmzTargetBatchGetDocumentStatus>
{
    private XAmzTargetBatchGetDocumentStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetBatchGetDocumentStatus AwsKendraFrontendServiceBatchGetDocumentStatus = new(
        "AWSKendraFrontendService.BatchGetDocumentStatus");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceBatchGetDocumentStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceBatchGetDocumentStatus => onAwsKendraFrontendServiceBatchGetDocumentStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceBatchGetDocumentStatus, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceBatchGetDocumentStatus) onAwsKendraFrontendServiceBatchGetDocumentStatus();
        else otherwise(Value);
    }
}
