using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// Indicates the source of the error.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCodeBatchGetDocumentStatusResponseError>))]
public sealed class ErrorCodeBatchGetDocumentStatusResponseError : OpenStringEnum<ErrorCodeBatchGetDocumentStatusResponseError>
{
    private ErrorCodeBatchGetDocumentStatusResponseError(string value) : base(value)
    {
    }

    public static readonly ErrorCodeBatchGetDocumentStatusResponseError InternalError = new("InternalError");

    public static readonly ErrorCodeBatchGetDocumentStatusResponseError InvalidRequest = new("InvalidRequest");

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
