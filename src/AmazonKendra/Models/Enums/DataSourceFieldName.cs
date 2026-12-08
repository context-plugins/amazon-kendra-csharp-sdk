using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The name of the field in the data source. You must first create the index field using the UpdateIndex API.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataSourceFieldName>))]
public sealed class DataSourceFieldName : OpenStringEnum<DataSourceFieldName>
{
    private DataSourceFieldName(string value) : base(value)
    {
    }

    public static readonly DataSourceFieldName Author = new("AUTHOR");

    public static readonly DataSourceFieldName ContentType = new("CONTENT_TYPE");

    public static readonly DataSourceFieldName CreatedDate = new("CREATED_DATE");

    public static readonly DataSourceFieldName DisplayUrl = new("DISPLAY_URL");

    public static readonly DataSourceFieldName FileSize = new("FILE_SIZE");

    public static readonly DataSourceFieldName ItemType = new("ITEM_TYPE");

    public static readonly DataSourceFieldName ParentId = new("PARENT_ID");

    public static readonly DataSourceFieldName SpaceKey = new("SPACE_KEY");

    public static readonly DataSourceFieldName SpaceName = new("SPACE_NAME");

    public static readonly DataSourceFieldName Url = new("URL");

    public static readonly DataSourceFieldName Version = new("VERSION");

    public TResult Match<TResult>(Func<TResult> onAuthor,
        Func<TResult> onContentType,
        Func<TResult> onCreatedDate,
        Func<TResult> onDisplayUrl,
        Func<TResult> onFileSize,
        Func<TResult> onItemType,
        Func<TResult> onParentId,
        Func<TResult> onSpaceKey,
        Func<TResult> onSpaceName,
        Func<TResult> onUrl,
        Func<TResult> onVersion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Author => onAuthor(),
            _ when this == ContentType => onContentType(),
            _ when this == CreatedDate => onCreatedDate(),
            _ when this == DisplayUrl => onDisplayUrl(),
            _ when this == FileSize => onFileSize(),
            _ when this == ItemType => onItemType(),
            _ when this == ParentId => onParentId(),
            _ when this == SpaceKey => onSpaceKey(),
            _ when this == SpaceName => onSpaceName(),
            _ when this == Url => onUrl(),
            _ when this == Version => onVersion(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuthor,
        Action onContentType,
        Action onCreatedDate,
        Action onDisplayUrl,
        Action onFileSize,
        Action onItemType,
        Action onParentId,
        Action onSpaceKey,
        Action onSpaceName,
        Action onUrl,
        Action onVersion,
        Action<string> otherwise)
    {
        if (this == Author) onAuthor();
        else if (this == ContentType) onContentType();
        else if (this == CreatedDate) onCreatedDate();
        else if (this == DisplayUrl) onDisplayUrl();
        else if (this == FileSize) onFileSize();
        else if (this == ItemType) onItemType();
        else if (this == ParentId) onParentId();
        else if (this == SpaceKey) onSpaceKey();
        else if (this == SpaceName) onSpaceName();
        else if (this == Url) onUrl();
        else if (this == Version) onVersion();
        else otherwise(Value);
    }
}
