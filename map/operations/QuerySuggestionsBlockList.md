<!-- Generated file — do not edit; regenerated with the SDK. -->

# QuerySuggestionsBlockList — operations

Accessor: `client.QuerySuggestionsBlockList` · Source: `src/AmazonKendra/Api/QuerySuggestionsBlockList.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateQuerySuggestionsBlockList

- **Auth**: `options.Sigv4`
- **Signature**: `CreateQuerySuggestionsBlockList(CreateQuerySuggestionsBlockListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateQuerySuggestionsBlockListError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateQuerySuggestionsBlockListOperationRequest` | `src/AmazonKendra/Requests/QuerySuggestionsBlockList/CreateQuerySuggestionsBlockListOperationRequest.cs` |
| `XAmzTargetAwsKendraFrontendServiceQuerySuggestionsBlockListApi` | `src/AmazonKendra/Models/Enums/XAmzTargetAwsKendraFrontendServiceQuerySuggestionsBlockListApi.cs` |
| `CreateQuerySuggestionsBlockListError` | `src/AmazonKendra/Errors/CreateQuerySuggestionsBlockListError.cs` |

### DeleteQuerySuggestionsBlockList

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteQuerySuggestionsBlockList(DeleteQuerySuggestionsBlockListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteQuerySuggestionsBlockListError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteQuerySuggestionsBlockListOperationRequest` | `src/AmazonKendra/Requests/QuerySuggestionsBlockList/DeleteQuerySuggestionsBlockListOperationRequest.cs` |
| `XAmzTargetDeleteQuerySuggestionsBlockList` | `src/AmazonKendra/Models/Enums/XAmzTargetDeleteQuerySuggestionsBlockList.cs` |
| `DeleteQuerySuggestionsBlockListError` | `src/AmazonKendra/Errors/DeleteQuerySuggestionsBlockListError.cs` |

### DescribeQuerySuggestionsBlockList

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeQuerySuggestionsBlockList(DescribeQuerySuggestionsBlockListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeQuerySuggestionsBlockListError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeQuerySuggestionsBlockListOperationRequest` | `src/AmazonKendra/Requests/QuerySuggestionsBlockList/DescribeQuerySuggestionsBlockListOperationRequest.cs` |
| `XAmzTargetDescribeQuerySuggestionsBlockList` | `src/AmazonKendra/Models/Enums/XAmzTargetDescribeQuerySuggestionsBlockList.cs` |
| `DescribeQuerySuggestionsBlockListError` | `src/AmazonKendra/Errors/DescribeQuerySuggestionsBlockListError.cs` |

### ListQuerySuggestionsBlockLists

- **Auth**: `options.Sigv4`
- **Signature**: `ListQuerySuggestionsBlockLists(ListQuerySuggestionsBlockListsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListQuerySuggestionsBlockListsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListQuerySuggestionsBlockListsOperationRequest` | `src/AmazonKendra/Requests/QuerySuggestionsBlockList/ListQuerySuggestionsBlockListsOperationRequest.cs` |
| `XAmzTargetListQuerySuggestionsBlockLists` | `src/AmazonKendra/Models/Enums/XAmzTargetListQuerySuggestionsBlockLists.cs` |
| `ListQuerySuggestionsBlockListsError` | `src/AmazonKendra/Errors/ListQuerySuggestionsBlockListsError.cs` |

### UpdateQuerySuggestionsBlockList

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateQuerySuggestionsBlockList(UpdateQuerySuggestionsBlockListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateQuerySuggestionsBlockListError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateQuerySuggestionsBlockListOperationRequest` | `src/AmazonKendra/Requests/QuerySuggestionsBlockList/UpdateQuerySuggestionsBlockListOperationRequest.cs` |
| `XAmzTargetUpdateQuerySuggestionsBlockList` | `src/AmazonKendra/Models/Enums/XAmzTargetUpdateQuerySuggestionsBlockList.cs` |
| `UpdateQuerySuggestionsBlockListError` | `src/AmazonKendra/Errors/UpdateQuerySuggestionsBlockListError.cs` |

