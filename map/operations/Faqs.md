<!-- Generated file — do not edit; regenerated with the SDK. -->

# Faqs — operations

Accessor: `client.Faqs` · Source: `src/AmazonKendra/Api/Faqs.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateFaq

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFaq(CreateFaqOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateFaqError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFaqOperationRequest` | `src/AmazonKendra/Requests/Faqs/CreateFaqOperationRequest.cs` |
| `XAmzTargetAwsKendraFrontendServiceFaqsApi` | `src/AmazonKendra/Models/Enums/XAmzTargetAwsKendraFrontendServiceFaqsApi.cs` |
| `CreateFaqError` | `src/AmazonKendra/Errors/CreateFaqError.cs` |

### DeleteFaq

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFaq(DeleteFaqOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteFaqError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFaqOperationRequest` | `src/AmazonKendra/Requests/Faqs/DeleteFaqOperationRequest.cs` |
| `XAmzTargetDeleteFaq` | `src/AmazonKendra/Models/Enums/XAmzTargetDeleteFaq.cs` |
| `DeleteFaqError` | `src/AmazonKendra/Errors/DeleteFaqError.cs` |

### DescribeFaq

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFaq(DescribeFaqOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeFaqError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFaqOperationRequest` | `src/AmazonKendra/Requests/Faqs/DescribeFaqOperationRequest.cs` |
| `XAmzTargetDescribeFaq` | `src/AmazonKendra/Models/Enums/XAmzTargetDescribeFaq.cs` |
| `DescribeFaqError` | `src/AmazonKendra/Errors/DescribeFaqError.cs` |

### ListFaqs

- **Auth**: `options.Sigv4`
- **Signature**: `ListFaqs(ListFaqsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListFaqsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFaqsOperationRequest` | `src/AmazonKendra/Requests/Faqs/ListFaqsOperationRequest.cs` |
| `XAmzTargetListFaqs` | `src/AmazonKendra/Models/Enums/XAmzTargetListFaqs.cs` |
| `ListFaqsError` | `src/AmazonKendra/Errors/ListFaqsError.cs` |

