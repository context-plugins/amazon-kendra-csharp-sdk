using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// You can set the mode to ACTIVE or INACTIVE. You must also set SuggestionTypes as either QUERY or DOCUMENT_ATTRIBUTES and then call GetQuerySuggestions. If Mode to use query history is set to ENABLED when calling UpdateQuerySuggestionsConfig and AttributeSuggestionsMode to use fields/attributes is set to ACTIVE, and you haven't set your SuggestionTypes preference to DOCUMENT_ATTRIBUTES, then Amazon Kendra uses the query history.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeSuggestionsModeAttributeSuggestionsUpdateConfig>))]
public sealed class AttributeSuggestionsModeAttributeSuggestionsUpdateConfig : OpenStringEnum<AttributeSuggestionsModeAttributeSuggestionsUpdateConfig>
{
    private AttributeSuggestionsModeAttributeSuggestionsUpdateConfig(string value) : base(value)
    {
    }

    public static readonly AttributeSuggestionsModeAttributeSuggestionsUpdateConfig Active = new("ACTIVE");

    public static readonly AttributeSuggestionsModeAttributeSuggestionsUpdateConfig Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onInactive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
