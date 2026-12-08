<!-- Generated file — do not edit; regenerated with the SDK. -->

# Queries — operations

Accessor: `client.Queries` · Source: `src/AmazonKendra/Api/Queries.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### Query2

- **Auth**: `options.Sigv4`
- **Signature**: `Query2(Query2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<Query2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Query2Request` | `src/AmazonKendra/Requests/Queries/Query2Request.cs` |
| `XAmzTargetQuery` | `src/AmazonKendra/Models/Enums/XAmzTargetQuery.cs` |
| `Query2Error` | `src/AmazonKendra/Errors/Query2Error.cs` |

### Retrieve2

- **Auth**: `options.Sigv4`
- **Signature**: `Retrieve2(Retrieve2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<Retrieve2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Retrieve2Request` | `src/AmazonKendra/Requests/Queries/Retrieve2Request.cs` |
| `XAmzTargetRetrieve` | `src/AmazonKendra/Models/Enums/XAmzTargetRetrieve.cs` |
| `Retrieve2Error` | `src/AmazonKendra/Errors/Retrieve2Error.cs` |

