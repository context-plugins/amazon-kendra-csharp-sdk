using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartDataSourceSyncJob>))]
public sealed class XAmzTargetStartDataSourceSyncJob : OpenStringEnum<XAmzTargetStartDataSourceSyncJob>
{
    private XAmzTargetStartDataSourceSyncJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartDataSourceSyncJob AwsKendraFrontendServiceStartDataSourceSyncJob = new(
        "AWSKendraFrontendService.StartDataSourceSyncJob");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceStartDataSourceSyncJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceStartDataSourceSyncJob => onAwsKendraFrontendServiceStartDataSourceSyncJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceStartDataSourceSyncJob, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceStartDataSourceSyncJob) onAwsKendraFrontendServiceStartDataSourceSyncJob();
        else otherwise(Value);
    }
}
