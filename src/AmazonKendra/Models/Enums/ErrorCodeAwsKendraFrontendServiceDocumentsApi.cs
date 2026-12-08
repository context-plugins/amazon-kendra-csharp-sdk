using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The error code for why the document couldn't be removed from the index.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCodeAwsKendraFrontendServiceDocumentsApi>))]
public sealed class ErrorCodeAwsKendraFrontendServiceDocumentsApi : OpenStringEnum<ErrorCodeAwsKendraFrontendServiceDocumentsApi>
{
    private ErrorCodeAwsKendraFrontendServiceDocumentsApi(string value) : base(value)
    {
    }

    public static readonly ErrorCodeAwsKendraFrontendServiceDocumentsApi InternalError = new("InternalError");

    public static readonly ErrorCodeAwsKendraFrontendServiceDocumentsApi InvalidRequest = new("InvalidRequest");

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
