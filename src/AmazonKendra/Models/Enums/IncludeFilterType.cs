using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IncludeFilterType>))]
public sealed class IncludeFilterType : OpenStringEnum<IncludeFilterType>
{
    private IncludeFilterType(string value) : base(value)
    {
    }

    public static readonly IncludeFilterType ActiveUser = new("ACTIVE_USER");

    public static readonly IncludeFilterType StandardUser = new("STANDARD_USER");

    public TResult Match<TResult>(Func<TResult> onActiveUser,
        Func<TResult> onStandardUser,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ActiveUser => onActiveUser(),
            _ when this == StandardUser => onStandardUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onActiveUser, Action onStandardUser, Action<string> otherwise)
    {
        if (this == ActiveUser) onActiveUser();
        else if (this == StandardUser) onStandardUser();
        else otherwise(Value);
    }
}
