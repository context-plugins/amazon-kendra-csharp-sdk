using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The error code for why the set of featured results couldn't be removed from the index.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCodeAwsKendraFrontendServiceFeaturedResultsSetApi>))]
public sealed class ErrorCodeAwsKendraFrontendServiceFeaturedResultsSetApi : OpenStringEnum<ErrorCodeAwsKendraFrontendServiceFeaturedResultsSetApi>
{
    private ErrorCodeAwsKendraFrontendServiceFeaturedResultsSetApi(string value) : base(value)
    {
    }

    public static readonly ErrorCodeAwsKendraFrontendServiceFeaturedResultsSetApi InternalError = new("InternalError");

    public static readonly ErrorCodeAwsKendraFrontendServiceFeaturedResultsSetApi InvalidRequest = new(
        "InvalidRequest");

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
