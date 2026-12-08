using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// Whether you want to connect to Confluence using basic authentication of user name and password, or a personal access token. You can use a personal access token for Confluence Server.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthenticationType>))]
public sealed class AuthenticationType : OpenStringEnum<AuthenticationType>
{
    private AuthenticationType(string value) : base(value)
    {
    }

    public static readonly AuthenticationType HttpBasic = new("HTTP_BASIC");

    public static readonly AuthenticationType Pat = new("PAT");

    public TResult Match<TResult>(Func<TResult> onHttpBasic, Func<TResult> onPat, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == HttpBasic => onHttpBasic(),
            _ when this == Pat => onPat(),
            _ => otherwise(Value)
        };

    public void Match(Action onHttpBasic, Action onPat, Action<string> otherwise)
    {
        if (this == HttpBasic) onHttpBasic();
        else if (this == Pat) onPat();
        else otherwise(Value);
    }
}
