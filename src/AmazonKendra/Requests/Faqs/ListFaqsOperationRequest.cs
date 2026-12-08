using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Faqs;

/// <summary>
/// The inputs of the ListFaqs operation.
/// </summary>
public sealed record ListFaqsOperationRequest
{
    public required XAmzTargetListFaqs XAmzTarget { get; init; }
}
