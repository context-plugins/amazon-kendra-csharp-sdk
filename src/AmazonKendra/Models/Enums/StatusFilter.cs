using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// Only returns synchronization jobs with the Status field equal to the specified status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusFilter>))]
public sealed class StatusFilter : OpenStringEnum<StatusFilter>
{
    private StatusFilter(string value) : base(value)
    {
    }

    public static readonly StatusFilter Failed = new("FAILED");

    public static readonly StatusFilter Succeeded = new("SUCCEEDED");

    public static readonly StatusFilter Syncing = new("SYNCING");

    public static readonly StatusFilter Incomplete = new("INCOMPLETE");

    public static readonly StatusFilter Stopping = new("STOPPING");

    public static readonly StatusFilter Aborted = new("ABORTED");

    public static readonly StatusFilter SyncingIndexing = new("SYNCING_INDEXING");

    public TResult Match<TResult>(Func<TResult> onFailed,
        Func<TResult> onSucceeded,
        Func<TResult> onSyncing,
        Func<TResult> onIncomplete,
        Func<TResult> onStopping,
        Func<TResult> onAborted,
        Func<TResult> onSyncingIndexing,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Failed => onFailed(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Syncing => onSyncing(),
            _ when this == Incomplete => onIncomplete(),
            _ when this == Stopping => onStopping(),
            _ when this == Aborted => onAborted(),
            _ when this == SyncingIndexing => onSyncingIndexing(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailed,
        Action onSucceeded,
        Action onSyncing,
        Action onIncomplete,
        Action onStopping,
        Action onAborted,
        Action onSyncingIndexing,
        Action<string> otherwise)
    {
        if (this == Failed) onFailed();
        else if (this == Succeeded) onSucceeded();
        else if (this == Syncing) onSyncing();
        else if (this == Incomplete) onIncomplete();
        else if (this == Stopping) onStopping();
        else if (this == Aborted) onAborted();
        else if (this == SyncingIndexing) onSyncingIndexing();
        else otherwise(Value);
    }
}
