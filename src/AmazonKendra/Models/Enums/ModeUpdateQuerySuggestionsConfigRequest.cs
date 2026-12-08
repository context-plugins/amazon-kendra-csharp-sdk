using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// Set the mode to ENABLED or LEARN_ONLY. By default, Amazon Kendra enables query suggestions. LEARN_ONLY mode allows you to turn off query suggestions. You can to update this at any time. In LEARN_ONLY mode, Amazon Kendra continues to learn from new queries to keep suggestions up to date for when you are ready to switch to ENABLED mode again.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModeUpdateQuerySuggestionsConfigRequest>))]
public sealed class ModeUpdateQuerySuggestionsConfigRequest : OpenStringEnum<ModeUpdateQuerySuggestionsConfigRequest>
{
    private ModeUpdateQuerySuggestionsConfigRequest(string value) : base(value)
    {
    }

    public static readonly ModeUpdateQuerySuggestionsConfigRequest Enabled = new("ENABLED");

    public static readonly ModeUpdateQuerySuggestionsConfigRequest LearnOnly = new("LEARN_ONLY");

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
