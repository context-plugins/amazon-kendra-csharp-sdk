# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonKendraClient](src/AmazonKendra/AmazonKendraClient.cs)

## AccessControlConfiguration

> Source: [AccessControlConfiguration](src/AmazonKendra/Api/AccessControlConfiguration.cs)

<details>
<summary><code>Task CreateAccessControlConfiguration(CreateAccessControlConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an access configuration for your documents. This includes user and group access information for your documents. This is useful for user context filtering, where search results are filtered based on the user or their group access to documents. You can use this to re-configure your existing document level access control without indexing all of your documents again. For example, your index contains top-secret company documents that only certain employees or users should access. One of these users leaves the company or switches to a team that should be blocked from accessing top-secret documents. The user still has access to top-secret documents because the user had access when your documents were previously indexed. You can create a specific access control configuration for the user with deny access. You can later update the access control configuration to allow access if the user returns to the company and re-joins the 'top-secret' team. You can re-configure access control for your documents as circumstances change. To apply your access control configuration to certain documents, you call the BatchPutDocument API with the AccessControlConfigurationId included in the Document

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccessControlConfiguration.CreateAccessControlConfiguration(
        new CreateAccessControlConfigurationOperationRequest
        {
            XAmzTarget = XAmzTarget.AwsKendraFrontendServiceCreateAccessControlConfiguration,
        });
}
catch (ApiException<CreateAccessControlConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAccessControlConfigurationOperationRequest](src/AmazonKendra/Requests/AccessControlConfiguration/CreateAccessControlConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[CreateAccessControlConfigurationError](src/AmazonKendra/Errors/CreateAccessControlConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteAccessControlConfiguration(DeleteAccessControlConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an access control configuration that you created for your documents in an index. This includes user and group access information for your documents. This is useful for user context filtering, where search results are filtered based on the user or their group access to documents.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccessControlConfiguration.DeleteAccessControlConfiguration(
        new DeleteAccessControlConfigurationOperationRequest
        {
            XAmzTarget = XAmzTargetDeleteAccessControlConfiguration.AwsKendraFrontendServiceDeleteAccessControlConfiguration,
        });
}
catch (ApiException<DeleteAccessControlConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccessControlConfigurationOperationRequest](src/AmazonKendra/Requests/AccessControlConfiguration/DeleteAccessControlConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[DeleteAccessControlConfigurationError](src/AmazonKendra/Errors/DeleteAccessControlConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAccessControlConfiguration(DescribeAccessControlConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about an access control configuration that you created for your documents in an index. This includes user and group access information for your documents. This is useful for user context filtering, where search results are filtered based on the user or their group access to documents.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccessControlConfiguration.DescribeAccessControlConfiguration(
        new DescribeAccessControlConfigurationOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeAccessControlConfiguration.AwsKendraFrontendServiceDescribeAccessControlConfiguration,
        });
}
catch (ApiException<DescribeAccessControlConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAccessControlConfigurationOperationRequest](src/AmazonKendra/Requests/AccessControlConfiguration/DescribeAccessControlConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[DescribeAccessControlConfigurationError](src/AmazonKendra/Errors/DescribeAccessControlConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAccessControlConfigurations(ListAccessControlConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists one or more access control configurations for an index. This includes user and group access information for your documents. This is useful for user context filtering, where search results are filtered based on the user or their group access to documents.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccessControlConfiguration.ListAccessControlConfigurations(
        new ListAccessControlConfigurationsOperationRequest
        {
            XAmzTarget = XAmzTargetListAccessControlConfigurations.AwsKendraFrontendServiceListAccessControlConfigurations,
        });
}
catch (ApiException<ListAccessControlConfigurationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccessControlConfigurationsOperationRequest](src/AmazonKendra/Requests/AccessControlConfiguration/ListAccessControlConfigurationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[ListAccessControlConfigurationsError](src/AmazonKendra/Errors/ListAccessControlConfigurationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateAccessControlConfiguration(UpdateAccessControlConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an access control configuration for your documents in an index. This includes user and group access information for your documents. This is useful for user context filtering, where search results are filtered based on the user or their group access to documents. You can update an access control configuration you created without indexing all of your documents again. For example, your index contains top-secret company documents that only certain employees or users should access. You created an 'allow' access control configuration for one user who recently joined the 'top-secret' team, switching from a team with 'deny' access to top-secret documents. However, the user suddenly returns to their previous team and should no longer have access to top secret documents. You can update the access control configuration to re-configure access control for your documents as circumstances change. You call the BatchPutDocument API to apply the updated access control configuration, with the AccessControlConfigurationId included in the Document object. If you use an S3 bucket as a data source, you synchronize your data source to apply the AccessControlConfigurationId in the .metadata.json fi

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccessControlConfiguration.UpdateAccessControlConfiguration(
        new UpdateAccessControlConfigurationOperationRequest
        {
            XAmzTarget = XAmzTargetUpdateAccessControlConfiguration.AwsKendraFrontendServiceUpdateAccessControlConfiguration,
        });
}
catch (ApiException<UpdateAccessControlConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAccessControlConfigurationOperationRequest](src/AmazonKendra/Requests/AccessControlConfiguration/UpdateAccessControlConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[UpdateAccessControlConfigurationError](src/AmazonKendra/Errors/UpdateAccessControlConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DataSourceSyncJobApi

> Source: [DataSourceSyncJobApi](src/AmazonKendra/Api/DataSourceSyncJobApi.cs)

<details>
<summary><code>Task ListDataSourceSyncJobs(ListDataSourceSyncJobsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets statistics about synchronizing a data source connector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataSourceSyncJobApi.ListDataSourceSyncJobs(new ListDataSourceSyncJobsOperationRequest
    {
        XAmzTarget = XAmzTargetAwsKendraFrontendServiceDataSourceSyncJobApi.AwsKendraFrontendServiceListDataSourceSyncJobs,
    });
}
catch (ApiException<ListDataSourceSyncJobsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataSourceSyncJobsOperationRequest](src/AmazonKendra/Requests/DataSourceSyncJobApi/ListDataSourceSyncJobsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[ListDataSourceSyncJobsError](src/AmazonKendra/Errors/ListDataSourceSyncJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartDataSourceSyncJob(StartDataSourceSyncJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a synchronization job for a data source connector. If a synchronization job is already in progress, Amazon Kendra returns a ResourceInUseException exception. Re-syncing your data source with your index after modifying, adding, or deleting documents from your data source respository could take up to an hour or more, depending on the number of documents to sync.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataSourceSyncJobApi.StartDataSourceSyncJob(new StartDataSourceSyncJobOperationRequest
    {
        XAmzTarget = XAmzTargetStartDataSourceSyncJob.AwsKendraFrontendServiceStartDataSourceSyncJob,
    });
}
catch (ApiException<StartDataSourceSyncJobError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartDataSourceSyncJobOperationRequest](src/AmazonKendra/Requests/DataSourceSyncJobApi/StartDataSourceSyncJobOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[StartDataSourceSyncJobError](src/AmazonKendra/Errors/StartDataSourceSyncJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopDataSourceSyncJob(StopDataSourceSyncJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a synchronization job that is currently running. You can't stop a scheduled synchronization job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataSourceSyncJobApi.StopDataSourceSyncJob(new StopDataSourceSyncJobOperationRequest
    {
        XAmzTarget = XAmzTargetStopDataSourceSyncJob.AwsKendraFrontendServiceStopDataSourceSyncJob,
    });
}
catch (ApiException<StopDataSourceSyncJobError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopDataSourceSyncJobOperationRequest](src/AmazonKendra/Requests/DataSourceSyncJobApi/StopDataSourceSyncJobOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[StopDataSourceSyncJobError](src/AmazonKendra/Errors/StopDataSourceSyncJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DataSources

> Source: [DataSources](src/AmazonKendra/Api/DataSources.cs)

<details>
<summary><code>Task CreateDataSource(CreateDataSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a data source connector that you want to use with an Amazon Kendra index. You specify a name, data source connector type and description for your data source. You also specify configuration information for the data source connector. CreateDataSource is a synchronous operation. The operation returns 200 if the data source was successfully created. Otherwise, an exception is raised. For an example of creating an index and data source using the Python SDK, see Getting started with Python SDK. For an example of creating an index and data source using the Java SDK, see Getting started with Java SDK.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataSources.CreateDataSource(new CreateDataSourceOperationRequest
    {
        XAmzTarget = XAmzTargetAwsKendraFrontendServiceDataSourcesApi.AwsKendraFrontendServiceCreateDataSource,
    });
}
catch (ApiException<CreateDataSourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDataSourceOperationRequest](src/AmazonKendra/Requests/DataSources/CreateDataSourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[CreateDataSourceError](src/AmazonKendra/Errors/CreateDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDataSource(DeleteDataSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Amazon Kendra data source connector. An exception is not thrown if the data source is already being deleted. While the data source is being deleted, the Status field returned by a call to the DescribeDataSource API is set to DELETING. For more information, see Deleting Data Sources. Deleting an entire data source or re-syncing your index after deleting specific documents from a data source could take up to an hour or more, depending on the number of documents you want to delete.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataSources.DeleteDataSource(new DeleteDataSourceOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteDataSource.AwsKendraFrontendServiceDeleteDataSource,
    });
}
catch (ApiException<DeleteDataSourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDataSourceOperationRequest](src/AmazonKendra/Requests/DataSources/DeleteDataSourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[DeleteDataSourceError](src/AmazonKendra/Errors/DeleteDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDataSource(DescribeDataSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about an Amazon Kendra data source connector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataSources.DescribeDataSource(new DescribeDataSourceOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeDataSource.AwsKendraFrontendServiceDescribeDataSource,
    });
}
catch (ApiException<DescribeDataSourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDataSourceOperationRequest](src/AmazonKendra/Requests/DataSources/DescribeDataSourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[DescribeDataSourceError](src/AmazonKendra/Errors/DescribeDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDataSourceSyncJobs2(ListDataSourceSyncJobs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets statistics about synchronizing a data source connector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataSources.ListDataSourceSyncJobs2(new ListDataSourceSyncJobs2Request
    {
        XAmzTarget = XAmzTargetListDataSourceSyncJobs.AwsKendraFrontendServiceListDataSourceSyncJobs,
    });
}
catch (ApiException<ListDataSourceSyncJobs2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataSourceSyncJobs2Request](src/AmazonKendra/Requests/DataSources/ListDataSourceSyncJobs2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[ListDataSourceSyncJobs2Error](src/AmazonKendra/Errors/ListDataSourceSyncJobs2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDataSources(ListDataSourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the data source connectors that you have created.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataSources.ListDataSources(new ListDataSourcesOperationRequest
    {
        XAmzTarget = XAmzTargetListDataSources.AwsKendraFrontendServiceListDataSources,
    });
}
catch (ApiException<ListDataSourcesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataSourcesOperationRequest](src/AmazonKendra/Requests/DataSources/ListDataSourcesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[ListDataSourcesError](src/AmazonKendra/Errors/ListDataSourcesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartDataSourceSyncJob2(StartDataSourceSyncJob2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a synchronization job for a data source connector. If a synchronization job is already in progress, Amazon Kendra returns a ResourceInUseException exception. Re-syncing your data source with your index after modifying, adding, or deleting documents from your data source respository could take up to an hour or more, depending on the number of documents to sync.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataSources.StartDataSourceSyncJob2(new StartDataSourceSyncJob2Request
    {
        XAmzTarget = XAmzTargetStartDataSourceSyncJob.AwsKendraFrontendServiceStartDataSourceSyncJob,
    });
}
catch (ApiException<StartDataSourceSyncJob2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartDataSourceSyncJob2Request](src/AmazonKendra/Requests/DataSources/StartDataSourceSyncJob2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[StartDataSourceSyncJob2Error](src/AmazonKendra/Errors/StartDataSourceSyncJob2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateDataSource(UpdateDataSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an Amazon Kendra data source connector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataSources.UpdateDataSource(new UpdateDataSourceOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateDataSource.AwsKendraFrontendServiceUpdateDataSource,
    });
}
catch (ApiException<UpdateDataSourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDataSourceOperationRequest](src/AmazonKendra/Requests/DataSources/UpdateDataSourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[UpdateDataSourceError](src/AmazonKendra/Errors/UpdateDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Documents

> Source: [Documents](src/AmazonKendra/Api/Documents.cs)

<details>
<summary><code>Task BatchDeleteDocument(BatchDeleteDocumentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more documents from an index. The documents must have been added with the BatchPutDocument API. The documents are deleted asynchronously. You can see the progress of the deletion by using Amazon Web Services CloudWatch. Any error messages related to the processing of the batch are sent to your Amazon Web Services CloudWatch log. You can also use the BatchGetDocumentStatus API to monitor the progress of deleting your documents. Deleting documents from an index using BatchDeleteDocument could take up to an hour or more, depending on the number of documents you want to delete.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Documents.BatchDeleteDocument(new BatchDeleteDocumentOperationRequest
    {
        XAmzTarget = XAmzTargetAwsKendraFrontendServiceDocumentsApi.AwsKendraFrontendServiceBatchDeleteDocument,
    });
}
catch (ApiException<BatchDeleteDocumentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchDeleteDocumentOperationRequest](src/AmazonKendra/Requests/Documents/BatchDeleteDocumentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[BatchDeleteDocumentError](src/AmazonKendra/Errors/BatchDeleteDocumentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchGetDocumentStatus(BatchGetDocumentStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the indexing status for one or more documents submitted with the BatchPutDocument API. When you use the BatchPutDocument API, documents are indexed asynchronously. You can use the BatchGetDocumentStatus API to get the current status of a list of documents so that you can determine if they have been successfully indexed. You can also use the BatchGetDocumentStatus API to check the status of the BatchDeleteDocument API. When a document is deleted from the index, Amazon Kendra returns NOT_FOUND as the status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Documents.BatchGetDocumentStatus(new BatchGetDocumentStatusOperationRequest
    {
        XAmzTarget = XAmzTargetBatchGetDocumentStatus.AwsKendraFrontendServiceBatchGetDocumentStatus,
    });
}
catch (ApiException<BatchGetDocumentStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetDocumentStatusOperationRequest](src/AmazonKendra/Requests/Documents/BatchGetDocumentStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[BatchGetDocumentStatusError](src/AmazonKendra/Errors/BatchGetDocumentStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchPutDocument(BatchPutDocumentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds one or more documents to an index. The BatchPutDocument API enables you to ingest inline documents or a set of documents stored in an Amazon S3 bucket. Use this API to ingest your text and unstructured text into an index, add custom attributes to the documents, and to attach an access control list to the documents added to the index. The documents are indexed asynchronously. You can see the progress of the batch using Amazon Web Services CloudWatch. Any error messages related to processing the batch are sent to your Amazon Web Services CloudWatch log. You can also use the BatchGetDocumentStatus API to monitor the progress of indexing your documents. For an example of ingesting inline documents using Python and Java SDKs, see Adding files directly to an index.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Documents.BatchPutDocument(new BatchPutDocumentOperationRequest
    {
        XAmzTarget = XAmzTargetBatchPutDocument.AwsKendraFrontendServiceBatchPutDocument,
    });
}
catch (ApiException<BatchPutDocumentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchPutDocumentOperationRequest](src/AmazonKendra/Requests/Documents/BatchPutDocumentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[BatchPutDocumentError](src/AmazonKendra/Errors/BatchPutDocumentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Experience

> Source: [Experience](src/AmazonKendra/Api/Experience.cs)

<details>
<summary><code>Task CreateExperience(CreateExperienceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon Kendra experience such as a search application. For more information on creating a search application experience, including using the Python and Java SDKs, see Building a search experience with no code.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Experience.CreateExperience(new CreateExperienceOperationRequest
    {
        XAmzTarget = XAmzTargetAwsKendraFrontendServiceExperienceApi.AwsKendraFrontendServiceCreateExperience,
    });
}
catch (ApiException<CreateExperienceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateExperienceOperationRequest](src/AmazonKendra/Requests/Experience/CreateExperienceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[CreateExperienceError](src/AmazonKendra/Errors/CreateExperienceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteExperience(DeleteExperienceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes your Amazon Kendra experience such as a search application. For more information on creating a search application experience, see Building a search experience with no code.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Experience.DeleteExperience(new DeleteExperienceOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteExperience.AwsKendraFrontendServiceDeleteExperience,
    });
}
catch (ApiException<DeleteExperienceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteExperienceOperationRequest](src/AmazonKendra/Requests/Experience/DeleteExperienceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[DeleteExperienceError](src/AmazonKendra/Errors/DeleteExperienceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeExperience(DescribeExperienceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about your Amazon Kendra experience such as a search application. For more information on creating a search application experience, see Building a search experience with no code.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Experience.DescribeExperience(new DescribeExperienceOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeExperience.AwsKendraFrontendServiceDescribeExperience,
    });
}
catch (ApiException<DescribeExperienceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeExperienceOperationRequest](src/AmazonKendra/Requests/Experience/DescribeExperienceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[DescribeExperienceError](src/AmazonKendra/Errors/DescribeExperienceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListExperiences(ListExperiencesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists one or more Amazon Kendra experiences. You can create an Amazon Kendra experience such as a search application. For more information on creating a search application experience, see Building a search experience with no code.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Experience.ListExperiences(new ListExperiencesOperationRequest
    {
        XAmzTarget = XAmzTargetListExperiences.AwsKendraFrontendServiceListExperiences,
    });
}
catch (ApiException<ListExperiencesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListExperiencesOperationRequest](src/AmazonKendra/Requests/Experience/ListExperiencesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[ListExperiencesError](src/AmazonKendra/Errors/ListExperiencesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateExperience(UpdateExperienceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates your Amazon Kendra experience such as a search application. For more information on creating a search application experience, see Building a search experience with no code.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Experience.UpdateExperience(new UpdateExperienceOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateExperience.AwsKendraFrontendServiceUpdateExperience,
    });
}
catch (ApiException<UpdateExperienceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateExperienceOperationRequest](src/AmazonKendra/Requests/Experience/UpdateExperienceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[UpdateExperienceError](src/AmazonKendra/Errors/UpdateExperienceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Faqs

> Source: [Faqs](src/AmazonKendra/Api/Faqs.cs)

<details>
<summary><code>Task CreateFaq(CreateFaqOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a set of frequently ask questions (FAQs) using a specified FAQ file stored in an Amazon S3 bucket. Adding FAQs to an index is an asynchronous operation. For an example of adding an FAQ to an index using Python and Java SDKs, see Using your FAQ file.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Faqs.CreateFaq(new CreateFaqOperationRequest
    {
        XAmzTarget = XAmzTargetAwsKendraFrontendServiceFaqsApi.AwsKendraFrontendServiceCreateFaq,
    });
}
catch (ApiException<CreateFaqError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFaqOperationRequest](src/AmazonKendra/Requests/Faqs/CreateFaqOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[CreateFaqError](src/AmazonKendra/Errors/CreateFaqError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteFaq(DeleteFaqOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a FAQ from an index.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Faqs.DeleteFaq(new DeleteFaqOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteFaq.AwsKendraFrontendServiceDeleteFaq,
    });
}
catch (ApiException<DeleteFaqError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFaqOperationRequest](src/AmazonKendra/Requests/Faqs/DeleteFaqOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[DeleteFaqError](src/AmazonKendra/Errors/DeleteFaqError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeFaq(DescribeFaqOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a FAQ.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Faqs.DescribeFaq(new DescribeFaqOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeFaq.AwsKendraFrontendServiceDescribeFaq,
    });
}
catch (ApiException<DescribeFaqError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFaqOperationRequest](src/AmazonKendra/Requests/Faqs/DescribeFaqOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[DescribeFaqError](src/AmazonKendra/Errors/DescribeFaqError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListFaqs(ListFaqsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of FAQs associated with an index.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Faqs.ListFaqs(new ListFaqsOperationRequest
    {
        XAmzTarget = XAmzTargetListFaqs.AwsKendraFrontendServiceListFaqs,
    });
}
catch (ApiException<ListFaqsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFaqsOperationRequest](src/AmazonKendra/Requests/Faqs/ListFaqsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[ListFaqsError](src/AmazonKendra/Errors/ListFaqsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## FeaturedResultsSetApi

> Source: [FeaturedResultsSetApi](src/AmazonKendra/Api/FeaturedResultsSetApi.cs)

<details>
<summary><code>Task BatchDeleteFeaturedResultsSet(BatchDeleteFeaturedResultsSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more sets of featured results. Features results are placed above all other results for certain queries. If there's an exact match of a query, then one or more specific documents are featured in the search results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.FeaturedResultsSetApi.BatchDeleteFeaturedResultsSet(new BatchDeleteFeaturedResultsSetOperationRequest
    {
        XAmzTarget = XAmzTargetAwsKendraFrontendServiceFeaturedResultsSetApi.AwsKendraFrontendServiceBatchDeleteFeaturedResultsSet,
    });
}
catch (ApiException<BatchDeleteFeaturedResultsSetApiError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchDeleteFeaturedResultsSetOperationRequest](src/AmazonKendra/Requests/FeaturedResultsSetApi/BatchDeleteFeaturedResultsSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[BatchDeleteFeaturedResultsSetApiError](src/AmazonKendra/Errors/BatchDeleteFeaturedResultsSetApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateFeaturedResultsSet(CreateFeaturedResultsSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a set of featured results to display at the top of the search results page. Featured results are placed above all other results for certain queries. You map specific queries to specific documents for featuring in the results. If a query contains an exact match, then one or more specific documents are featured in the search results. You can create up to 50 sets of featured results per index. You can request to increase this limit by contacting Support.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.FeaturedResultsSetApi.CreateFeaturedResultsSet(new CreateFeaturedResultsSetOperationRequest
    {
        XAmzTarget = XAmzTargetCreateFeaturedResultsSet.AwsKendraFrontendServiceCreateFeaturedResultsSet,
    });
}
catch (ApiException<CreateFeaturedResultsSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFeaturedResultsSetOperationRequest](src/AmazonKendra/Requests/FeaturedResultsSetApi/CreateFeaturedResultsSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[CreateFeaturedResultsSetError](src/AmazonKendra/Errors/CreateFeaturedResultsSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeFeaturedResultsSet(DescribeFeaturedResultsSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a set of featured results. Features results are placed above all other results for certain queries. If there's an exact match of a query, then one or more specific documents are featured in the search results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.FeaturedResultsSetApi.DescribeFeaturedResultsSet(new DescribeFeaturedResultsSetOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeFeaturedResultsSet.AwsKendraFrontendServiceDescribeFeaturedResultsSet,
    });
}
catch (ApiException<DescribeFeaturedResultsSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFeaturedResultsSetOperationRequest](src/AmazonKendra/Requests/FeaturedResultsSetApi/DescribeFeaturedResultsSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[DescribeFeaturedResultsSetError](src/AmazonKendra/Errors/DescribeFeaturedResultsSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListFeaturedResultsSets(ListFeaturedResultsSetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all your sets of featured results for a given index. Features results are placed above all other results for certain queries. If there's an exact match of a query, then one or more specific documents are featured in the search results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.FeaturedResultsSetApi.ListFeaturedResultsSets(new ListFeaturedResultsSetsOperationRequest
    {
        XAmzTarget = XAmzTargetListFeaturedResultsSets.AwsKendraFrontendServiceListFeaturedResultsSets,
    });
}
catch (ApiException<ListFeaturedResultsSetsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFeaturedResultsSetsOperationRequest](src/AmazonKendra/Requests/FeaturedResultsSetApi/ListFeaturedResultsSetsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[ListFeaturedResultsSetsError](src/AmazonKendra/Errors/ListFeaturedResultsSetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateFeaturedResultsSet(UpdateFeaturedResultsSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a set of featured results. Features results are placed above all other results for certain queries. You map specific queries to specific documents for featuring in the results. If a query contains an exact match of a query, then one or more specific documents are featured in the search results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.FeaturedResultsSetApi.UpdateFeaturedResultsSet(new UpdateFeaturedResultsSetOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateFeaturedResultsSet.AwsKendraFrontendServiceUpdateFeaturedResultsSet,
    });
}
catch (ApiException<UpdateFeaturedResultsSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFeaturedResultsSetOperationRequest](src/AmazonKendra/Requests/FeaturedResultsSetApi/UpdateFeaturedResultsSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[UpdateFeaturedResultsSetError](src/AmazonKendra/Errors/UpdateFeaturedResultsSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Indexes

> Source: [Indexes](src/AmazonKendra/Api/Indexes.cs)

<details>
<summary><code>Task CreateIndex(CreateIndexOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon Kendra index. Index creation is an asynchronous API. To determine if index creation has completed, check the Status field returned from a call to DescribeIndex. The Status field is set to ACTIVE when the index is ready to use. Once the index is active, you can index your documents using the BatchPutDocument API or using one of the supported data sources. For an example of creating an index and data source using the Python SDK, see Getting started with Python SDK. For an example of creating an index and data source using the Java SDK, see Getting started with Java SDK.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Indexes.CreateIndex(new CreateIndexOperationRequest
    {
        XAmzTarget = XAmzTargetAwsKendraFrontendServiceIndexesApi.AwsKendraFrontendServiceCreateIndex,
    });
}
catch (ApiException<CreateIndexError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateIndexOperationRequest](src/AmazonKendra/Requests/Indexes/CreateIndexOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[CreateIndexError](src/AmazonKendra/Errors/CreateIndexError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteIndex(DeleteIndexOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Amazon Kendra index. An exception is not thrown if the index is already being deleted. While the index is being deleted, the Status field returned by a call to the DescribeIndex API is set to DELETING.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Indexes.DeleteIndex(new DeleteIndexOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteIndex.AwsKendraFrontendServiceDeleteIndex,
    });
}
catch (ApiException<DeleteIndexError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIndexOperationRequest](src/AmazonKendra/Requests/Indexes/DeleteIndexOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[DeleteIndexError](src/AmazonKendra/Errors/DeleteIndexError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeIndex(DescribeIndexOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about an Amazon Kendra index.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Indexes.DescribeIndex(new DescribeIndexOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeIndex.AwsKendraFrontendServiceDescribeIndex,
    });
}
catch (ApiException<DescribeIndexError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeIndexOperationRequest](src/AmazonKendra/Requests/Indexes/DescribeIndexOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[DescribeIndexError](src/AmazonKendra/Errors/DescribeIndexError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateIndex(UpdateIndexOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an Amazon Kendra index.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Indexes.UpdateIndex(new UpdateIndexOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateIndex.AwsKendraFrontendServiceUpdateIndex,
    });
}
catch (ApiException<UpdateIndexError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateIndexOperationRequest](src/AmazonKendra/Requests/Indexes/UpdateIndexOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[UpdateIndexError](src/AmazonKendra/Errors/UpdateIndexError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonKendra/Api/Operations.cs)

<details>
<summary><code>Task AssociateEntitiesToExperience(AssociateEntitiesToExperienceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Grants users or groups in your IAM Identity Center identity source access to your Amazon Kendra experience. You can create an Amazon Kendra experience such as a search application. For more information on creating a search application experience, see Building a search experience with no code.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AssociateEntitiesToExperience(new AssociateEntitiesToExperienceOperationRequest
    {
        XAmzTarget = XAmzTargetAssociateEntitiesToExperience.AwsKendraFrontendServiceAssociateEntitiesToExperience,
    });
}
catch (ApiException<AssociateEntitiesToExperienceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateEntitiesToExperienceOperationRequest](src/AmazonKendra/Requests/Operations/AssociateEntitiesToExperienceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[AssociateEntitiesToExperienceError](src/AmazonKendra/Errors/AssociateEntitiesToExperienceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AssociatePersonasToEntities(AssociatePersonasToEntitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Defines the specific permissions of users or groups in your IAM Identity Center identity source with access to your Amazon Kendra experience. You can create an Amazon Kendra experience such as a search application. For more information on creating a search application experience, see Building a search experience with no code.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AssociatePersonasToEntities(new AssociatePersonasToEntitiesOperationRequest
    {
        XAmzTarget = XAmzTargetAssociatePersonasToEntities.AwsKendraFrontendServiceAssociatePersonasToEntities,
    });
}
catch (ApiException<AssociatePersonasToEntitiesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociatePersonasToEntitiesOperationRequest](src/AmazonKendra/Requests/Operations/AssociatePersonasToEntitiesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[AssociatePersonasToEntitiesError](src/AmazonKendra/Errors/AssociatePersonasToEntitiesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchGetDocumentStatus2(BatchGetDocumentStatus2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the indexing status for one or more documents submitted with the BatchPutDocument API. When you use the BatchPutDocument API, documents are indexed asynchronously. You can use the BatchGetDocumentStatus API to get the current status of a list of documents so that you can determine if they have been successfully indexed. You can also use the BatchGetDocumentStatus API to check the status of the BatchDeleteDocument API. When a document is deleted from the index, Amazon Kendra returns NOT_FOUND as the status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.BatchGetDocumentStatus2(new BatchGetDocumentStatus2Request
    {
        XAmzTarget = XAmzTargetBatchGetDocumentStatus.AwsKendraFrontendServiceBatchGetDocumentStatus,
    });
}
catch (ApiException<BatchGetDocumentStatus2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetDocumentStatus2Request](src/AmazonKendra/Requests/Operations/BatchGetDocumentStatus2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[BatchGetDocumentStatus2Error](src/AmazonKendra/Errors/BatchGetDocumentStatus2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ClearQuerySuggestions(ClearQuerySuggestionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Clears existing query suggestions from an index. This deletes existing suggestions only, not the queries in the query log. After you clear suggestions, Amazon Kendra learns new suggestions based on new queries added to the query log from the time you cleared suggestions. If you do not see any new suggestions, then please allow Amazon Kendra to collect enough queries to learn new suggestions. ClearQuerySuggestions is currently not supported in the Amazon Web Services GovCloud (US-West) region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ClearQuerySuggestions(new ClearQuerySuggestionsOperationRequest
    {
        XAmzTarget = XAmzTargetAwsKendraFrontendServiceOperationsApi.AwsKendraFrontendServiceClearQuerySuggestions,
    });
}
catch (ApiException<ClearQuerySuggestionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ClearQuerySuggestionsOperationRequest](src/AmazonKendra/Requests/Operations/ClearQuerySuggestionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[ClearQuerySuggestionsError](src/AmazonKendra/Errors/ClearQuerySuggestionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeQuerySuggestionsConfig(DescribeQuerySuggestionsConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information on the settings of query suggestions for an index. This is used to check the current settings applied to query suggestions. DescribeQuerySuggestionsConfig is currently not supported in the Amazon Web Services GovCloud (US-West) region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeQuerySuggestionsConfig(new DescribeQuerySuggestionsConfigOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeQuerySuggestionsConfig.AwsKendraFrontendServiceDescribeQuerySuggestionsConfig,
    });
}
catch (ApiException<DescribeQuerySuggestionsConfigError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeQuerySuggestionsConfigOperationRequest](src/AmazonKendra/Requests/Operations/DescribeQuerySuggestionsConfigOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[DescribeQuerySuggestionsConfigError](src/AmazonKendra/Errors/DescribeQuerySuggestionsConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisassociateEntitiesFromExperience(DisassociateEntitiesFromExperienceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Prevents users or groups in your IAM Identity Center identity source from accessing your Amazon Kendra experience. You can create an Amazon Kendra experience such as a search application. For more information on creating a search application experience, see Building a search experience with no code.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DisassociateEntitiesFromExperience(new DisassociateEntitiesFromExperienceOperationRequest
    {
        XAmzTarget = XAmzTargetDisassociateEntitiesFromExperience.AwsKendraFrontendServiceDisassociateEntitiesFromExperience,
    });
}
catch (ApiException<DisassociateEntitiesFromExperienceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateEntitiesFromExperienceOperationRequest](src/AmazonKendra/Requests/Operations/DisassociateEntitiesFromExperienceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[DisassociateEntitiesFromExperienceError](src/AmazonKendra/Errors/DisassociateEntitiesFromExperienceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisassociatePersonasFromEntities(DisassociatePersonasFromEntitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specific permissions of users or groups in your IAM Identity Center identity source with access to your Amazon Kendra experience. You can create an Amazon Kendra experience such as a search application. For more information on creating a search application experience, see Building a search experience with no code.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DisassociatePersonasFromEntities(new DisassociatePersonasFromEntitiesOperationRequest
    {
        XAmzTarget = XAmzTargetDisassociatePersonasFromEntities.AwsKendraFrontendServiceDisassociatePersonasFromEntities,
    });
}
catch (ApiException<DisassociatePersonasFromEntitiesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociatePersonasFromEntitiesOperationRequest](src/AmazonKendra/Requests/Operations/DisassociatePersonasFromEntitiesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[DisassociatePersonasFromEntitiesError](src/AmazonKendra/Errors/DisassociatePersonasFromEntitiesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetSnapshots(GetSnapshotsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves search metrics data. The data provides a snapshot of how your users interact with your search application and how effective the application is.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetSnapshots(new GetSnapshotsOperationRequest
    {
        XAmzTarget = XAmzTargetGetSnapshots.AwsKendraFrontendServiceGetSnapshots,
    });
}
catch (ApiException<GetSnapshotsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSnapshotsOperationRequest](src/AmazonKendra/Requests/Operations/GetSnapshotsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[GetSnapshotsError](src/AmazonKendra/Errors/GetSnapshotsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListEntityPersonas(ListEntityPersonasOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists specific permissions of users and groups with access to your Amazon Kendra experience.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListEntityPersonas(new ListEntityPersonasOperationRequest
    {
        XAmzTarget = XAmzTargetListEntityPersonas.AwsKendraFrontendServiceListEntityPersonas,
    });
}
catch (ApiException<ListEntityPersonasError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEntityPersonasOperationRequest](src/AmazonKendra/Requests/Operations/ListEntityPersonasOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[ListEntityPersonasError](src/AmazonKendra/Errors/ListEntityPersonasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListExperienceEntities(ListExperienceEntitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists users or groups in your IAM Identity Center identity source that are granted access to your Amazon Kendra experience. You can create an Amazon Kendra experience such as a search application. For more information on creating a search application experience, see Building a search experience with no code.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListExperienceEntities(new ListExperienceEntitiesOperationRequest
    {
        XAmzTarget = XAmzTargetListExperienceEntities.AwsKendraFrontendServiceListExperienceEntities,
    });
}
catch (ApiException<ListExperienceEntitiesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListExperienceEntitiesOperationRequest](src/AmazonKendra/Requests/Operations/ListExperienceEntitiesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[ListExperienceEntitiesError](src/AmazonKendra/Errors/ListExperienceEntitiesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListGroupsOlderThanOrderingId(ListGroupsOlderThanOrderingIdOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides a list of groups that are mapped to users before a given ordering or timestamp identifier. ListGroupsOlderThanOrderingId is currently not supported in the Amazon Web Services GovCloud (US-West) region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListGroupsOlderThanOrderingId(new ListGroupsOlderThanOrderingIdOperationRequest
    {
        XAmzTarget = XAmzTargetListGroupsOlderThanOrderingId.AwsKendraFrontendServiceListGroupsOlderThanOrderingId,
    });
}
catch (ApiException<ListGroupsOlderThanOrderingIdError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGroupsOlderThanOrderingIdOperationRequest](src/AmazonKendra/Requests/Operations/ListGroupsOlderThanOrderingIdOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[ListGroupsOlderThanOrderingIdError](src/AmazonKendra/Errors/ListGroupsOlderThanOrderingIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListIndices(ListIndicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the Amazon Kendra indexes that you created.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListIndices(new ListIndicesOperationRequest
    {
        XAmzTarget = XAmzTargetListIndices.AwsKendraFrontendServiceListIndices,
    });
}
catch (ApiException<ListIndicesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIndicesOperationRequest](src/AmazonKendra/Requests/Operations/ListIndicesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[ListIndicesError](src/AmazonKendra/Errors/ListIndicesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of tags associated with a resource. Indexes, FAQs, data sources, and other resources can have tags associated with them.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListTagsForResource(new ListTagsForResourceOperationRequest
    {
        XAmzTarget = XAmzTargetListTagsForResource.AwsKendraFrontendServiceListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceOperationRequest](src/AmazonKendra/Requests/Operations/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonKendra/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListThesauri(ListThesauriOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the thesauri for an index.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListThesauri(new ListThesauriOperationRequest
    {
        XAmzTarget = XAmzTargetListThesauri.AwsKendraFrontendServiceListThesauri,
    });
}
catch (ApiException<ListThesauriError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThesauriOperationRequest](src/AmazonKendra/Requests/Operations/ListThesauriOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[ListThesauriError](src/AmazonKendra/Errors/ListThesauriError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task Query(QueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Searches an index given an input query. If you are working with large language models (LLMs) or implementing retrieval augmented generation (RAG) systems, you can use Amazon Kendra's Retrieve API, which can return longer semantically relevant passages. We recommend using the Retrieve API instead of filing a service limit increase to increase the Query API document excerpt length. You can configure boosting or relevance tuning at the query level to override boosting at the index level, filter based on document fields/attributes and faceted search, and filter based on the user or their group access to documents. You can also include certain fields in the response that might provide useful additional information. A query response contains three types of results. Relevant suggested answers. The answers can be either a text excerpt or table excerpt. The answer can be highlighted in the excerpt. Matching FAQs or questions-answer from your FAQ file. Relevant documents. This result type includes an excerpt of the document with the document title. The searched terms can be highlighted in the excerpt. You can specify that the query return only one type of result using the QueryResultTypeFilt

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.Query(new QueryOperationRequest
    {
        XAmzTarget = XAmzTargetQuery.AwsKendraFrontendServiceQuery,
    });
}
catch (ApiException<QueryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[QueryOperationRequest](src/AmazonKendra/Requests/Operations/QueryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[QueryError](src/AmazonKendra/Errors/QueryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task Rescore(RescoreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Rescores or re-ranks search results from a search service such as OpenSearch (self managed). You use the semantic search capabilities of Amazon Kendra Intelligent Ranking to improve the search service's results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.Rescore(new RescoreOperationRequest
    {
        XAmzTarget = XAmzTargetRescore.AwsKendraRerankingFrontendServiceRescore,
    });
}
catch (ApiException<RescoreError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RescoreOperationRequest](src/AmazonKendra/Requests/Operations/RescoreOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[RescoreError](src/AmazonKendra/Errors/RescoreError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task Retrieve(RetrieveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves relevant passages or text excerpts given an input query. This API is similar to the Query API. However, by default, the Query API only returns excerpt passages of up to 100 token words. With the Retrieve API, you can retrieve longer passages of up to 200 token words and up to 100 semantically relevant passages. This doesn't include question-answer or FAQ type responses from your index. The passages are text excerpts that can be semantically extracted from multiple documents and multiple parts of the same document. If in extreme cases your documents produce zero passages using the Retrieve API, you can alternatively use the Query API and its types of responses. You can also do the following: Override boosting at the index level Filter based on document fields or attributes Filter based on the user or their group access to documents View the confidence score bucket for a retrieved passage result. The confidence bucket provides a relative ranking that indicates how confident Amazon Kendra is that the response is relevant to the query. Confidence score buckets are currently available only for English. You can also include certain fields in the response that might provide usef

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.Retrieve(new RetrieveOperationRequest
    {
        XAmzTarget = XAmzTargetRetrieve.AwsKendraFrontendServiceRetrieve,
    });
}
catch (ApiException<RetrieveError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveOperationRequest](src/AmazonKendra/Requests/Operations/RetrieveOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[RetrieveError](src/AmazonKendra/Errors/RetrieveError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SubmitFeedback(SubmitFeedbackOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables you to provide feedback to Amazon Kendra to improve the performance of your index. SubmitFeedback is currently not supported in the Amazon Web Services GovCloud (US-West) region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SubmitFeedback(new SubmitFeedbackOperationRequest
    {
        XAmzTarget = XAmzTargetSubmitFeedback.AwsKendraFrontendServiceSubmitFeedback,
    });
}
catch (ApiException<SubmitFeedbackError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SubmitFeedbackOperationRequest](src/AmazonKendra/Requests/Operations/SubmitFeedbackOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[SubmitFeedbackError](src/AmazonKendra/Errors/SubmitFeedbackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds the specified tag to the specified index, FAQ, data source, or other resource. If the tag already exists, the existing value is replaced with the new value.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.TagResource(new TagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetTagResource.AwsKendraFrontendServiceTagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceOperationRequest](src/AmazonKendra/Requests/Operations/TagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonKendra/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a tag from an index, FAQ, data source, or other resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UntagResource(new UntagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetUntagResource.AwsKendraFrontendServiceUntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceOperationRequest](src/AmazonKendra/Requests/Operations/UntagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonKendra/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateQuerySuggestionsConfig(UpdateQuerySuggestionsConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the settings of query suggestions for an index. Amazon Kendra supports partial updates, so you only need to provide the fields you want to update. If an update is currently processing, you need to wait for the update to finish before making another update. Updates to query suggestions settings might not take effect right away. The time for your updated settings to take effect depends on the updates made and the number of search queries in your index. You can still enable/disable query suggestions at any time. UpdateQuerySuggestionsConfig is currently not supported in the Amazon Web Services GovCloud (US-West) region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateQuerySuggestionsConfig(new UpdateQuerySuggestionsConfigOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateQuerySuggestionsConfig.AwsKendraFrontendServiceUpdateQuerySuggestionsConfig,
    });
}
catch (ApiException<UpdateQuerySuggestionsConfigError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateQuerySuggestionsConfigOperationRequest](src/AmazonKendra/Requests/Operations/UpdateQuerySuggestionsConfigOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[UpdateQuerySuggestionsConfigError](src/AmazonKendra/Errors/UpdateQuerySuggestionsConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PrincipalMapping

> Source: [PrincipalMapping](src/AmazonKendra/Api/PrincipalMapping.cs)

<details>
<summary><code>Task DeletePrincipalMapping(DeletePrincipalMappingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a group so that all users that belong to the group can no longer access documents only available to that group. For example, after deleting the group "Summer Interns", all interns who belonged to that group no longer see intern-only documents in their search results. If you want to delete or replace users or sub groups of a group, you need to use the PutPrincipalMapping operation. For example, if a user in the group "Engineering" leaves the engineering team and another user takes their place, you provide an updated list of users or sub groups that belong to the "Engineering" group when calling PutPrincipalMapping. You can update your internal list of users or sub groups and input this list when calling PutPrincipalMapping. DeletePrincipalMapping is currently not supported in the Amazon Web Services GovCloud (US-West) region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PrincipalMapping.DeletePrincipalMapping(new DeletePrincipalMappingOperationRequest
    {
        XAmzTarget = XAmzTargetAwsKendraFrontendServicePrincipalMappingApi.AwsKendraFrontendServiceDeletePrincipalMapping,
    });
}
catch (ApiException<DeletePrincipalMappingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePrincipalMappingOperationRequest](src/AmazonKendra/Requests/PrincipalMapping/DeletePrincipalMappingOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[DeletePrincipalMappingError](src/AmazonKendra/Errors/DeletePrincipalMappingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribePrincipalMapping(DescribePrincipalMappingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the processing of PUT and DELETE actions for mapping users to their groups. This includes information on the status of actions currently processing or yet to be processed, when actions were last updated, when actions were received by Amazon Kendra, the latest action that should process and apply after other actions, and useful error messages if an action could not be processed. DescribePrincipalMapping is currently not supported in the Amazon Web Services GovCloud (US-West) region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PrincipalMapping.DescribePrincipalMapping(new DescribePrincipalMappingOperationRequest
    {
        XAmzTarget = XAmzTargetDescribePrincipalMapping.AwsKendraFrontendServiceDescribePrincipalMapping,
    });
}
catch (ApiException<DescribePrincipalMappingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribePrincipalMappingOperationRequest](src/AmazonKendra/Requests/PrincipalMapping/DescribePrincipalMappingOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[DescribePrincipalMappingError](src/AmazonKendra/Errors/DescribePrincipalMappingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutPrincipalMapping(PutPrincipalMappingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Maps users to their groups so that you only need to provide the user ID when you issue the query. You can also map sub groups to groups. For example, the group "Company Intellectual Property Teams" includes sub groups "Research" and "Engineering". These sub groups include their own list of users or people who work in these teams. Only users who work in research and engineering, and therefore belong in the intellectual property group, can see top-secret company documents in their search results. This is useful for user context filtering, where search results are filtered based on the user or their group access to documents. For more information, see Filtering on user context. If more than five PUT actions for a group are currently processing, a validation exception is thrown.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PrincipalMapping.PutPrincipalMapping(new PutPrincipalMappingOperationRequest
    {
        XAmzTarget = XAmzTargetPutPrincipalMapping.AwsKendraFrontendServicePutPrincipalMapping,
    });
}
catch (ApiException<PutPrincipalMappingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutPrincipalMappingOperationRequest](src/AmazonKendra/Requests/PrincipalMapping/PutPrincipalMappingOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[PutPrincipalMappingError](src/AmazonKendra/Errors/PutPrincipalMappingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Queries

> Source: [Queries](src/AmazonKendra/Api/Queries.cs)

<details>
<summary><code>Task Query2(Query2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Searches an index given an input query. If you are working with large language models (LLMs) or implementing retrieval augmented generation (RAG) systems, you can use Amazon Kendra's Retrieve API, which can return longer semantically relevant passages. We recommend using the Retrieve API instead of filing a service limit increase to increase the Query API document excerpt length. You can configure boosting or relevance tuning at the query level to override boosting at the index level, filter based on document fields/attributes and faceted search, and filter based on the user or their group access to documents. You can also include certain fields in the response that might provide useful additional information. A query response contains three types of results. Relevant suggested answers. The answers can be either a text excerpt or table excerpt. The answer can be highlighted in the excerpt. Matching FAQs or questions-answer from your FAQ file. Relevant documents. This result type includes an excerpt of the document with the document title. The searched terms can be highlighted in the excerpt. You can specify that the query return only one type of result using the QueryResultTypeFilt

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Queries.Query2(new Query2Request { XAmzTarget = XAmzTargetQuery.AwsKendraFrontendServiceQuery });
}
catch (ApiException<Query2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[Query2Request](src/AmazonKendra/Requests/Queries/Query2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[Query2Error](src/AmazonKendra/Errors/Query2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task Retrieve2(Retrieve2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves relevant passages or text excerpts given an input query. This API is similar to the Query API. However, by default, the Query API only returns excerpt passages of up to 100 token words. With the Retrieve API, you can retrieve longer passages of up to 200 token words and up to 100 semantically relevant passages. This doesn't include question-answer or FAQ type responses from your index. The passages are text excerpts that can be semantically extracted from multiple documents and multiple parts of the same document. If in extreme cases your documents produce zero passages using the Retrieve API, you can alternatively use the Query API and its types of responses. You can also do the following: Override boosting at the index level Filter based on document fields or attributes Filter based on the user or their group access to documents View the confidence score bucket for a retrieved passage result. The confidence bucket provides a relative ranking that indicates how confident Amazon Kendra is that the response is relevant to the query. Confidence score buckets are currently available only for English. You can also include certain fields in the response that might provide usef

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Queries.Retrieve2(new Retrieve2Request
    {
        XAmzTarget = XAmzTargetRetrieve.AwsKendraFrontendServiceRetrieve,
    });
}
catch (ApiException<Retrieve2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[Retrieve2Request](src/AmazonKendra/Requests/Queries/Retrieve2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[Retrieve2Error](src/AmazonKendra/Errors/Retrieve2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## QuerySuggestions

> Source: [QuerySuggestions](src/AmazonKendra/Api/QuerySuggestions.cs)

<details>
<summary><code>Task GetQuerySuggestions(GetQuerySuggestionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetches the queries that are suggested to your users. GetQuerySuggestions is currently not supported in the Amazon Web Services GovCloud (US-West) region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.QuerySuggestions.GetQuerySuggestions(new GetQuerySuggestionsOperationRequest
    {
        XAmzTarget = XAmzTargetAwsKendraFrontendServiceQuerySuggestionsApi.AwsKendraFrontendServiceGetQuerySuggestions,
    });
}
catch (ApiException<GetQuerySuggestionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetQuerySuggestionsOperationRequest](src/AmazonKendra/Requests/QuerySuggestions/GetQuerySuggestionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[GetQuerySuggestionsError](src/AmazonKendra/Errors/GetQuerySuggestionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## QuerySuggestionsBlockList

> Source: [QuerySuggestionsBlockList](src/AmazonKendra/Api/QuerySuggestionsBlockList.cs)

<details>
<summary><code>Task CreateQuerySuggestionsBlockList(CreateQuerySuggestionsBlockListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a block list to exlcude certain queries from suggestions. Any query that contains words or phrases specified in the block list is blocked or filtered out from being shown as a suggestion. You need to provide the file location of your block list text file in your S3 bucket. In your text file, enter each block word or phrase on a separate line. For information on the current quota limits for block lists, see Quotas for Amazon Kendra. CreateQuerySuggestionsBlockList is currently not supported in the Amazon Web Services GovCloud (US-West) region. For an example of creating a block list for query suggestions using the Python SDK, see Query suggestions block list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.QuerySuggestionsBlockList.CreateQuerySuggestionsBlockList(
        new CreateQuerySuggestionsBlockListOperationRequest
        {
            XAmzTarget = XAmzTargetAwsKendraFrontendServiceQuerySuggestionsBlockListApi.AwsKendraFrontendServiceCreateQuerySuggestionsBlockList,
        });
}
catch (ApiException<CreateQuerySuggestionsBlockListError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateQuerySuggestionsBlockListOperationRequest](src/AmazonKendra/Requests/QuerySuggestionsBlockList/CreateQuerySuggestionsBlockListOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[CreateQuerySuggestionsBlockListError](src/AmazonKendra/Errors/CreateQuerySuggestionsBlockListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteQuerySuggestionsBlockList(DeleteQuerySuggestionsBlockListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a block list used for query suggestions for an index. A deleted block list might not take effect right away. Amazon Kendra needs to refresh the entire suggestions list to add back the queries that were previously blocked. DeleteQuerySuggestionsBlockList is currently not supported in the Amazon Web Services GovCloud (US-West) region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.QuerySuggestionsBlockList.DeleteQuerySuggestionsBlockList(
        new DeleteQuerySuggestionsBlockListOperationRequest
        {
            XAmzTarget = XAmzTargetDeleteQuerySuggestionsBlockList.AwsKendraFrontendServiceDeleteQuerySuggestionsBlockList,
        });
}
catch (ApiException<DeleteQuerySuggestionsBlockListError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteQuerySuggestionsBlockListOperationRequest](src/AmazonKendra/Requests/QuerySuggestionsBlockList/DeleteQuerySuggestionsBlockListOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[DeleteQuerySuggestionsBlockListError](src/AmazonKendra/Errors/DeleteQuerySuggestionsBlockListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeQuerySuggestionsBlockList(DescribeQuerySuggestionsBlockListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a block list used for query suggestions for an index. This is used to check the current settings that are applied to a block list. DescribeQuerySuggestionsBlockList is currently not supported in the Amazon Web Services GovCloud (US-West) region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.QuerySuggestionsBlockList.DescribeQuerySuggestionsBlockList(
        new DescribeQuerySuggestionsBlockListOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeQuerySuggestionsBlockList.AwsKendraFrontendServiceDescribeQuerySuggestionsBlockList,
        });
}
catch (ApiException<DescribeQuerySuggestionsBlockListError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeQuerySuggestionsBlockListOperationRequest](src/AmazonKendra/Requests/QuerySuggestionsBlockList/DescribeQuerySuggestionsBlockListOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[DescribeQuerySuggestionsBlockListError](src/AmazonKendra/Errors/DescribeQuerySuggestionsBlockListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListQuerySuggestionsBlockLists(ListQuerySuggestionsBlockListsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the block lists used for query suggestions for an index. For information on the current quota limits for block lists, see Quotas for Amazon Kendra. ListQuerySuggestionsBlockLists is currently not supported in the Amazon Web Services GovCloud (US-West) region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.QuerySuggestionsBlockList.ListQuerySuggestionsBlockLists(
        new ListQuerySuggestionsBlockListsOperationRequest
        {
            XAmzTarget = XAmzTargetListQuerySuggestionsBlockLists.AwsKendraFrontendServiceListQuerySuggestionsBlockLists,
        });
}
catch (ApiException<ListQuerySuggestionsBlockListsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListQuerySuggestionsBlockListsOperationRequest](src/AmazonKendra/Requests/QuerySuggestionsBlockList/ListQuerySuggestionsBlockListsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[ListQuerySuggestionsBlockListsError](src/AmazonKendra/Errors/ListQuerySuggestionsBlockListsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateQuerySuggestionsBlockList(UpdateQuerySuggestionsBlockListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a block list used for query suggestions for an index. Updates to a block list might not take effect right away. Amazon Kendra needs to refresh the entire suggestions list to apply any updates to the block list. Other changes not related to the block list apply immediately. If a block list is updating, then you need to wait for the first update to finish before submitting another update. Amazon Kendra supports partial updates, so you only need to provide the fields you want to update. UpdateQuerySuggestionsBlockList is currently not supported in the Amazon Web Services GovCloud (US-West) region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.QuerySuggestionsBlockList.UpdateQuerySuggestionsBlockList(
        new UpdateQuerySuggestionsBlockListOperationRequest
        {
            XAmzTarget = XAmzTargetUpdateQuerySuggestionsBlockList.AwsKendraFrontendServiceUpdateQuerySuggestionsBlockList,
        });
}
catch (ApiException<UpdateQuerySuggestionsBlockListError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateQuerySuggestionsBlockListOperationRequest](src/AmazonKendra/Requests/QuerySuggestionsBlockList/UpdateQuerySuggestionsBlockListOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[UpdateQuerySuggestionsBlockListError](src/AmazonKendra/Errors/UpdateQuerySuggestionsBlockListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RescoreExecutionPlan

> Source: [RescoreExecutionPlan](src/AmazonKendra/Api/RescoreExecutionPlan.cs)

<details>
<summary><code>Task CreateRescoreExecutionPlan(CreateRescoreExecutionPlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a rescore execution plan. A rescore execution plan is an Amazon Kendra Intelligent Ranking resource used for provisioning the Rescore API. You set the number of capacity units that you require for Amazon Kendra Intelligent Ranking to rescore or re-rank a search service's results. For an example of using the CreateRescoreExecutionPlan API, including using the Python and Java SDKs, see Semantically ranking a search service's results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RescoreExecutionPlan.CreateRescoreExecutionPlan(new CreateRescoreExecutionPlanOperationRequest
    {
        XAmzTarget = XAmzTargetAwsKendraFrontendServiceRescoreExecutionPlanApi.AwsKendraRerankingFrontendServiceCreateRescoreExecutionPlan,
    });
}
catch (ApiException<CreateRescoreExecutionPlanError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRescoreExecutionPlanOperationRequest](src/AmazonKendra/Requests/RescoreExecutionPlan/CreateRescoreExecutionPlanOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[CreateRescoreExecutionPlanError](src/AmazonKendra/Errors/CreateRescoreExecutionPlanError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteRescoreExecutionPlan(DeleteRescoreExecutionPlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a rescore execution plan. A rescore execution plan is an Amazon Kendra Intelligent Ranking resource used for provisioning the Rescore API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RescoreExecutionPlan.DeleteRescoreExecutionPlan(new DeleteRescoreExecutionPlanOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteRescoreExecutionPlan.AwsKendraRerankingFrontendServiceDeleteRescoreExecutionPlan,
    });
}
catch (ApiException<DeleteRescoreExecutionPlanError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRescoreExecutionPlanOperationRequest](src/AmazonKendra/Requests/RescoreExecutionPlan/DeleteRescoreExecutionPlanOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[DeleteRescoreExecutionPlanError](src/AmazonKendra/Errors/DeleteRescoreExecutionPlanError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeRescoreExecutionPlan(DescribeRescoreExecutionPlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a rescore execution plan. A rescore execution plan is an Amazon Kendra Intelligent Ranking resource used for provisioning the Rescore API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RescoreExecutionPlan.DescribeRescoreExecutionPlan(new DescribeRescoreExecutionPlanOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeRescoreExecutionPlan.AwsKendraRerankingFrontendServiceDescribeRescoreExecutionPlan,
    });
}
catch (ApiException<DescribeRescoreExecutionPlanError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeRescoreExecutionPlanOperationRequest](src/AmazonKendra/Requests/RescoreExecutionPlan/DescribeRescoreExecutionPlanOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[DescribeRescoreExecutionPlanError](src/AmazonKendra/Errors/DescribeRescoreExecutionPlanError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListRescoreExecutionPlans(ListRescoreExecutionPlansOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists your rescore execution plans. A rescore execution plan is an Amazon Kendra Intelligent Ranking resource used for provisioning the Rescore API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RescoreExecutionPlan.ListRescoreExecutionPlans(new ListRescoreExecutionPlansOperationRequest
    {
        XAmzTarget = XAmzTargetListRescoreExecutionPlans.AwsKendraRerankingFrontendServiceListRescoreExecutionPlans,
    });
}
catch (ApiException<ListRescoreExecutionPlansError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRescoreExecutionPlansOperationRequest](src/AmazonKendra/Requests/RescoreExecutionPlan/ListRescoreExecutionPlansOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[ListRescoreExecutionPlansError](src/AmazonKendra/Errors/ListRescoreExecutionPlansError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateRescoreExecutionPlan(UpdateRescoreExecutionPlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a rescore execution plan. A rescore execution plan is an Amazon Kendra Intelligent Ranking resource used for provisioning the Rescore API. You can update the number of capacity units you require for Amazon Kendra Intelligent Ranking to rescore or re-rank a search service's results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RescoreExecutionPlan.UpdateRescoreExecutionPlan(new UpdateRescoreExecutionPlanOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateRescoreExecutionPlan.AwsKendraRerankingFrontendServiceUpdateRescoreExecutionPlan,
    });
}
catch (ApiException<UpdateRescoreExecutionPlanError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRescoreExecutionPlanOperationRequest](src/AmazonKendra/Requests/RescoreExecutionPlan/UpdateRescoreExecutionPlanOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[UpdateRescoreExecutionPlanError](src/AmazonKendra/Errors/UpdateRescoreExecutionPlanError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Thesaurus

> Source: [Thesaurus](src/AmazonKendra/Api/Thesaurus.cs)

<details>
<summary><code>Task CreateThesaurus(CreateThesaurusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a thesaurus for an index. The thesaurus contains a list of synonyms in Solr format. For an example of adding a thesaurus file to an index, see Adding custom synonyms to an index.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Thesaurus.CreateThesaurus(new CreateThesaurusOperationRequest
    {
        XAmzTarget = XAmzTargetAwsKendraFrontendServiceThesaurusApi.AwsKendraFrontendServiceCreateThesaurus,
    });
}
catch (ApiException<CreateThesaurusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateThesaurusOperationRequest](src/AmazonKendra/Requests/Thesaurus/CreateThesaurusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[CreateThesaurusError](src/AmazonKendra/Errors/CreateThesaurusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteThesaurus(DeleteThesaurusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Amazon Kendra thesaurus.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Thesaurus.DeleteThesaurus(new DeleteThesaurusOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteThesaurus.AwsKendraFrontendServiceDeleteThesaurus,
    });
}
catch (ApiException<DeleteThesaurusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteThesaurusOperationRequest](src/AmazonKendra/Requests/Thesaurus/DeleteThesaurusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[DeleteThesaurusError](src/AmazonKendra/Errors/DeleteThesaurusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeThesaurus(DescribeThesaurusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about an Amazon Kendra thesaurus.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Thesaurus.DescribeThesaurus(new DescribeThesaurusOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeThesaurus.AwsKendraFrontendServiceDescribeThesaurus,
    });
}
catch (ApiException<DescribeThesaurusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeThesaurusOperationRequest](src/AmazonKendra/Requests/Thesaurus/DescribeThesaurusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[DescribeThesaurusError](src/AmazonKendra/Errors/DescribeThesaurusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListThesauri2(ListThesauri2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the thesauri for an index.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Thesaurus.ListThesauri2(new ListThesauri2Request
    {
        XAmzTarget = XAmzTargetListThesauri.AwsKendraFrontendServiceListThesauri,
    });
}
catch (ApiException<ListThesauri2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThesauri2Request](src/AmazonKendra/Requests/Thesaurus/ListThesauri2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[ListThesauri2Error](src/AmazonKendra/Errors/ListThesauri2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateThesaurus(UpdateThesaurusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a thesaurus for an index.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Thesaurus.UpdateThesaurus(new UpdateThesaurusOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateThesaurus.AwsKendraFrontendServiceUpdateThesaurus,
    });
}
catch (ApiException<UpdateThesaurusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateThesaurusOperationRequest](src/AmazonKendra/Requests/Thesaurus/UpdateThesaurusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKendra/Core/Exceptions/ApiException.cs)&lt;[UpdateThesaurusError](src/AmazonKendra/Errors/UpdateThesaurusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

