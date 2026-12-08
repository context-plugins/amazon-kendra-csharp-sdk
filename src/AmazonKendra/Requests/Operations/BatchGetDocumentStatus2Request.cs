using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetDocumentStatus2 operation.
/// </summary>
public sealed record BatchGetDocumentStatus2Request
{
    public required XAmzTargetBatchGetDocumentStatus XAmzTarget { get; init; }
}
