using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The condition operator. For example, you can use 'Contains' to partially match a string.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Operator>))]
public sealed class Operator : OpenStringEnum<Operator>
{
    private Operator(string value) : base(value)
    {
    }

    public static readonly Operator GreaterThan = new("GreaterThan");

    public static readonly Operator GreaterThanOrEquals = new("GreaterThanOrEquals");

    public static readonly Operator LessThan = new("LessThan");

    public static readonly Operator LessThanOrEquals = new("LessThanOrEquals");

    public static readonly Operator EqualsMember = new("Equals");

    public static readonly Operator NotEquals = new("NotEquals");

    public static readonly Operator Contains = new("Contains");

    public static readonly Operator NotContains = new("NotContains");

    public static readonly Operator Exists = new("Exists");

    public static readonly Operator NotExists = new("NotExists");

    public static readonly Operator BeginsWith = new("BeginsWith");

    public TResult Match<TResult>(Func<TResult> onGreaterThan,
        Func<TResult> onGreaterThanOrEquals,
        Func<TResult> onLessThan,
        Func<TResult> onLessThanOrEquals,
        Func<TResult> onEqualsMember,
        Func<TResult> onNotEquals,
        Func<TResult> onContains,
        Func<TResult> onNotContains,
        Func<TResult> onExists,
        Func<TResult> onNotExists,
        Func<TResult> onBeginsWith,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GreaterThan => onGreaterThan(),
            _ when this == GreaterThanOrEquals => onGreaterThanOrEquals(),
            _ when this == LessThan => onLessThan(),
            _ when this == LessThanOrEquals => onLessThanOrEquals(),
            _ when this == EqualsMember => onEqualsMember(),
            _ when this == NotEquals => onNotEquals(),
            _ when this == Contains => onContains(),
            _ when this == NotContains => onNotContains(),
            _ when this == Exists => onExists(),
            _ when this == NotExists => onNotExists(),
            _ when this == BeginsWith => onBeginsWith(),
            _ => otherwise(Value)
        };

    public void Match(Action onGreaterThan,
        Action onGreaterThanOrEquals,
        Action onLessThan,
        Action onLessThanOrEquals,
        Action onEqualsMember,
        Action onNotEquals,
        Action onContains,
        Action onNotContains,
        Action onExists,
        Action onNotExists,
        Action onBeginsWith,
        Action<string> otherwise)
    {
        if (this == GreaterThan) onGreaterThan();
        else if (this == GreaterThanOrEquals) onGreaterThanOrEquals();
        else if (this == LessThan) onLessThan();
        else if (this == LessThanOrEquals) onLessThanOrEquals();
        else if (this == EqualsMember) onEqualsMember();
        else if (this == NotEquals) onNotEquals();
        else if (this == Contains) onContains();
        else if (this == NotContains) onNotContains();
        else if (this == Exists) onExists();
        else if (this == NotExists) onNotExists();
        else if (this == BeginsWith) onBeginsWith();
        else otherwise(Value);
    }
}
