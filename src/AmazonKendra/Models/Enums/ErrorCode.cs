using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// If the Status field is set to FAILED, the ErrorCode field indicates the reason the synchronization failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCode>))]
public sealed class ErrorCode : OpenStringEnum<ErrorCode>
{
    private ErrorCode(string value) : base(value)
    {
    }

    public static readonly ErrorCode InternalError = new("InternalError");

    public static readonly ErrorCode InvalidRequest = new("InvalidRequest");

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
