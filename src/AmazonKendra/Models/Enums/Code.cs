using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The code used to show the type of warning for the query.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Code>))]
public sealed class Code : OpenStringEnum<Code>
{
    private Code(string value) : base(value)
    {
    }

    public static readonly Code QueryLanguageInvalidSyntax = new("QUERY_LANGUAGE_INVALID_SYNTAX");

    public TResult Match<TResult>(Func<TResult> onQueryLanguageInvalidSyntax, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == QueryLanguageInvalidSyntax => onQueryLanguageInvalidSyntax(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueryLanguageInvalidSyntax, Action<string> otherwise)
    {
        if (this == QueryLanguageInvalidSyntax) onQueryLanguageInvalidSyntax();
        else otherwise(Value);
    }
}
