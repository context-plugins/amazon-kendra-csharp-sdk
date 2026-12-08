using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The location of the key.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KeyLocation>))]
public sealed class KeyLocation : OpenStringEnum<KeyLocation>
{
    private KeyLocation(string value) : base(value)
    {
    }

    public static readonly KeyLocation Url = new("URL");

    public static readonly KeyLocation SecretManager = new("SECRET_MANAGER");

    public TResult Match<TResult>(Func<TResult> onUrl,
        Func<TResult> onSecretManager,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Url => onUrl(),
            _ when this == SecretManager => onSecretManager(),
            _ => otherwise(Value)
        };

    public void Match(Action onUrl, Action onSecretManager, Action<string> otherwise)
    {
        if (this == Url) onUrl();
        else if (this == SecretManager) onSecretManager();
        else otherwise(Value);
    }
}
