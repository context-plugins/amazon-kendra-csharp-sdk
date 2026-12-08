using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// Whether to allow or deny document access to the principal.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Access>))]
public sealed class Access : OpenStringEnum<Access>
{
    private Access(string value) : base(value)
    {
    }

    public static readonly Access Allow = new("ALLOW");

    public static readonly Access Deny = new("DENY");

    public TResult Match<TResult>(Func<TResult> onAllow, Func<TResult> onDeny, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Allow => onAllow(),
            _ when this == Deny => onDeny(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllow, Action onDeny, Action<string> otherwise)
    {
        if (this == Allow) onAllow();
        else if (this == Deny) onDeny();
        else otherwise(Value);
    }
}
