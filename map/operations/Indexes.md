<!-- Generated file — do not edit; regenerated with the SDK. -->

# Indexes — operations

Accessor: `client.Indexes` · Source: `src/AmazonKendra/Api/Indexes.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIndex

- **Auth**: `options.Sigv4`
- **Signature**: `CreateIndex(CreateIndexOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateIndexError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateIndexOperationRequest` | `src/AmazonKendra/Requests/Indexes/CreateIndexOperationRequest.cs` |
| `XAmzTargetAwsKendraFrontendServiceIndexesApi` | `src/AmazonKendra/Models/Enums/XAmzTargetAwsKendraFrontendServiceIndexesApi.cs` |
| `CreateIndexError` | `src/AmazonKendra/Errors/CreateIndexError.cs` |

### DeleteIndex

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIndex(DeleteIndexOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteIndexError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIndexOperationRequest` | `src/AmazonKendra/Requests/Indexes/DeleteIndexOperationRequest.cs` |
| `XAmzTargetDeleteIndex` | `src/AmazonKendra/Models/Enums/XAmzTargetDeleteIndex.cs` |
| `DeleteIndexError` | `src/AmazonKendra/Errors/DeleteIndexError.cs` |

### DescribeIndex

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeIndex(DescribeIndexOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeIndexError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeIndexOperationRequest` | `src/AmazonKendra/Requests/Indexes/DescribeIndexOperationRequest.cs` |
| `XAmzTargetDescribeIndex` | `src/AmazonKendra/Models/Enums/XAmzTargetDescribeIndex.cs` |
| `DescribeIndexError` | `src/AmazonKendra/Errors/DescribeIndexError.cs` |

### UpdateIndex

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateIndex(UpdateIndexOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateIndexError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateIndexOperationRequest` | `src/AmazonKendra/Requests/Indexes/UpdateIndexOperationRequest.cs` |
| `XAmzTargetUpdateIndex` | `src/AmazonKendra/Models/Enums/XAmzTargetUpdateIndex.cs` |
| `UpdateIndexError` | `src/AmazonKendra/Errors/UpdateIndexError.cs` |

