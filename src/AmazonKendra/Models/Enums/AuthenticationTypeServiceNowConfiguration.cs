using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The type of authentication used to connect to the ServiceNow instance. If you choose HTTP_BASIC, Amazon Kendra is authenticated using the user name and password provided in the Secrets Manager secret in the SecretArn field. If you choose OAUTH2, Amazon Kendra is authenticated using the credentials of client ID, client secret, user name and password. When you use OAUTH2 authentication, you must generate a token and a client secret using the ServiceNow console. For more information, see Using a ServiceNow data source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthenticationTypeServiceNowConfiguration>))]
public sealed class AuthenticationTypeServiceNowConfiguration : OpenStringEnum<AuthenticationTypeServiceNowConfiguration>
{
    private AuthenticationTypeServiceNowConfiguration(string value) : base(value)
    {
    }

    public static readonly AuthenticationTypeServiceNowConfiguration HttpBasic = new("HTTP_BASIC");

    public static readonly AuthenticationTypeServiceNowConfiguration Oauth2 = new("OAUTH2");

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
