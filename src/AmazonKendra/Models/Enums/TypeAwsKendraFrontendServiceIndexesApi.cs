using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The data type of the index field.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsKendraFrontendServiceIndexesApi>))]
public sealed class TypeAwsKendraFrontendServiceIndexesApi : OpenStringEnum<TypeAwsKendraFrontendServiceIndexesApi>
{
    private TypeAwsKendraFrontendServiceIndexesApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsKendraFrontendServiceIndexesApi StringValue = new("STRING_VALUE");

    public static readonly TypeAwsKendraFrontendServiceIndexesApi StringListValue = new("STRING_LIST_VALUE");

    public static readonly TypeAwsKendraFrontendServiceIndexesApi LongValue = new("LONG_VALUE");

    public static readonly TypeAwsKendraFrontendServiceIndexesApi DateValue = new("DATE_VALUE");

    public TResult Match<TResult>(Func<TResult> onStringValue,
        Func<TResult> onStringListValue,
        Func<TResult> onLongValue,
        Func<TResult> onDateValue,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == StringValue => onStringValue(),
            _ when this == StringListValue => onStringListValue(),
            _ when this == LongValue => onLongValue(),
            _ when this == DateValue => onDateValue(),
            _ => otherwise(Value)
        };

    public void Match(Action onStringValue,
        Action onStringListValue,
        Action onLongValue,
        Action onDateValue,
        Action<string> otherwise)
    {
        if (this == StringValue) onStringValue();
        else if (this == StringListValue) onStringListValue();
        else if (this == LongValue) onLongValue();
        else if (this == DateValue) onDateValue();
        else otherwise(Value);
    }
}
