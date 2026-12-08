using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// Whether you want to connect to SharePoint Online using basic authentication of user name and password, or OAuth authentication of user name, password, client ID, and client secret, or AD App-only authentication of client secret.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthenticationTypeSharePointConfiguration>))]
public sealed class AuthenticationTypeSharePointConfiguration : OpenStringEnum<AuthenticationTypeSharePointConfiguration>
{
    private AuthenticationTypeSharePointConfiguration(string value) : base(value)
    {
    }

    public static readonly AuthenticationTypeSharePointConfiguration HttpBasic = new("HTTP_BASIC");

    public static readonly AuthenticationTypeSharePointConfiguration Oauth2 = new("OAUTH2");

    public TResult Match<TResult>(Func<TResult> onHttpBasic, Func<TResult> onOauth2, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == HttpBasic => onHttpBasic(),
            _ when this == Oauth2 => onOauth2(),
            _ => otherwise(Value)
        };

    public void Match(Action onHttpBasic, Action onOauth2, Action<string> otherwise)
    {
        if (this == HttpBasic) onHttpBasic();
        else if (this == Oauth2) onOauth2();
        else otherwise(Value);
    }
}
