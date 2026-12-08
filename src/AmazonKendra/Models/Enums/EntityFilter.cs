using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EntityFilter>))]
public sealed class EntityFilter : OpenStringEnum<EntityFilter>
{
    private EntityFilter(string value) : base(value)
    {
    }

    public static readonly EntityFilter Wiki = new("wiki");

    public static readonly EntityFilter Blog = new("blog");

    public static readonly EntityFilter DocumentLibrary = new("documentLibrary");

    public TResult Match<TResult>(Func<TResult> onWiki,
        Func<TResult> onBlog,
        Func<TResult> onDocumentLibrary,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Wiki => onWiki(),
            _ when this == Blog => onBlog(),
            _ when this == DocumentLibrary => onDocumentLibrary(),
            _ => otherwise(Value)
        };

    public void Match(Action onWiki, Action onBlog, Action onDocumentLibrary, Action<string> otherwise)
    {
        if (this == Wiki) onWiki();
        else if (this == Blog) onBlog();
        else if (this == DocumentLibrary) onDocumentLibrary();
        else otherwise(Value);
    }
}
