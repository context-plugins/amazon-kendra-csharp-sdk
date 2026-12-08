using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The type of GitHub service you want to connect to—GitHub Enterprise Cloud (SaaS) or GitHub Enterprise Server (on premises).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeGitHubConfiguration>))]
public sealed class TypeGitHubConfiguration : OpenStringEnum<TypeGitHubConfiguration>
{
    private TypeGitHubConfiguration(string value) : base(value)
    {
    }

    public static readonly TypeGitHubConfiguration Saas = new("SAAS");

    public static readonly TypeGitHubConfiguration OnPremise = new("ON_PREMISE");

    public TResult Match<TResult>(Func<TResult> onSaas, Func<TResult> onOnPremise, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Saas => onSaas(),
            _ when this == OnPremise => onOnPremise(),
            _ => otherwise(Value)
        };

    public void Match(Action onSaas, Action onOnPremise, Action<string> otherwise)
    {
        if (this == Saas) onSaas();
        else if (this == OnPremise) onOnPremise();
        else otherwise(Value);
    }
}
