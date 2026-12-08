using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The user context policy. If you're using an Amazon Kendra Gen AI Enterprise Edition index, you can only use ATTRIBUTE_FILTER to filter search results by user context. If you're using an Amazon Kendra Gen AI Enterprise Edition index and you try to use USER_TOKEN to configure user context policy, Amazon Kendra returns a ValidationException error.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UserContextPolicyUpdateIndexRequest>))]
public sealed class UserContextPolicyUpdateIndexRequest : OpenStringEnum<UserContextPolicyUpdateIndexRequest>
{
    private UserContextPolicyUpdateIndexRequest(string value) : base(value)
    {
    }

    public static readonly UserContextPolicyUpdateIndexRequest AttributeFilter = new("ATTRIBUTE_FILTER");

    public static readonly UserContextPolicyUpdateIndexRequest UserToken = new("USER_TOKEN");

    public TResult Match<TResult>(Func<TResult> onAttributeFilter,
        Func<TResult> onUserToken,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AttributeFilter => onAttributeFilter(),
            _ when this == UserToken => onUserToken(),
            _ => otherwise(Value)
        };

    public void Match(Action onAttributeFilter, Action onUserToken, Action<string> otherwise)
    {
        if (this == AttributeFilter) onAttributeFilter();
        else if (this == UserToken) onUserToken();
        else otherwise(Value);
    }
}
