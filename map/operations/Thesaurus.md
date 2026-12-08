<!-- Generated file — do not edit; regenerated with the SDK. -->

# Thesaurus — operations

Accessor: `client.Thesaurus` · Source: `src/AmazonKendra/Api/Thesaurus.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateThesaurus

- **Auth**: `options.Sigv4`
- **Signature**: `CreateThesaurus(CreateThesaurusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateThesaurusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateThesaurusOperationRequest` | `src/AmazonKendra/Requests/Thesaurus/CreateThesaurusOperationRequest.cs` |
| `XAmzTargetAwsKendraFrontendServiceThesaurusApi` | `src/AmazonKendra/Models/Enums/XAmzTargetAwsKendraFrontendServiceThesaurusApi.cs` |
| `CreateThesaurusError` | `src/AmazonKendra/Errors/CreateThesaurusError.cs` |

### DeleteThesaurus

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteThesaurus(DeleteThesaurusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteThesaurusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteThesaurusOperationRequest` | `src/AmazonKendra/Requests/Thesaurus/DeleteThesaurusOperationRequest.cs` |
| `XAmzTargetDeleteThesaurus` | `src/AmazonKendra/Models/Enums/XAmzTargetDeleteThesaurus.cs` |
| `DeleteThesaurusError` | `src/AmazonKendra/Errors/DeleteThesaurusError.cs` |

### DescribeThesaurus

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeThesaurus(DescribeThesaurusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeThesaurusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeThesaurusOperationRequest` | `src/AmazonKendra/Requests/Thesaurus/DescribeThesaurusOperationRequest.cs` |
| `XAmzTargetDescribeThesaurus` | `src/AmazonKendra/Models/Enums/XAmzTargetDescribeThesaurus.cs` |
| `DescribeThesaurusError` | `src/AmazonKendra/Errors/DescribeThesaurusError.cs` |

### ListThesauri2

- **Auth**: `options.Sigv4`
- **Signature**: `ListThesauri2(ListThesauri2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListThesauri2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThesauri2Request` | `src/AmazonKendra/Requests/Thesaurus/ListThesauri2Request.cs` |
| `XAmzTargetListThesauri` | `src/AmazonKendra/Models/Enums/XAmzTargetListThesauri.cs` |
| `ListThesauri2Error` | `src/AmazonKendra/Errors/ListThesauri2Error.cs` |

### UpdateThesaurus

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateThesaurus(UpdateThesaurusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateThesaurusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateThesaurusOperationRequest` | `src/AmazonKendra/Requests/Thesaurus/UpdateThesaurusOperationRequest.cs` |
| `XAmzTargetUpdateThesaurus` | `src/AmazonKendra/Models/Enums/XAmzTargetUpdateThesaurus.cs` |
| `UpdateThesaurusError` | `src/AmazonKendra/Errors/UpdateThesaurusError.cs` |

