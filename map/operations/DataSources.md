<!-- Generated file — do not edit; regenerated with the SDK. -->

# DataSources — operations

Accessor: `client.DataSources` · Source: `src/AmazonKendra/Api/DataSources.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDataSource

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDataSource(CreateDataSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateDataSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDataSourceOperationRequest` | `src/AmazonKendra/Requests/DataSources/CreateDataSourceOperationRequest.cs` |
| `XAmzTargetAwsKendraFrontendServiceDataSourcesApi` | `src/AmazonKendra/Models/Enums/XAmzTargetAwsKendraFrontendServiceDataSourcesApi.cs` |
| `CreateDataSourceError` | `src/AmazonKendra/Errors/CreateDataSourceError.cs` |

### DeleteDataSource

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDataSource(DeleteDataSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteDataSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDataSourceOperationRequest` | `src/AmazonKendra/Requests/DataSources/DeleteDataSourceOperationRequest.cs` |
| `XAmzTargetDeleteDataSource` | `src/AmazonKendra/Models/Enums/XAmzTargetDeleteDataSource.cs` |
| `DeleteDataSourceError` | `src/AmazonKendra/Errors/DeleteDataSourceError.cs` |

### DescribeDataSource

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDataSource(DescribeDataSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeDataSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDataSourceOperationRequest` | `src/AmazonKendra/Requests/DataSources/DescribeDataSourceOperationRequest.cs` |
| `XAmzTargetDescribeDataSource` | `src/AmazonKendra/Models/Enums/XAmzTargetDescribeDataSource.cs` |
| `DescribeDataSourceError` | `src/AmazonKendra/Errors/DescribeDataSourceError.cs` |

### ListDataSourceSyncJobs2

- **Auth**: `options.Sigv4`
- **Signature**: `ListDataSourceSyncJobs2(ListDataSourceSyncJobs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListDataSourceSyncJobs2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataSourceSyncJobs2Request` | `src/AmazonKendra/Requests/DataSources/ListDataSourceSyncJobs2Request.cs` |
| `XAmzTargetListDataSourceSyncJobs` | `src/AmazonKendra/Models/Enums/XAmzTargetListDataSourceSyncJobs.cs` |
| `ListDataSourceSyncJobs2Error` | `src/AmazonKendra/Errors/ListDataSourceSyncJobs2Error.cs` |

### ListDataSources

- **Auth**: `options.Sigv4`
- **Signature**: `ListDataSources(ListDataSourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListDataSourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataSourcesOperationRequest` | `src/AmazonKendra/Requests/DataSources/ListDataSourcesOperationRequest.cs` |
| `XAmzTargetListDataSources` | `src/AmazonKendra/Models/Enums/XAmzTargetListDataSources.cs` |
| `ListDataSourcesError` | `src/AmazonKendra/Errors/ListDataSourcesError.cs` |

### StartDataSourceSyncJob2

- **Auth**: `options.Sigv4`
- **Signature**: `StartDataSourceSyncJob2(StartDataSourceSyncJob2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartDataSourceSyncJob2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartDataSourceSyncJob2Request` | `src/AmazonKendra/Requests/DataSources/StartDataSourceSyncJob2Request.cs` |
| `XAmzTargetStartDataSourceSyncJob` | `src/AmazonKendra/Models/Enums/XAmzTargetStartDataSourceSyncJob.cs` |
| `StartDataSourceSyncJob2Error` | `src/AmazonKendra/Errors/StartDataSourceSyncJob2Error.cs` |

### UpdateDataSource

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDataSource(UpdateDataSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateDataSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDataSourceOperationRequest` | `src/AmazonKendra/Requests/DataSources/UpdateDataSourceOperationRequest.cs` |
| `XAmzTargetUpdateDataSource` | `src/AmazonKendra/Models/Enums/XAmzTargetUpdateDataSource.cs` |
| `UpdateDataSourceError` | `src/AmazonKendra/Errors/UpdateDataSourceError.cs` |

