using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The name of the field in the data source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataSourceFieldNameConfluenceBlogToIndexFieldMapping>))]
public sealed class DataSourceFieldNameConfluenceBlogToIndexFieldMapping : OpenStringEnum<DataSourceFieldNameConfluenceBlogToIndexFieldMapping>
{
    private DataSourceFieldNameConfluenceBlogToIndexFieldMapping(string value) : base(value)
    {
    }

    public static readonly DataSourceFieldNameConfluenceBlogToIndexFieldMapping Author = new("AUTHOR");

    public static readonly DataSourceFieldNameConfluenceBlogToIndexFieldMapping DisplayUrl = new("DISPLAY_URL");

    public static readonly DataSourceFieldNameConfluenceBlogToIndexFieldMapping ItemType = new("ITEM_TYPE");

    public static readonly DataSourceFieldNameConfluenceBlogToIndexFieldMapping Labels = new("LABELS");

    public static readonly DataSourceFieldNameConfluenceBlogToIndexFieldMapping PublishDate = new("PUBLISH_DATE");

    public static readonly DataSourceFieldNameConfluenceBlogToIndexFieldMapping SpaceKey = new("SPACE_KEY");

    public static readonly DataSourceFieldNameConfluenceBlogToIndexFieldMapping SpaceName = new("SPACE_NAME");

    public static readonly DataSourceFieldNameConfluenceBlogToIndexFieldMapping Url = new("URL");

    public static readonly DataSourceFieldNameConfluenceBlogToIndexFieldMapping Version = new("VERSION");

    public TResult Match<TResult>(Func<TResult> onAuthor,
        Func<TResult> onDisplayUrl,
        Func<TResult> onItemType,
        Func<TResult> onLabels,
        Func<TResult> onPublishDate,
        Func<TResult> onSpaceKey,
        Func<TResult> onSpaceName,
        Func<TResult> onUrl,
        Func<TResult> onVersion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Author => onAuthor(),
            _ when this == DisplayUrl => onDisplayUrl(),
            _ when this == ItemType => onItemType(),
            _ when this == Labels => onLabels(),
            _ when this == PublishDate => onPublishDate(),
            _ when this == SpaceKey => onSpaceKey(),
            _ when this == SpaceName => onSpaceName(),
            _ when this == Url => onUrl(),
            _ when this == Version => onVersion(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuthor,
        Action onDisplayUrl,
        Action onItemType,
        Action onLabels,
        Action onPublishDate,
        Action onSpaceKey,
        Action onSpaceName,
        Action onUrl,
        Action onVersion,
        Action<string> otherwise)
    {
        if (this == Author) onAuthor();
        else if (this == DisplayUrl) onDisplayUrl();
        else if (this == ItemType) onItemType();
        else if (this == Labels) onLabels();
        else if (this == PublishDate) onPublishDate();
        else if (this == SpaceKey) onSpaceKey();
        else if (this == SpaceName) onSpaceName();
        else if (this == Url) onUrl();
        else if (this == Version) onVersion();
        else otherwise(Value);
    }
}
