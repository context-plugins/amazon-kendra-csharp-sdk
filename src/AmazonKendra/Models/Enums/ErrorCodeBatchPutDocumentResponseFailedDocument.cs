using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The type of error that caused the document to fail to be indexed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCodeBatchPutDocumentResponseFailedDocument>))]
public sealed class ErrorCodeBatchPutDocumentResponseFailedDocument : OpenStringEnum<ErrorCodeBatchPutDocumentResponseFailedDocument>
{
    private ErrorCodeBatchPutDocumentResponseFailedDocument(string value) : base(value)
    {
    }

    public static readonly ErrorCodeBatchPutDocumentResponseFailedDocument InternalError = new("InternalError");

    public static readonly ErrorCodeBatchPutDocumentResponseFailedDocument InvalidRequest = new("InvalidRequest");

    public TResult Match<TResult>(Func<TResult> onInternalError,
        Func<TResult> onInvalidRequest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InternalError => onInternalError(),
            _ when this == InvalidRequest => onInvalidRequest(),
            _ => otherwise(Value)
        };

    public void Match(Action onInternalError, Action onInvalidRequest, Action<string> otherwise)
    {
        if (this == InternalError) onInternalError();
        else if (this == InvalidRequest) onInvalidRequest();
        else otherwise(Value);
    }
}
