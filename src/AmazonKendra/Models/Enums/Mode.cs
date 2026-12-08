using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// Whether query suggestions are currently in ENABLED mode or LEARN_ONLY mode. By default, Amazon Kendra enables query suggestions.LEARN_ONLY turns off query suggestions for your users. You can change the mode using the UpdateQuerySuggestionsConfig API.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Mode>))]
public sealed class Mode : OpenStringEnum<Mode>
{
    private Mode(string value) : base(value)
    {
    }

    public static readonly Mode Enabled = new("ENABLED");

    public static readonly Mode LearnOnly = new("LEARN_ONLY");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onLearnOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == LearnOnly => onLearnOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onLearnOnly, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == LearnOnly) onLearnOnly();
        else otherwise(Value);
    }
}
