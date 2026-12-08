using AmazonKendra.Core;
using AmazonKendra.Core.Authentication;
using AmazonKendra.Core.Authentication.ApiKey;

namespace AmazonKendra;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonKendraClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_KENDRA_SIGV4"));
    }
}
