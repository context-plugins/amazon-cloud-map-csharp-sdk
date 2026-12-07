using AmazonCloudMap.Core;
using AmazonCloudMap.Core.Authentication;
using AmazonCloudMap.Core.Authentication.ApiKey;

namespace AmazonCloudMap;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonCloudMapClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_CLOUD_MAP_SIGV4"));
    }
}
