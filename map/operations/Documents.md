<!-- Generated file — do not edit; regenerated with the SDK. -->

# Documents — operations

Accessor: `client.Documents` · Source: `src/AmazonKendra/Api/Documents.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchDeleteDocument

- **Auth**: `options.Sigv4`
- **Signature**: `BatchDeleteDocument(BatchDeleteDocumentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<BatchDeleteDocumentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDeleteDocumentOperationRequest` | `src/AmazonKendra/Requests/Documents/BatchDeleteDocumentOperationRequest.cs` |
| `XAmzTargetAwsKendraFrontendServiceDocumentsApi` | `src/AmazonKendra/Models/Enums/XAmzTargetAwsKendraFrontendServiceDocumentsApi.cs` |
| `BatchDeleteDocumentError` | `src/AmazonKendra/Errors/BatchDeleteDocumentError.cs` |

### BatchGetDocumentStatus

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetDocumentStatus(BatchGetDocumentStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<BatchGetDocumentStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetDocumentStatusOperationRequest` | `src/AmazonKendra/Requests/Documents/BatchGetDocumentStatusOperationRequest.cs` |
| `XAmzTargetBatchGetDocumentStatus` | `src/AmazonKendra/Models/Enums/XAmzTargetBatchGetDocumentStatus.cs` |
| `BatchGetDocumentStatusError` | `src/AmazonKendra/Errors/BatchGetDocumentStatusError.cs` |

### BatchPutDocument

- **Auth**: `options.Sigv4`
- **Signature**: `BatchPutDocument(BatchPutDocumentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<BatchPutDocumentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchPutDocumentOperationRequest` | `src/AmazonKendra/Requests/Documents/BatchPutDocumentOperationRequest.cs` |
| `XAmzTargetBatchPutDocument` | `src/AmazonKendra/Models/Enums/XAmzTargetBatchPutDocument.cs` |
| `BatchPutDocumentError` | `src/AmazonKendra/Errors/BatchPutDocumentError.cs` |

