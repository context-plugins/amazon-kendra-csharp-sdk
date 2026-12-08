using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsKendraFrontendServiceDataSourceSyncJobApi>))]
public sealed class XAmzTargetAwsKendraFrontendServiceDataSourceSyncJobApi : OpenStringEnum<XAmzTargetAwsKendraFrontendServiceDataSourceSyncJobApi>
{
    private XAmzTargetAwsKendraFrontendServiceDataSourceSyncJobApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsKendraFrontendServiceDataSourceSyncJobApi AwsKendraFrontendServiceListDataSourceSyncJobs = new(
        "AWSKendraFrontendService.ListDataSourceSyncJobs");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceListDataSourceSyncJobs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceListDataSourceSyncJobs => onAwsKendraFrontendServiceListDataSourceSyncJobs(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceListDataSourceSyncJobs, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceListDataSourceSyncJobs) onAwsKendraFrontendServiceListDataSourceSyncJobs();
        else otherwise(Value);
    }
}
