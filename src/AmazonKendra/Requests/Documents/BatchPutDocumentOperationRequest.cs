using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Documents;

/// <summary>
/// The inputs of the BatchPutDocument operation.
/// </summary>
public sealed record BatchPutDocumentOperationRequest
{
    public required XAmzTargetBatchPutDocument XAmzTarget { get; init; }
}
