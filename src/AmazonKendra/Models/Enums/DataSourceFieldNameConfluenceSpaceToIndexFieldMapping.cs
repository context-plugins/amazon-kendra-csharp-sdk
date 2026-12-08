using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The name of the field in the data source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataSourceFieldNameConfluenceSpaceToIndexFieldMapping>))]
public sealed class DataSourceFieldNameConfluenceSpaceToIndexFieldMapping : OpenStringEnum<DataSourceFieldNameConfluenceSpaceToIndexFieldMapping>
{
    private DataSourceFieldNameConfluenceSpaceToIndexFieldMapping(string value) : base(value)
    {
    }

    public static readonly DataSourceFieldNameConfluenceSpaceToIndexFieldMapping DisplayUrl = new("DISPLAY_URL");

    public static readonly DataSourceFieldNameConfluenceSpaceToIndexFieldMapping ItemType = new("ITEM_TYPE");

    public static readonly DataSourceFieldNameConfluenceSpaceToIndexFieldMapping SpaceKey = new("SPACE_KEY");

    public static readonly DataSourceFieldNameConfluenceSpaceToIndexFieldMapping Url = new("URL");

    public TResult Match<TResult>(Func<TResult> onDisplayUrl,
        Func<TResult> onItemType,
        Func<TResult> onSpaceKey,
        Func<TResult> onUrl,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DisplayUrl => onDisplayUrl(),
            _ when this == ItemType => onItemType(),
            _ when this == SpaceKey => onSpaceKey(),
            _ when this == Url => onUrl(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisplayUrl, Action onItemType, Action onSpaceKey, Action onUrl, Action<string> otherwise)
    {
        if (this == DisplayUrl) onDisplayUrl();
        else if (this == ItemType) onItemType();
        else if (this == SpaceKey) onSpaceKey();
        else if (this == Url) onUrl();
        else otherwise(Value);
    }
}
