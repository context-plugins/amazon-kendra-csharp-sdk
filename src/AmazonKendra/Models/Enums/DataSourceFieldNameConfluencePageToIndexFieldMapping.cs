using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The name of the field in the data source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataSourceFieldNameConfluencePageToIndexFieldMapping>))]
public sealed class DataSourceFieldNameConfluencePageToIndexFieldMapping : OpenStringEnum<DataSourceFieldNameConfluencePageToIndexFieldMapping>
{
    private DataSourceFieldNameConfluencePageToIndexFieldMapping(string value) : base(value)
    {
    }

    public static readonly DataSourceFieldNameConfluencePageToIndexFieldMapping Author = new("AUTHOR");

    public static readonly DataSourceFieldNameConfluencePageToIndexFieldMapping ContentStatus = new("CONTENT_STATUS");

    public static readonly DataSourceFieldNameConfluencePageToIndexFieldMapping CreatedDate = new("CREATED_DATE");

    public static readonly DataSourceFieldNameConfluencePageToIndexFieldMapping DisplayUrl = new("DISPLAY_URL");

    public static readonly DataSourceFieldNameConfluencePageToIndexFieldMapping ItemType = new("ITEM_TYPE");

    public static readonly DataSourceFieldNameConfluencePageToIndexFieldMapping Labels = new("LABELS");

    public static readonly DataSourceFieldNameConfluencePageToIndexFieldMapping ModifiedDate = new("MODIFIED_DATE");

    public static readonly DataSourceFieldNameConfluencePageToIndexFieldMapping ParentId = new("PARENT_ID");

    public static readonly DataSourceFieldNameConfluencePageToIndexFieldMapping SpaceKey = new("SPACE_KEY");

    public static readonly DataSourceFieldNameConfluencePageToIndexFieldMapping SpaceName = new("SPACE_NAME");

    public static readonly DataSourceFieldNameConfluencePageToIndexFieldMapping Url = new("URL");

    public static readonly DataSourceFieldNameConfluencePageToIndexFieldMapping Version = new("VERSION");

    public TResult Match<TResult>(Func<TResult> onAuthor,
        Func<TResult> onContentStatus,
        Func<TResult> onCreatedDate,
        Func<TResult> onDisplayUrl,
        Func<TResult> onItemType,
        Func<TResult> onLabels,
        Func<TResult> onModifiedDate,
        Func<TResult> onParentId,
        Func<TResult> onSpaceKey,
        Func<TResult> onSpaceName,
        Func<TResult> onUrl,
        Func<TResult> onVersion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Author => onAuthor(),
            _ when this == ContentStatus => onContentStatus(),
            _ when this == CreatedDate => onCreatedDate(),
            _ when this == DisplayUrl => onDisplayUrl(),
            _ when this == ItemType => onItemType(),
            _ when this == Labels => onLabels(),
            _ when this == ModifiedDate => onModifiedDate(),
            _ when this == ParentId => onParentId(),
            _ when this == SpaceKey => onSpaceKey(),
            _ when this == SpaceName => onSpaceName(),
            _ when this == Url => onUrl(),
            _ when this == Version => onVersion(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuthor,
        Action onContentStatus,
        Action onCreatedDate,
        Action onDisplayUrl,
        Action onItemType,
        Action onLabels,
        Action onModifiedDate,
        Action onParentId,
        Action onSpaceKey,
        Action onSpaceName,
        Action onUrl,
        Action onVersion,
        Action<string> otherwise)
    {
        if (this == Author) onAuthor();
        else if (this == ContentStatus) onContentStatus();
        else if (this == CreatedDate) onCreatedDate();
        else if (this == DisplayUrl) onDisplayUrl();
        else if (this == ItemType) onItemType();
        else if (this == Labels) onLabels();
        else if (this == ModifiedDate) onModifiedDate();
        else if (this == ParentId) onParentId();
        else if (this == SpaceKey) onSpaceKey();
        else if (this == SpaceName) onSpaceName();
        else if (this == Url) onUrl();
        else if (this == Version) onVersion();
        else otherwise(Value);
    }
}
