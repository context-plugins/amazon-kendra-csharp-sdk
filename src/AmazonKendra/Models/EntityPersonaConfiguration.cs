using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record EntityPersonaConfiguration
{
    /// <summary>
    /// The identifier of a user or group in your IAM Identity Center identity source. For example, a user ID could be an email.
    /// </summary>
    [JsonPropertyName("EntityId")]
    public required string EntityId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The persona that defines the specific permissions of the user or group in your IAM Identity Center identity source. The available personas or access roles are Owner and Viewer. For more information on these personas, see Providing access to your search page.
    /// </summary>
    [JsonPropertyName("Persona")]
    public required Persona Persona
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
