using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The execution status of the synchronization job. When the Status field is set to SUCCEEDED, the synchronization job is done. If the status code is set to FAILED, the ErrorCode and ErrorMessage fields give you the reason for the failure.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDataSourceSyncJob>))]
public sealed class StatusDataSourceSyncJob : OpenStringEnum<StatusDataSourceSyncJob>
{
    private StatusDataSourceSyncJob(string value) : base(value)
    {
    }

    public static readonly StatusDataSourceSyncJob Failed = new("FAILED");

    public static readonly StatusDataSourceSyncJob Succeeded = new("SUCCEEDED");

    public static readonly StatusDataSourceSyncJob Syncing = new("SYNCING");

    public static readonly StatusDataSourceSyncJob Incomplete = new("INCOMPLETE");

    public static readonly StatusDataSourceSyncJob Stopping = new("STOPPING");

    public static readonly StatusDataSourceSyncJob Aborted = new("ABORTED");

    public static readonly StatusDataSourceSyncJob SyncingIndexing = new("SYNCING_INDEXING");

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
