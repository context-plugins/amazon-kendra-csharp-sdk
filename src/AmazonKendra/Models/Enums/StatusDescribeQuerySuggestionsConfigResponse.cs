using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// Whether the status of query suggestions settings is currently ACTIVE or UPDATING. Active means the current settings apply and Updating means your changed settings are in the process of applying.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDescribeQuerySuggestionsConfigResponse>))]
public sealed class StatusDescribeQuerySuggestionsConfigResponse : OpenStringEnum<StatusDescribeQuerySuggestionsConfigResponse>
{
    private StatusDescribeQuerySuggestionsConfigResponse(string value) : base(value)
    {
    }

    public static readonly StatusDescribeQuerySuggestionsConfigResponse Active = new("ACTIVE");

    public static readonly StatusDescribeQuerySuggestionsConfigResponse Updating = new("UPDATING");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onUpdating, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Updating => onUpdating(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onUpdating, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Updating) onUpdating();
        else otherwise(Value);
    }
}
