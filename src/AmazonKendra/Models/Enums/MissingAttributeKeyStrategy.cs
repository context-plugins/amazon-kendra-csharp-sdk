using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// Specifies the behavior for documents without a value for the collapse attribute. Amazon Kendra offers three customization options: Choose to COLLAPSE all documents with null or missing values in one group. This is the default configuration. Choose to IGNORE documents with null or missing values. Ignored documents will not appear in query results. Choose to EXPAND each document with a null or missing value into a group of its own.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MissingAttributeKeyStrategy>))]
public sealed class MissingAttributeKeyStrategy : OpenStringEnum<MissingAttributeKeyStrategy>
{
    private MissingAttributeKeyStrategy(string value) : base(value)
    {
    }

    public static readonly MissingAttributeKeyStrategy Ignore = new("IGNORE");

    public static readonly MissingAttributeKeyStrategy Collapse = new("COLLAPSE");

    public static readonly MissingAttributeKeyStrategy Expand = new("EXPAND");

    public TResult Match<TResult>(Func<TResult> onIgnore,
        Func<TResult> onCollapse,
        Func<TResult> onExpand,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ignore => onIgnore(),
            _ when this == Collapse => onCollapse(),
            _ when this == Expand => onExpand(),
            _ => otherwise(Value)
        };

    public void Match(Action onIgnore, Action onCollapse, Action onExpand, Action<string> otherwise)
    {
        if (this == Ignore) onIgnore();
        else if (this == Collapse) onCollapse();
        else if (this == Expand) onExpand();
        else otherwise(Value);
    }
}
