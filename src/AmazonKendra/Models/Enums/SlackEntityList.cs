using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SlackEntityList>))]
public sealed class SlackEntityList : OpenStringEnum<SlackEntityList>
{
    private SlackEntityList(string value) : base(value)
    {
    }

    public static readonly SlackEntityList PublicChannel = new("PUBLIC_CHANNEL");

    public static readonly SlackEntityList PrivateChannel = new("PRIVATE_CHANNEL");

    public static readonly SlackEntityList GroupMessage = new("GROUP_MESSAGE");

    public static readonly SlackEntityList DirectMessage = new("DIRECT_MESSAGE");

    public TResult Match<TResult>(Func<TResult> onPublicChannel,
        Func<TResult> onPrivateChannel,
        Func<TResult> onGroupMessage,
        Func<TResult> onDirectMessage,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PublicChannel => onPublicChannel(),
            _ when this == PrivateChannel => onPrivateChannel(),
            _ when this == GroupMessage => onGroupMessage(),
            _ when this == DirectMessage => onDirectMessage(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublicChannel,
        Action onPrivateChannel,
        Action onGroupMessage,
        Action onDirectMessage,
        Action<string> otherwise)
    {
        if (this == PublicChannel) onPublicChannel();
        else if (this == PrivateChannel) onPrivateChannel();
        else if (this == GroupMessage) onGroupMessage();
        else if (this == DirectMessage) onDirectMessage();
        else otherwise(Value);
    }
}
