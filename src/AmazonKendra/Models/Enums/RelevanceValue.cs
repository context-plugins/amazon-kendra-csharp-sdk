using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// Whether the document was relevant or not relevant to the search.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RelevanceValue>))]
public sealed class RelevanceValue : OpenStringEnum<RelevanceValue>
{
    private RelevanceValue(string value) : base(value)
    {
    }

    public static readonly RelevanceValue Relevant = new("RELEVANT");

    public static readonly RelevanceValue NotRelevant = new("NOT_RELEVANT");

    public TResult Match<TResult>(Func<TResult> onRelevant,
        Func<TResult> onNotRelevant,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Relevant => onRelevant(),
            _ when this == NotRelevant => onNotRelevant(),
            _ => otherwise(Value)
        };

    public void Match(Action onRelevant, Action onNotRelevant, Action<string> otherwise)
    {
        if (this == Relevant) onRelevant();
        else if (this == NotRelevant) onNotRelevant();
        else otherwise(Value);
    }
}
