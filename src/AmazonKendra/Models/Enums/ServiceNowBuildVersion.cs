using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The identifier of the release that the ServiceNow host is running. If the host is not running the LONDON release, use OTHERS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceNowBuildVersion>))]
public sealed class ServiceNowBuildVersion : OpenStringEnum<ServiceNowBuildVersion>
{
    private ServiceNowBuildVersion(string value) : base(value)
    {
    }

    public static readonly ServiceNowBuildVersion London = new("LONDON");

    public static readonly ServiceNowBuildVersion Others = new("OTHERS");

    public TResult Match<TResult>(Func<TResult> onLondon, Func<TResult> onOthers, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == London => onLondon(),
            _ when this == Others => onOthers(),
            _ => otherwise(Value)
        };

    public void Match(Action onLondon, Action onOthers, Action<string> otherwise)
    {
        if (this == London) onLondon();
        else if (this == Others) onOthers();
        else otherwise(Value);
    }
}
