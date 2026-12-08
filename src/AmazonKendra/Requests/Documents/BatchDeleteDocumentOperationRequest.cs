using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Documents;

/// <summary>
/// The inputs of the BatchDeleteDocument operation.
/// </summary>
public sealed record BatchDeleteDocumentOperationRequest
{
    public required XAmzTargetAwsKendraFrontendServiceDocumentsApi XAmzTarget { get; init; }
}
