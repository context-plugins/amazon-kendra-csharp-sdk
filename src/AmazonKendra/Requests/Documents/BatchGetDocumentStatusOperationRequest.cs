using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Documents;

/// <summary>
/// The inputs of the BatchGetDocumentStatus operation.
/// </summary>
public sealed record BatchGetDocumentStatusOperationRequest
{
    public required XAmzTargetBatchGetDocumentStatus XAmzTarget { get; init; }
}
