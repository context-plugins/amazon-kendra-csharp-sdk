using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopDataSourceSyncJob>))]
public sealed class XAmzTargetStopDataSourceSyncJob : OpenStringEnum<XAmzTargetStopDataSourceSyncJob>
{
    private XAmzTargetStopDataSourceSyncJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopDataSourceSyncJob AwsKendraFrontendServiceStopDataSourceSyncJob = new(
        "AWSKendraFrontendService.StopDataSourceSyncJob");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceStopDataSourceSyncJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceStopDataSourceSyncJob => onAwsKendraFrontendServiceStopDataSourceSyncJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceStopDataSourceSyncJob, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceStopDataSourceSyncJob) onAwsKendraFrontendServiceStopDataSourceSyncJob();
        else otherwise(Value);
    }
}
