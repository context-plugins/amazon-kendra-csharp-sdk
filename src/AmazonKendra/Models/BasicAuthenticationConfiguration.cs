using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record BasicAuthenticationConfiguration
{
    /// <summary>
    /// The name of the website host you want to connect to using authentication credentials. For example, the host name of https://a.example.com/page1.html is "a.example.com".
    /// </summary>
    [JsonPropertyName("Host")]
    public required string Host
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The port number of the website host you want to connect to using authentication credentials. For example, the port for https://a.example.com/page1.html is 443, the standard port for HTTPS.
    /// </summary>
    [JsonPropertyName("Port")]
    public required int Port { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an Secrets Manager secret. You create a secret to store your credentials in Secrets Manager You use a secret if basic authentication credentials are required to connect to a website. The secret stores your credentials of user name and password.
    /// </summary>
    [JsonPropertyName("Credentials")]
    public required string Credentials
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
