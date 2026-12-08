<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonKendra/Api/Operations.cs` · 21 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateEntitiesToExperience

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateEntitiesToExperience(AssociateEntitiesToExperienceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AssociateEntitiesToExperienceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateEntitiesToExperienceOperationRequest` | `src/AmazonKendra/Requests/Operations/AssociateEntitiesToExperienceOperationRequest.cs` |
| `XAmzTargetAssociateEntitiesToExperience` | `src/AmazonKendra/Models/Enums/XAmzTargetAssociateEntitiesToExperience.cs` |
| `AssociateEntitiesToExperienceError` | `src/AmazonKendra/Errors/AssociateEntitiesToExperienceError.cs` |

### AssociatePersonasToEntities

- **Auth**: `options.Sigv4`
- **Signature**: `AssociatePersonasToEntities(AssociatePersonasToEntitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AssociatePersonasToEntitiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociatePersonasToEntitiesOperationRequest` | `src/AmazonKendra/Requests/Operations/AssociatePersonasToEntitiesOperationRequest.cs` |
| `XAmzTargetAssociatePersonasToEntities` | `src/AmazonKendra/Models/Enums/XAmzTargetAssociatePersonasToEntities.cs` |
| `AssociatePersonasToEntitiesError` | `src/AmazonKendra/Errors/AssociatePersonasToEntitiesError.cs` |

### BatchGetDocumentStatus2

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetDocumentStatus2(BatchGetDocumentStatus2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<BatchGetDocumentStatus2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetDocumentStatus2Request` | `src/AmazonKendra/Requests/Operations/BatchGetDocumentStatus2Request.cs` |
| `XAmzTargetBatchGetDocumentStatus` | `src/AmazonKendra/Models/Enums/XAmzTargetBatchGetDocumentStatus.cs` |
| `BatchGetDocumentStatus2Error` | `src/AmazonKendra/Errors/BatchGetDocumentStatus2Error.cs` |

### ClearQuerySuggestions

- **Auth**: `options.Sigv4`
- **Signature**: `ClearQuerySuggestions(ClearQuerySuggestionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ClearQuerySuggestionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ClearQuerySuggestionsOperationRequest` | `src/AmazonKendra/Requests/Operations/ClearQuerySuggestionsOperationRequest.cs` |
| `XAmzTargetAwsKendraFrontendServiceOperationsApi` | `src/AmazonKendra/Models/Enums/XAmzTargetAwsKendraFrontendServiceOperationsApi.cs` |
| `ClearQuerySuggestionsError` | `src/AmazonKendra/Errors/ClearQuerySuggestionsError.cs` |

### DescribeQuerySuggestionsConfig

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeQuerySuggestionsConfig(DescribeQuerySuggestionsConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeQuerySuggestionsConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeQuerySuggestionsConfigOperationRequest` | `src/AmazonKendra/Requests/Operations/DescribeQuerySuggestionsConfigOperationRequest.cs` |
| `XAmzTargetDescribeQuerySuggestionsConfig` | `src/AmazonKendra/Models/Enums/XAmzTargetDescribeQuerySuggestionsConfig.cs` |
| `DescribeQuerySuggestionsConfigError` | `src/AmazonKendra/Errors/DescribeQuerySuggestionsConfigError.cs` |

### DisassociateEntitiesFromExperience

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateEntitiesFromExperience(DisassociateEntitiesFromExperienceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DisassociateEntitiesFromExperienceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateEntitiesFromExperienceOperationRequest` | `src/AmazonKendra/Requests/Operations/DisassociateEntitiesFromExperienceOperationRequest.cs` |
| `XAmzTargetDisassociateEntitiesFromExperience` | `src/AmazonKendra/Models/Enums/XAmzTargetDisassociateEntitiesFromExperience.cs` |
| `DisassociateEntitiesFromExperienceError` | `src/AmazonKendra/Errors/DisassociateEntitiesFromExperienceError.cs` |

### DisassociatePersonasFromEntities

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociatePersonasFromEntities(DisassociatePersonasFromEntitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DisassociatePersonasFromEntitiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociatePersonasFromEntitiesOperationRequest` | `src/AmazonKendra/Requests/Operations/DisassociatePersonasFromEntitiesOperationRequest.cs` |
| `XAmzTargetDisassociatePersonasFromEntities` | `src/AmazonKendra/Models/Enums/XAmzTargetDisassociatePersonasFromEntities.cs` |
| `DisassociatePersonasFromEntitiesError` | `src/AmazonKendra/Errors/DisassociatePersonasFromEntitiesError.cs` |

### GetSnapshots

- **Auth**: `options.Sigv4`
- **Signature**: `GetSnapshots(GetSnapshotsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetSnapshotsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSnapshotsOperationRequest` | `src/AmazonKendra/Requests/Operations/GetSnapshotsOperationRequest.cs` |
| `XAmzTargetGetSnapshots` | `src/AmazonKendra/Models/Enums/XAmzTargetGetSnapshots.cs` |
| `GetSnapshotsError` | `src/AmazonKendra/Errors/GetSnapshotsError.cs` |

### ListEntityPersonas

- **Auth**: `options.Sigv4`
- **Signature**: `ListEntityPersonas(ListEntityPersonasOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListEntityPersonasError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEntityPersonasOperationRequest` | `src/AmazonKendra/Requests/Operations/ListEntityPersonasOperationRequest.cs` |
| `XAmzTargetListEntityPersonas` | `src/AmazonKendra/Models/Enums/XAmzTargetListEntityPersonas.cs` |
| `ListEntityPersonasError` | `src/AmazonKendra/Errors/ListEntityPersonasError.cs` |

### ListExperienceEntities

- **Auth**: `options.Sigv4`
- **Signature**: `ListExperienceEntities(ListExperienceEntitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListExperienceEntitiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListExperienceEntitiesOperationRequest` | `src/AmazonKendra/Requests/Operations/ListExperienceEntitiesOperationRequest.cs` |
| `XAmzTargetListExperienceEntities` | `src/AmazonKendra/Models/Enums/XAmzTargetListExperienceEntities.cs` |
| `ListExperienceEntitiesError` | `src/AmazonKendra/Errors/ListExperienceEntitiesError.cs` |

### ListGroupsOlderThanOrderingId

- **Auth**: `options.Sigv4`
- **Signature**: `ListGroupsOlderThanOrderingId(ListGroupsOlderThanOrderingIdOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListGroupsOlderThanOrderingIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGroupsOlderThanOrderingIdOperationRequest` | `src/AmazonKendra/Requests/Operations/ListGroupsOlderThanOrderingIdOperationRequest.cs` |
| `XAmzTargetListGroupsOlderThanOrderingId` | `src/AmazonKendra/Models/Enums/XAmzTargetListGroupsOlderThanOrderingId.cs` |
| `ListGroupsOlderThanOrderingIdError` | `src/AmazonKendra/Errors/ListGroupsOlderThanOrderingIdError.cs` |

### ListIndices

- **Auth**: `options.Sigv4`
- **Signature**: `ListIndices(ListIndicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListIndicesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIndicesOperationRequest` | `src/AmazonKendra/Requests/Operations/ListIndicesOperationRequest.cs` |
| `XAmzTargetListIndices` | `src/AmazonKendra/Models/Enums/XAmzTargetListIndices.cs` |
| `ListIndicesError` | `src/AmazonKendra/Errors/ListIndicesError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonKendra/Requests/Operations/ListTagsForResourceOperationRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonKendra/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonKendra/Errors/ListTagsForResourceError.cs` |

### ListThesauri

- **Auth**: `options.Sigv4`
- **Signature**: `ListThesauri(ListThesauriOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListThesauriError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThesauriOperationRequest` | `src/AmazonKendra/Requests/Operations/ListThesauriOperationRequest.cs` |
| `XAmzTargetListThesauri` | `src/AmazonKendra/Models/Enums/XAmzTargetListThesauri.cs` |
| `ListThesauriError` | `src/AmazonKendra/Errors/ListThesauriError.cs` |

### Query

- **Auth**: `options.Sigv4`
- **Signature**: `Query(QueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<QueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `QueryOperationRequest` | `src/AmazonKendra/Requests/Operations/QueryOperationRequest.cs` |
| `XAmzTargetQuery` | `src/AmazonKendra/Models/Enums/XAmzTargetQuery.cs` |
| `QueryError` | `src/AmazonKendra/Errors/QueryError.cs` |

### Rescore

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `Rescore(RescoreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RescoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RescoreOperationRequest` | `src/AmazonKendra/Requests/Operations/RescoreOperationRequest.cs` |
| `XAmzTargetRescore` | `src/AmazonKendra/Models/Enums/XAmzTargetRescore.cs` |
| `RescoreError` | `src/AmazonKendra/Errors/RescoreError.cs` |

### Retrieve

- **Auth**: `options.Sigv4`
- **Signature**: `Retrieve(RetrieveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RetrieveError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveOperationRequest` | `src/AmazonKendra/Requests/Operations/RetrieveOperationRequest.cs` |
| `XAmzTargetRetrieve` | `src/AmazonKendra/Models/Enums/XAmzTargetRetrieve.cs` |
| `RetrieveError` | `src/AmazonKendra/Errors/RetrieveError.cs` |

### SubmitFeedback

- **Auth**: `options.Sigv4`
- **Signature**: `SubmitFeedback(SubmitFeedbackOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SubmitFeedbackError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SubmitFeedbackOperationRequest` | `src/AmazonKendra/Requests/Operations/SubmitFeedbackOperationRequest.cs` |
| `XAmzTargetSubmitFeedback` | `src/AmazonKendra/Models/Enums/XAmzTargetSubmitFeedback.cs` |
| `SubmitFeedbackError` | `src/AmazonKendra/Errors/SubmitFeedbackError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonKendra/Requests/Operations/TagResourceOperationRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonKendra/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonKendra/Errors/TagResourceError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonKendra/Requests/Operations/UntagResourceOperationRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonKendra/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonKendra/Errors/UntagResourceError.cs` |

### UpdateQuerySuggestionsConfig

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateQuerySuggestionsConfig(UpdateQuerySuggestionsConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateQuerySuggestionsConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateQuerySuggestionsConfigOperationRequest` | `src/AmazonKendra/Requests/Operations/UpdateQuerySuggestionsConfigOperationRequest.cs` |
| `XAmzTargetUpdateQuerySuggestionsConfig` | `src/AmazonKendra/Models/Enums/XAmzTargetUpdateQuerySuggestionsConfig.cs` |
| `UpdateQuerySuggestionsConfigError` | `src/AmazonKendra/Errors/UpdateQuerySuggestionsConfigError.cs` |

