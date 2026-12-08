<!-- Generated file — do not edit; regenerated with the SDK. -->

# AccessControlConfiguration — operations

Accessor: `client.AccessControlConfiguration` · Source: `src/AmazonKendra/Api/AccessControlConfiguration.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAccessControlConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAccessControlConfiguration(CreateAccessControlConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateAccessControlConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAccessControlConfigurationOperationRequest` | `src/AmazonKendra/Requests/AccessControlConfiguration/CreateAccessControlConfigurationOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonKendra/Models/Enums/XAmzTarget.cs` |
| `CreateAccessControlConfigurationError` | `src/AmazonKendra/Errors/CreateAccessControlConfigurationError.cs` |

### DeleteAccessControlConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAccessControlConfiguration(DeleteAccessControlConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteAccessControlConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAccessControlConfigurationOperationRequest` | `src/AmazonKendra/Requests/AccessControlConfiguration/DeleteAccessControlConfigurationOperationRequest.cs` |
| `XAmzTargetDeleteAccessControlConfiguration` | `src/AmazonKendra/Models/Enums/XAmzTargetDeleteAccessControlConfiguration.cs` |
| `DeleteAccessControlConfigurationError` | `src/AmazonKendra/Errors/DeleteAccessControlConfigurationError.cs` |

### DescribeAccessControlConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAccessControlConfiguration(DescribeAccessControlConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeAccessControlConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAccessControlConfigurationOperationRequest` | `src/AmazonKendra/Requests/AccessControlConfiguration/DescribeAccessControlConfigurationOperationRequest.cs` |
| `XAmzTargetDescribeAccessControlConfiguration` | `src/AmazonKendra/Models/Enums/XAmzTargetDescribeAccessControlConfiguration.cs` |
| `DescribeAccessControlConfigurationError` | `src/AmazonKendra/Errors/DescribeAccessControlConfigurationError.cs` |

### ListAccessControlConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccessControlConfigurations(ListAccessControlConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListAccessControlConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccessControlConfigurationsOperationRequest` | `src/AmazonKendra/Requests/AccessControlConfiguration/ListAccessControlConfigurationsOperationRequest.cs` |
| `XAmzTargetListAccessControlConfigurations` | `src/AmazonKendra/Models/Enums/XAmzTargetListAccessControlConfigurations.cs` |
| `ListAccessControlConfigurationsError` | `src/AmazonKendra/Errors/ListAccessControlConfigurationsError.cs` |

### UpdateAccessControlConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAccessControlConfiguration(UpdateAccessControlConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateAccessControlConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAccessControlConfigurationOperationRequest` | `src/AmazonKendra/Requests/AccessControlConfiguration/UpdateAccessControlConfigurationOperationRequest.cs` |
| `XAmzTargetUpdateAccessControlConfiguration` | `src/AmazonKendra/Models/Enums/XAmzTargetUpdateAccessControlConfiguration.cs` |
| `UpdateAccessControlConfigurationError` | `src/AmazonKendra/Errors/UpdateAccessControlConfigurationError.cs` |

