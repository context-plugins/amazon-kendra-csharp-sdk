using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The user context policy. If you're using an Amazon Kendra Gen AI Enterprise Edition index, you can only use ATTRIBUTE_FILTER to filter search results by user context. If you're using an Amazon Kendra Gen AI Enterprise Edition index and you try to use USER_TOKEN to configure user context policy, Amazon Kendra returns a ValidationException error. ATTRIBUTE_FILTER All indexed content is searchable and displayable for all users. If you want to filter search results on user context, you can use the attribute filters of _user_id and _group_ids or you can provide user and group information in UserCon
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UserContextPolicy>))]
public sealed class UserContextPolicy : OpenStringEnum<UserContextPolicy>
{
    private UserContextPolicy(string value) : base(value)
    {
    }

    public static readonly UserContextPolicy AttributeFilter = new("ATTRIBUTE_FILTER");

    public static readonly UserContextPolicy UserToken = new("USER_TOKEN");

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
