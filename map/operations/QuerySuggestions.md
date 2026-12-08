<!-- Generated file — do not edit; regenerated with the SDK. -->

# QuerySuggestions — operations

Accessor: `client.QuerySuggestions` · Source: `src/AmazonKendra/Api/QuerySuggestions.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetQuerySuggestions

- **Auth**: `options.Sigv4`
- **Signature**: `GetQuerySuggestions(GetQuerySuggestionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetQuerySuggestionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetQuerySuggestionsOperationRequest` | `src/AmazonKendra/Requests/QuerySuggestions/GetQuerySuggestionsOperationRequest.cs` |
| `XAmzTargetAwsKendraFrontendServiceQuerySuggestionsApi` | `src/AmazonKendra/Models/Enums/XAmzTargetAwsKendraFrontendServiceQuerySuggestionsApi.cs` |
| `GetQuerySuggestionsError` | `src/AmazonKendra/Errors/GetQuerySuggestionsError.cs` |

