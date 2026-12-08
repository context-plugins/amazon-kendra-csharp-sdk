<!-- Generated file — do not edit; regenerated with the SDK. -->

# PrincipalMapping — operations

Accessor: `client.PrincipalMapping` · Source: `src/AmazonKendra/Api/PrincipalMapping.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeletePrincipalMapping

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePrincipalMapping(DeletePrincipalMappingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeletePrincipalMappingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePrincipalMappingOperationRequest` | `src/AmazonKendra/Requests/PrincipalMapping/DeletePrincipalMappingOperationRequest.cs` |
| `XAmzTargetAwsKendraFrontendServicePrincipalMappingApi` | `src/AmazonKendra/Models/Enums/XAmzTargetAwsKendraFrontendServicePrincipalMappingApi.cs` |
| `DeletePrincipalMappingError` | `src/AmazonKendra/Errors/DeletePrincipalMappingError.cs` |

### DescribePrincipalMapping

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePrincipalMapping(DescribePrincipalMappingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribePrincipalMappingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePrincipalMappingOperationRequest` | `src/AmazonKendra/Requests/PrincipalMapping/DescribePrincipalMappingOperationRequest.cs` |
| `XAmzTargetDescribePrincipalMapping` | `src/AmazonKendra/Models/Enums/XAmzTargetDescribePrincipalMapping.cs` |
| `DescribePrincipalMappingError` | `src/AmazonKendra/Errors/DescribePrincipalMappingError.cs` |

### PutPrincipalMapping

- **Auth**: `options.Sigv4`
- **Signature**: `PutPrincipalMapping(PutPrincipalMappingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutPrincipalMappingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutPrincipalMappingOperationRequest` | `src/AmazonKendra/Requests/PrincipalMapping/PutPrincipalMappingOperationRequest.cs` |
| `XAmzTargetPutPrincipalMapping` | `src/AmazonKendra/Models/Enums/XAmzTargetPutPrincipalMapping.cs` |
| `PutPrincipalMappingError` | `src/AmazonKendra/Errors/PutPrincipalMappingError.cs` |

