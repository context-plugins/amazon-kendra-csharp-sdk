using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IncludedState>))]
public sealed class IncludedState : OpenStringEnum<IncludedState>
{
    private IncludedState(string value) : base(value)
    {
    }

    public static readonly IncludedState Draft = new("DRAFT");

    public static readonly IncludedState Published = new("PUBLISHED");

    public static readonly IncludedState Archived = new("ARCHIVED");

    public TResult Match<TResult>(Func<TResult> onDraft,
        Func<TResult> onPublished,
        Func<TResult> onArchived,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == Published => onPublished(),
            _ when this == Archived => onArchived(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft, Action onPublished, Action onArchived, Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == Published) onPublished();
        else if (this == Archived) onArchived();
        else otherwise(Value);
    }
}
