using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record JwtTokenTypeConfiguration
{
    /// <summary>
    /// The location of the key.
    /// </summary>
    [JsonPropertyName("KeyLocation")]
    public required KeyLocation KeyLocation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The signing key URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("URL")]
    public string? Url { get; init; }

    /// <summary>
    /// The Amazon Resource Name (arn) of the secret.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecretManagerArn")]
    public string? SecretManagerArn { get; init; }

    /// <summary>
    /// The user name attribute field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserNameAttributeField")]
    public string? UserNameAttributeField { get; init; }

    /// <summary>
    /// The group attribute field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupAttributeField")]
    public string? GroupAttributeField { get; init; }

    /// <summary>
    /// The issuer of the token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Issuer")]
    public string? Issuer { get; init; }

    /// <summary>
    /// The regular expression that identifies the claim.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClaimRegex")]
    public string? ClaimRegex { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
