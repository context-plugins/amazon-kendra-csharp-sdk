using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// Determines whether Amazon Kendra encloses SQL identifiers for tables and column names in double quotes (") when making a database query. By default, Amazon Kendra passes SQL identifiers the way that they are entered into the data source configuration. It does not change the case of identifiers or enclose them in quotes. PostgreSQL internally converts uppercase characters to lower case characters in identifiers unless they are quoted. Choosing this option encloses identifiers in quotes so that PostgreSQL does not convert the character's case. For MySQL databases, you must enable the ansi_quotes
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QueryIdentifiersEnclosingOption>))]
public sealed class QueryIdentifiersEnclosingOption : OpenStringEnum<QueryIdentifiersEnclosingOption>
{
    private QueryIdentifiersEnclosingOption(string value) : base(value)
    {
    }

    public static readonly QueryIdentifiersEnclosingOption DoubleQuotes = new("DOUBLE_QUOTES");

    public static readonly QueryIdentifiersEnclosingOption None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onDoubleQuotes,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DoubleQuotes => onDoubleQuotes(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onDoubleQuotes, Action onNone, Action<string> otherwise)
    {
        if (this == DoubleQuotes) onDoubleQuotes();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
