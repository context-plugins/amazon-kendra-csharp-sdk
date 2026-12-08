<!-- Generated file — do not edit; regenerated with the SDK. -->

# Experience — operations

Accessor: `client.Experience` · Source: `src/AmazonKendra/Api/Experience.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateExperience

- **Auth**: `options.Sigv4`
- **Signature**: `CreateExperience(CreateExperienceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateExperienceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateExperienceOperationRequest` | `src/AmazonKendra/Requests/Experience/CreateExperienceOperationRequest.cs` |
| `XAmzTargetAwsKendraFrontendServiceExperienceApi` | `src/AmazonKendra/Models/Enums/XAmzTargetAwsKendraFrontendServiceExperienceApi.cs` |
| `CreateExperienceError` | `src/AmazonKendra/Errors/CreateExperienceError.cs` |

### DeleteExperience

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteExperience(DeleteExperienceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteExperienceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteExperienceOperationRequest` | `src/AmazonKendra/Requests/Experience/DeleteExperienceOperationRequest.cs` |
| `XAmzTargetDeleteExperience` | `src/AmazonKendra/Models/Enums/XAmzTargetDeleteExperience.cs` |
| `DeleteExperienceError` | `src/AmazonKendra/Errors/DeleteExperienceError.cs` |

### DescribeExperience

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeExperience(DescribeExperienceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeExperienceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeExperienceOperationRequest` | `src/AmazonKendra/Requests/Experience/DescribeExperienceOperationRequest.cs` |
| `XAmzTargetDescribeExperience` | `src/AmazonKendra/Models/Enums/XAmzTargetDescribeExperience.cs` |
| `DescribeExperienceError` | `src/AmazonKendra/Errors/DescribeExperienceError.cs` |

### ListExperiences

- **Auth**: `options.Sigv4`
- **Signature**: `ListExperiences(ListExperiencesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListExperiencesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListExperiencesOperationRequest` | `src/AmazonKendra/Requests/Experience/ListExperiencesOperationRequest.cs` |
| `XAmzTargetListExperiences` | `src/AmazonKendra/Models/Enums/XAmzTargetListExperiences.cs` |
| `ListExperiencesError` | `src/AmazonKendra/Errors/ListExperiencesError.cs` |

### UpdateExperience

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateExperience(UpdateExperienceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateExperienceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateExperienceOperationRequest` | `src/AmazonKendra/Requests/Experience/UpdateExperienceOperationRequest.cs` |
| `XAmzTargetUpdateExperience` | `src/AmazonKendra/Models/Enums/XAmzTargetUpdateExperience.cs` |
| `UpdateExperienceError` | `src/AmazonKendra/Errors/UpdateExperienceError.cs` |

