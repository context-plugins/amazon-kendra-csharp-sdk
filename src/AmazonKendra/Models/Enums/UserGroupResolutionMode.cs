using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The identity store provider (mode) you want to use to get users and groups. IAM Identity Center is currently the only available mode. Your users and groups must exist in an IAM Identity Center identity source in order to use this mode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UserGroupResolutionMode>))]
public sealed class UserGroupResolutionMode : OpenStringEnum<UserGroupResolutionMode>
{
    private UserGroupResolutionMode(string value) : base(value)
    {
    }

    public static readonly UserGroupResolutionMode AwsSso = new("AWS_SSO");

    public static readonly UserGroupResolutionMode None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onAwsSso, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsSso => onAwsSso(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsSso, Action onNone, Action<string> otherwise)
    {
        if (this == AwsSso) onAwsSso();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
