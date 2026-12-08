using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsKendraFrontendServiceDocumentsApi>))]
public sealed class XAmzTargetAwsKendraFrontendServiceDocumentsApi : OpenStringEnum<XAmzTargetAwsKendraFrontendServiceDocumentsApi>
{
    private XAmzTargetAwsKendraFrontendServiceDocumentsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsKendraFrontendServiceDocumentsApi AwsKendraFrontendServiceBatchDeleteDocument = new(
        "AWSKendraFrontendService.BatchDeleteDocument");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceBatchDeleteDocument,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceBatchDeleteDocument => onAwsKendraFrontendServiceBatchDeleteDocument(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceBatchDeleteDocument, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceBatchDeleteDocument) onAwsKendraFrontendServiceBatchDeleteDocument();
        else otherwise(Value);
    }
}
