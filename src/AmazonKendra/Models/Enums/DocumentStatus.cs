using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The current status of a document. If the document was submitted for deletion, the status is NOT_FOUND after the document is deleted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DocumentStatus>))]
public sealed class DocumentStatus : OpenStringEnum<DocumentStatus>
{
    private DocumentStatus(string value) : base(value)
    {
    }

    public static readonly DocumentStatus NotFound = new("NOT_FOUND");

    public static readonly DocumentStatus Processing = new("PROCESSING");

    public static readonly DocumentStatus Indexed = new("INDEXED");

    public static readonly DocumentStatus Updated = new("UPDATED");

    public static readonly DocumentStatus Failed = new("FAILED");

    public static readonly DocumentStatus UpdateFailed = new("UPDATE_FAILED");

    public TResult Match<TResult>(Func<TResult> onNotFound,
        Func<TResult> onProcessing,
        Func<TResult> onIndexed,
        Func<TResult> onUpdated,
        Func<TResult> onFailed,
        Func<TResult> onUpdateFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotFound => onNotFound(),
            _ when this == Processing => onProcessing(),
            _ when this == Indexed => onIndexed(),
            _ when this == Updated => onUpdated(),
            _ when this == Failed => onFailed(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotFound,
        Action onProcessing,
        Action onIndexed,
        Action onUpdated,
        Action onFailed,
        Action onUpdateFailed,
        Action<string> otherwise)
    {
        if (this == NotFound) onNotFound();
        else if (this == Processing) onProcessing();
        else if (this == Indexed) onIndexed();
        else if (this == Updated) onUpdated();
        else if (this == Failed) onFailed();
        else if (this == UpdateFailed) onUpdateFailed();
        else otherwise(Value);
    }
}
