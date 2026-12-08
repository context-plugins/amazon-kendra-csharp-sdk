using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The type of endpoint for your Amazon Kendra experience. The type currently available is HOME, which is a unique and fully hosted URL to the home page of your Amazon Kendra experience.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EndpointType>))]
public sealed class EndpointType : OpenStringEnum<EndpointType>
{
    private EndpointType(string value) : base(value)
    {
    }

    public static readonly EndpointType Home = new("HOME");

    public TResult Match<TResult>(Func<TResult> onHome, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Home => onHome(),
            _ => otherwise(Value)
        };

    public void Match(Action onHome, Action<string> otherwise)
    {
        if (this == Home) onHome();
        else otherwise(Value);
    }
}
