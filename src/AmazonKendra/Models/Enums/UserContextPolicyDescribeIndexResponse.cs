using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The user context policy for the Amazon Kendra index.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UserContextPolicyDescribeIndexResponse>))]
public sealed class UserContextPolicyDescribeIndexResponse : OpenStringEnum<UserContextPolicyDescribeIndexResponse>
{
    private UserContextPolicyDescribeIndexResponse(string value) : base(value)
    {
    }

    public static readonly UserContextPolicyDescribeIndexResponse AttributeFilter = new("ATTRIBUTE_FILTER");

    public static readonly UserContextPolicyDescribeIndexResponse UserToken = new("USER_TOKEN");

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
