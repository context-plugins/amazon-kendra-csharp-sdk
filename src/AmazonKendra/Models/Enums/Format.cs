using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// If the Type of document within the response is ANSWER, then it is either a TABLE answer or TEXT answer. If it's a table answer, a table excerpt is returned in TableExcerpt. If it's a text answer, a text excerpt is returned in DocumentExcerpt.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Format>))]
public sealed class Format : OpenStringEnum<Format>
{
    private Format(string value) : base(value)
    {
    }

    public static readonly Format Table = new("TABLE");

    public static readonly Format Text = new("TEXT");

    public TResult Match<TResult>(Func<TResult> onTable, Func<TResult> onText, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Table => onTable(),
            _ when this == Text => onText(),
            _ => otherwise(Value)
        };

    public void Match(Action onTable, Action onText, Action<string> otherwise)
    {
        if (this == Table) onTable();
        else if (this == Text) onText();
        else otherwise(Value);
    }
}
