using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record DocumentAttributeCondition
{
    /// <summary>
    /// The identifier of the document attribute used for the condition. For example, 'Source_URI' could be an identifier for the attribute or metadata field that contains source URIs associated with the documents. Amazon Kendra currently does not support _document_body as an attribute key used for the condition.
    /// </summary>
    [JsonPropertyName("ConditionDocumentAttributeKey")]
    public required string ConditionDocumentAttributeKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The condition operator. For example, you can use 'Contains' to partially match a string.
    /// </summary>
    [JsonPropertyName("Operator")]
    public required Operator Operator
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConditionOnValue")]
    public DocumentAttributeValue? ConditionOnValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
