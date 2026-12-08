<!-- Generated file — do not edit; regenerated with the SDK. -->

# DataSourceSyncJobApi — operations

Accessor: `client.DataSourceSyncJobApi` · Source: `src/AmazonKendra/Api/DataSourceSyncJobApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListDataSourceSyncJobs

- **Auth**: `options.Sigv4`
- **Signature**: `ListDataSourceSyncJobs(ListDataSourceSyncJobsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListDataSourceSyncJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataSourceSyncJobsOperationRequest` | `src/AmazonKendra/Requests/DataSourceSyncJobApi/ListDataSourceSyncJobsOperationRequest.cs` |
| `XAmzTargetAwsKendraFrontendServiceDataSourceSyncJobApi` | `src/AmazonKendra/Models/Enums/XAmzTargetAwsKendraFrontendServiceDataSourceSyncJobApi.cs` |
| `ListDataSourceSyncJobsError` | `src/AmazonKendra/Errors/ListDataSourceSyncJobsError.cs` |

### StartDataSourceSyncJob

- **Auth**: `options.Sigv4`
- **Signature**: `StartDataSourceSyncJob(StartDataSourceSyncJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartDataSourceSyncJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartDataSourceSyncJobOperationRequest` | `src/AmazonKendra/Requests/DataSourceSyncJobApi/StartDataSourceSyncJobOperationRequest.cs` |
| `XAmzTargetStartDataSourceSyncJob` | `src/AmazonKendra/Models/Enums/XAmzTargetStartDataSourceSyncJob.cs` |
| `StartDataSourceSyncJobError` | `src/AmazonKendra/Errors/StartDataSourceSyncJobError.cs` |

### StopDataSourceSyncJob

- **Auth**: `options.Sigv4`
- **Signature**: `StopDataSourceSyncJob(StopDataSourceSyncJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StopDataSourceSyncJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopDataSourceSyncJobOperationRequest` | `src/AmazonKendra/Requests/DataSourceSyncJobApi/StopDataSourceSyncJobOperationRequest.cs` |
| `XAmzTargetStopDataSourceSyncJob` | `src/AmazonKendra/Models/Enums/XAmzTargetStopDataSourceSyncJob.cs` |
| `StopDataSourceSyncJobError` | `src/AmazonKendra/Errors/StopDataSourceSyncJobError.cs` |

