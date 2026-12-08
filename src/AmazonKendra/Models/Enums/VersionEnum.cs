using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The version or the type of Confluence installation to connect to.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VersionEnum>))]
public sealed class VersionEnum : OpenStringEnum<VersionEnum>
{
    private VersionEnum(string value) : base(value)
    {
    }

    public static readonly VersionEnum Cloud = new("CLOUD");

    public static readonly VersionEnum Server = new("SERVER");

    public TResult Match<TResult>(Func<TResult> onCloud, Func<TResult> onServer, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cloud => onCloud(),
            _ when this == Server => onServer(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloud, Action onServer, Action<string> otherwise)
    {
        if (this == Cloud) onCloud();
        else if (this == Server) onServer();
        else otherwise(Value);
    }
}
