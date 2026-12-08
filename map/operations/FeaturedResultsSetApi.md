<!-- Generated file — do not edit; regenerated with the SDK. -->

# FeaturedResultsSetApi — operations

Accessor: `client.FeaturedResultsSetApi` · Source: `src/AmazonKendra/Api/FeaturedResultsSetApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchDeleteFeaturedResultsSet

- **Auth**: `options.Sigv4`
- **Signature**: `BatchDeleteFeaturedResultsSet(BatchDeleteFeaturedResultsSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<BatchDeleteFeaturedResultsSetApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDeleteFeaturedResultsSetOperationRequest` | `src/AmazonKendra/Requests/FeaturedResultsSetApi/BatchDeleteFeaturedResultsSetOperationRequest.cs` |
| `XAmzTargetAwsKendraFrontendServiceFeaturedResultsSetApi` | `src/AmazonKendra/Models/Enums/XAmzTargetAwsKendraFrontendServiceFeaturedResultsSetApi.cs` |
| `BatchDeleteFeaturedResultsSetApiError` | `src/AmazonKendra/Errors/BatchDeleteFeaturedResultsSetApiError.cs` |

### CreateFeaturedResultsSet

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFeaturedResultsSet(CreateFeaturedResultsSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateFeaturedResultsSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFeaturedResultsSetOperationRequest` | `src/AmazonKendra/Requests/FeaturedResultsSetApi/CreateFeaturedResultsSetOperationRequest.cs` |
| `XAmzTargetCreateFeaturedResultsSet` | `src/AmazonKendra/Models/Enums/XAmzTargetCreateFeaturedResultsSet.cs` |
| `CreateFeaturedResultsSetError` | `src/AmazonKendra/Errors/CreateFeaturedResultsSetError.cs` |

### DescribeFeaturedResultsSet

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFeaturedResultsSet(DescribeFeaturedResultsSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeFeaturedResultsSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFeaturedResultsSetOperationRequest` | `src/AmazonKendra/Requests/FeaturedResultsSetApi/DescribeFeaturedResultsSetOperationRequest.cs` |
| `XAmzTargetDescribeFeaturedResultsSet` | `src/AmazonKendra/Models/Enums/XAmzTargetDescribeFeaturedResultsSet.cs` |
| `DescribeFeaturedResultsSetError` | `src/AmazonKendra/Errors/DescribeFeaturedResultsSetError.cs` |

### ListFeaturedResultsSets

- **Auth**: `options.Sigv4`
- **Signature**: `ListFeaturedResultsSets(ListFeaturedResultsSetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListFeaturedResultsSetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFeaturedResultsSetsOperationRequest` | `src/AmazonKendra/Requests/FeaturedResultsSetApi/ListFeaturedResultsSetsOperationRequest.cs` |
| `XAmzTargetListFeaturedResultsSets` | `src/AmazonKendra/Models/Enums/XAmzTargetListFeaturedResultsSets.cs` |
| `ListFeaturedResultsSetsError` | `src/AmazonKendra/Errors/ListFeaturedResultsSetsError.cs` |

### UpdateFeaturedResultsSet

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFeaturedResultsSet(UpdateFeaturedResultsSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateFeaturedResultsSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFeaturedResultsSetOperationRequest` | `src/AmazonKendra/Requests/FeaturedResultsSetApi/UpdateFeaturedResultsSetOperationRequest.cs` |
| `XAmzTargetUpdateFeaturedResultsSet` | `src/AmazonKendra/Models/Enums/XAmzTargetUpdateFeaturedResultsSet.cs` |
| `UpdateFeaturedResultsSetError` | `src/AmazonKendra/Errors/UpdateFeaturedResultsSetError.cs` |

