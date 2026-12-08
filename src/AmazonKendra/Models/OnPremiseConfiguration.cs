using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record OnPremiseConfiguration
{
    /// <summary>
    /// The GitHub host URL or API endpoint URL. For example, https://on-prem-host-url/api/v3/
    /// </summary>
    [JsonPropertyName("HostUrl")]
    public required string HostUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the organization of the GitHub Enterprise Server (on-premises) account you want to connect to. You can find your organization name by logging into GitHub desktop and selecting Your organizations under your profile picture dropdown.
    /// </summary>
    [JsonPropertyName("OrganizationName")]
    public required string OrganizationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("SslCertificateS3Path")]
    public required S3Path SslCertificateS3Path
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
