using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SuggestionType>))]
public sealed class SuggestionType : OpenStringEnum<SuggestionType>
{
    private SuggestionType(string value) : base(value)
    {
    }

    public static readonly SuggestionType Query = new("QUERY");

    public static readonly SuggestionType DocumentAttributes = new("DOCUMENT_ATTRIBUTES");

    public TResult Match<TResult>(Func<TResult> onQuery,
        Func<TResult> onDocumentAttributes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Query => onQuery(),
            _ when this == DocumentAttributes => onDocumentAttributes(),
            _ => otherwise(Value)
        };

    public void Match(Action onQuery, Action onDocumentAttributes, Action<string> otherwise)
    {
        if (this == Query) onQuery();
        else if (this == DocumentAttributes) onDocumentAttributes();
        else otherwise(Value);
    }
}
