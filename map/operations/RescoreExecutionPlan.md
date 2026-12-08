<!-- Generated file — do not edit; regenerated with the SDK. -->

# RescoreExecutionPlan — operations

Accessor: `client.RescoreExecutionPlan` · Source: `src/AmazonKendra/Api/RescoreExecutionPlan.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRescoreExecutionPlan

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateRescoreExecutionPlan(CreateRescoreExecutionPlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateRescoreExecutionPlanError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRescoreExecutionPlanOperationRequest` | `src/AmazonKendra/Requests/RescoreExecutionPlan/CreateRescoreExecutionPlanOperationRequest.cs` |
| `XAmzTargetAwsKendraFrontendServiceRescoreExecutionPlanApi` | `src/AmazonKendra/Models/Enums/XAmzTargetAwsKendraFrontendServiceRescoreExecutionPlanApi.cs` |
| `CreateRescoreExecutionPlanError` | `src/AmazonKendra/Errors/CreateRescoreExecutionPlanError.cs` |

### DeleteRescoreExecutionPlan

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRescoreExecutionPlan(DeleteRescoreExecutionPlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteRescoreExecutionPlanError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRescoreExecutionPlanOperationRequest` | `src/AmazonKendra/Requests/RescoreExecutionPlan/DeleteRescoreExecutionPlanOperationRequest.cs` |
| `XAmzTargetDeleteRescoreExecutionPlan` | `src/AmazonKendra/Models/Enums/XAmzTargetDeleteRescoreExecutionPlan.cs` |
| `DeleteRescoreExecutionPlanError` | `src/AmazonKendra/Errors/DeleteRescoreExecutionPlanError.cs` |

### DescribeRescoreExecutionPlan

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRescoreExecutionPlan(DescribeRescoreExecutionPlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeRescoreExecutionPlanError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeRescoreExecutionPlanOperationRequest` | `src/AmazonKendra/Requests/RescoreExecutionPlan/DescribeRescoreExecutionPlanOperationRequest.cs` |
| `XAmzTargetDescribeRescoreExecutionPlan` | `src/AmazonKendra/Models/Enums/XAmzTargetDescribeRescoreExecutionPlan.cs` |
| `DescribeRescoreExecutionPlanError` | `src/AmazonKendra/Errors/DescribeRescoreExecutionPlanError.cs` |

### ListRescoreExecutionPlans

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListRescoreExecutionPlans(ListRescoreExecutionPlansOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListRescoreExecutionPlansError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRescoreExecutionPlansOperationRequest` | `src/AmazonKendra/Requests/RescoreExecutionPlan/ListRescoreExecutionPlansOperationRequest.cs` |
| `XAmzTargetListRescoreExecutionPlans` | `src/AmazonKendra/Models/Enums/XAmzTargetListRescoreExecutionPlans.cs` |
| `ListRescoreExecutionPlansError` | `src/AmazonKendra/Errors/ListRescoreExecutionPlansError.cs` |

### UpdateRescoreExecutionPlan

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRescoreExecutionPlan(UpdateRescoreExecutionPlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateRescoreExecutionPlanError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRescoreExecutionPlanOperationRequest` | `src/AmazonKendra/Requests/RescoreExecutionPlan/UpdateRescoreExecutionPlanOperationRequest.cs` |
| `XAmzTargetUpdateRescoreExecutionPlan` | `src/AmazonKendra/Models/Enums/XAmzTargetUpdateRescoreExecutionPlan.cs` |
| `UpdateRescoreExecutionPlanError` | `src/AmazonKendra/Errors/UpdateRescoreExecutionPlanError.cs` |

