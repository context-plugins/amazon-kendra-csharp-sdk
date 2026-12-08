using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The version of Microsoft SharePoint that you use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SharePointVersion>))]
public sealed class SharePointVersion : OpenStringEnum<SharePointVersion>
{
    private SharePointVersion(string value) : base(value)
    {
    }

    public static readonly SharePointVersion Sharepoint2013 = new("SHAREPOINT_2013");

    public static readonly SharePointVersion Sharepoint2016 = new("SHAREPOINT_2016");

    public static readonly SharePointVersion SharepointOnline = new("SHAREPOINT_ONLINE");

    public static readonly SharePointVersion Sharepoint2019 = new("SHAREPOINT_2019");

    public TResult Match<TResult>(Func<TResult> onSharepoint2013,
        Func<TResult> onSharepoint2016,
        Func<TResult> onSharepointOnline,
        Func<TResult> onSharepoint2019,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sharepoint2013 => onSharepoint2013(),
            _ when this == Sharepoint2016 => onSharepoint2016(),
            _ when this == SharepointOnline => onSharepointOnline(),
            _ when this == Sharepoint2019 => onSharepoint2019(),
            _ => otherwise(Value)
        };

    public void Match(Action onSharepoint2013,
        Action onSharepoint2016,
        Action onSharepointOnline,
        Action onSharepoint2019,
        Action<string> otherwise)
    {
        if (this == Sharepoint2013) onSharepoint2013();
        else if (this == Sharepoint2016) onSharepoint2016();
        else if (this == SharepointOnline) onSharepointOnline();
        else if (this == Sharepoint2019) onSharepoint2019();
        else otherwise(Value);
    }
}
